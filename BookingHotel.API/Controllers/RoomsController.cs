using System.Security.Claims;
using BookingHotel.Application.DTOs.Rooms;
using BookingHotel.Application.Features.Rooms.Queries.SearchAvailableRooms;
using BookingHotel.Domain.Entities;
using BookingHotel.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IMediator _mediator;

    public RoomsController(ApplicationDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetAllRooms(string? status = null, int? hotelId = null)
    {
        var query = _db.Rooms.Include(r => r.Hotel).Include(r => r.RoomType).Where(r => r.Hotel.IsActive && r.IsActive).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status);
        if (hotelId.HasValue)
            query = query.Where(r => r.HotelId == hotelId.Value);

        var rooms = await query.OrderBy(r => r.Hotel.HotelName).ThenBy(r => r.RoomNumber)
            .Select(r => new
            {
                r.Id,
                r.HotelId,
                r.Hotel.HotelName,
                r.RoomTypeId,
                r.RoomType.TypeName,
                r.RoomNumber,
                r.FloorNumber,
                r.Status,
                r.IsActive
            })
            .ToListAsync();
        return Ok(rooms);
    }

    [HttpGet("hotel/{hotelId:int}")]
    public async Task<IActionResult> GetRooms(int hotelId)
    {
        var rooms = await _db.Rooms.Where(r => r.HotelId == hotelId && r.IsActive)
            .Select(r => new RoomDto
            {
                Id = r.Id,
                HotelId = r.HotelId,
                RoomTypeId = r.RoomTypeId,
                RoomNumber = r.RoomNumber,
                FloorNumber = r.FloorNumber,
                Status = r.Status
            }).ToListAsync();
        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRoom(int id)
    {
        var room = await _db.Rooms.Include(r => r.RoomType).Include(r => r.Hotel).FirstOrDefaultAsync(r => r.Id == id);
        if (room is null)
            return NotFound("Room not found");
        return Ok(new
        {
            room.Id,
            room.HotelId,
            room.Hotel.HotelName,
            room.RoomTypeId,
            room.RoomType.TypeName,
            room.RoomNumber,
            room.FloorNumber,
            room.Status,
            room.Notes,
            room.IsActive
        });
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPost("hotel/{hotelId:int}")]
    public async Task<IActionResult> CreateRoom(int hotelId, CreateRoomRequest request)
    {
        if (!await CanManageHotel(hotelId))
            return Forbid();

        if (!await RoomTypeBelongsToHotel(request.RoomTypeId, hotelId))
            return BadRequest("Room type does not belong to this hotel");

        var room = new Room
        {
            HotelId = hotelId,
            RoomTypeId = request.RoomTypeId,
            RoomNumber = request.RoomNumber,
            FloorNumber = request.FloorNumber,
            Status = request.Status ?? "Available",
            Notes = request.Notes,
            IsActive = true
        };

        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
        return Ok(ToDto(room));
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRoom(int id, UpdateRoomRequest request)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room is null)
            return NotFound("Room not found");
        if (!await CanManageHotel(room.HotelId))
            return Forbid();

        if (request.RoomTypeId.HasValue && !await RoomTypeBelongsToHotel(request.RoomTypeId.Value, room.HotelId))
            return BadRequest("Room type does not belong to this hotel");

        room.RoomTypeId = request.RoomTypeId ?? room.RoomTypeId;
        room.RoomNumber = request.RoomNumber ?? room.RoomNumber;
        room.FloorNumber = request.FloorNumber ?? room.FloorNumber;
        room.Status = request.Status ?? room.Status;
        room.Notes = request.Notes ?? room.Notes;
        room.IsActive = request.IsActive ?? room.IsActive;
        await _db.SaveChangesAsync();
        return Ok(ToDto(room));
    }

    [HttpGet("available")]
    public async Task<IActionResult> SearchAvailable([FromQuery] AvailableRoomSearchRequest request)
    {
        var result = await _mediator.Send(new SearchAvailableRoomsQuery
        {
            HotelId = request.HotelId,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            RoomTypeId = request.RoomTypeId
        });
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room is null)
            return NotFound("Room not found");
        if (!await CanManageHotel(room.HotelId))
            return Forbid();

        room.IsActive = false;
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    private async Task<bool> CanManageHotel(int hotelId)
    {
        if (User.IsInRole("Admin"))
            return true;

        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId) && await _db.Hotels.AnyAsync(h => h.Id == hotelId && h.ManagerId == userId);
    }

    private async Task<bool> RoomTypeBelongsToHotel(int roomTypeId, int hotelId) =>
        await _db.RoomTypes.AnyAsync(rt => rt.Id == roomTypeId && rt.HotelId == hotelId && rt.IsActive);

    private static RoomDto ToDto(Room room) => new()
    {
        Id = room.Id,
        HotelId = room.HotelId,
        RoomTypeId = room.RoomTypeId,
        RoomNumber = room.RoomNumber,
        FloorNumber = room.FloorNumber,
        Status = room.Status
    };
}

public record CreateRoomRequest(int RoomTypeId, string RoomNumber, int? FloorNumber, string? Status, string? Notes);
public record UpdateRoomRequest(int? RoomTypeId, string? RoomNumber, int? FloorNumber, string? Status, string? Notes, bool? IsActive);

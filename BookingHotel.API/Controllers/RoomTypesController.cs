using System.Security.Claims;
using BookingHotel.Application.DTOs.Rooms;
using BookingHotel.Application.Features.Rooms.Commands.CreateRoomType;
using BookingHotel.Domain.Entities;
using BookingHotel.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IMediator _mediator;

    public RoomTypesController(ApplicationDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetAllRoomTypes(int? hotelId = null)
    {
        var query = _db.RoomTypes.Include(rt => rt.Hotel).Where(rt => rt.Hotel.IsActive && rt.IsActive).AsQueryable();
        if (hotelId.HasValue)
            query = query.Where(rt => rt.HotelId == hotelId.Value);

        var roomTypes = await query.OrderBy(rt => rt.Hotel.HotelName).ThenBy(rt => rt.TypeName)
            .Select(rt => new
            {
                rt.Id,
                rt.HotelId,
                rt.Hotel.HotelName,
                rt.TypeName,
                rt.Description,
                rt.Capacity,
                rt.BedCount,
                rt.BedType,
                rt.Price,
                rt.WeekendPrice,
                rt.IsActive,
                RoomCount = rt.Rooms.Count
            })
            .ToListAsync();
        return Ok(roomTypes);
    }

    [HttpGet("hotel/{hotelId:int}")]
    public async Task<IActionResult> GetRoomTypes(int hotelId)
    {
        var roomTypes = await _db.RoomTypes.Where(rt => rt.HotelId == hotelId && rt.IsActive)
            .Select(rt => ToDto(rt))
            .ToListAsync();
        return Ok(roomTypes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRoomType(int id)
    {
        var roomType = await _db.RoomTypes.Include(rt => rt.Hotel).FirstOrDefaultAsync(rt => rt.Id == id);
        if (roomType is null)
            return NotFound("Room type not found");
        return Ok(new
        {
            roomType.Id,
            roomType.HotelId,
            roomType.Hotel.HotelName,
            roomType.TypeName,
            roomType.Description,
            roomType.Capacity,
            roomType.BedCount,
            roomType.BedType,
            roomType.RoomSize,
            roomType.Price,
            roomType.WeekendPrice,
            roomType.HolidayPrice,
            roomType.MaxAdults,
            roomType.MaxChildren,
            roomType.IsActive
        });
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPost("hotel/{hotelId:int}")]
    public async Task<IActionResult> CreateRoomType(int hotelId, CreateRoomTypeRequest request)
    {
        if (!await CanManageHotel(hotelId))
            return Forbid();

        var result = await _mediator.Send(new CreateRoomTypeCommand
        {
            HotelId = hotelId,
            TypeName = request.TypeName,
            Description = request.Description,
            Capacity = request.Capacity,
            BedCount = request.BedCount,
            BedType = request.BedType,
            RoomSize = request.RoomSize,
            Price = request.Price,
            WeekendPrice = request.WeekendPrice,
            HolidayPrice = request.HolidayPrice,
            MaxAdults = request.MaxAdults,
            MaxChildren = request.MaxChildren
        });
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRoomType(int id, UpdateRoomTypeRequest request)
    {
        var roomType = await _db.RoomTypes.FindAsync(id);
        if (roomType is null)
            return NotFound("Room type not found");
        if (!await CanManageHotel(roomType.HotelId))
            return Forbid();

        roomType.TypeName = request.TypeName ?? roomType.TypeName;
        roomType.Description = request.Description;
        roomType.Capacity = request.Capacity ?? roomType.Capacity;
        roomType.BedCount = request.BedCount ?? roomType.BedCount;
        roomType.BedType = request.BedType;
        roomType.RoomSize = request.RoomSize;
        roomType.Price = request.Price ?? roomType.Price;
        roomType.WeekendPrice = request.WeekendPrice;
        roomType.HolidayPrice = request.HolidayPrice;
        roomType.MaxAdults = request.MaxAdults ?? roomType.MaxAdults;
        roomType.MaxChildren = request.MaxChildren ?? roomType.MaxChildren;
        roomType.IsActive = request.IsActive ?? roomType.IsActive;
        await _db.SaveChangesAsync();
        return Ok(ToDto(roomType));
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRoomType(int id)
    {
        var roomType = await _db.RoomTypes.Include(rt => rt.Rooms).FirstOrDefaultAsync(rt => rt.Id == id);
        if (roomType is null)
            return NotFound("Room type not found");
        if (!await CanManageHotel(roomType.HotelId))
            return Forbid();

        roomType.IsActive = false;
        foreach (var r in roomType.Rooms)
        {
            r.IsActive = false;
        }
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

    private static RoomTypeDto ToDto(RoomType roomType) => new()
    {
        Id = roomType.Id,
        HotelId = roomType.HotelId,
        TypeName = roomType.TypeName,
        Description = roomType.Description,
        Capacity = roomType.Capacity,
        BedCount = roomType.BedCount,
        BedType = roomType.BedType,
        RoomSize = roomType.RoomSize,
        Price = roomType.Price,
        WeekendPrice = roomType.WeekendPrice,
        HolidayPrice = roomType.HolidayPrice,
        MaxAdults = roomType.MaxAdults,
        MaxChildren = roomType.MaxChildren
    };
}

public record UpdateRoomTypeRequest(string? TypeName, string? Description, int? Capacity, int? BedCount, string? BedType, decimal? RoomSize, decimal? Price, decimal? WeekendPrice, decimal? HolidayPrice, int? MaxAdults, int? MaxChildren, bool? IsActive);

using System.Security.Claims;
using BookingHotel.Application.DTOs.Hotels;
using BookingHotel.Application.Features.Hotels.Commands.ApproveHotel;
using BookingHotel.Application.Features.Hotels.Commands.CreateHotel;
using BookingHotel.Application.Features.Hotels.Commands.RejectHotel;
using BookingHotel.Application.Features.Hotels.Commands.UpdateHotel;
using BookingHotel.Application.Features.Hotels.Queries.GetHotelDetail;
using BookingHotel.Application.Features.Hotels.Queries.GetPendingHotels;
using BookingHotel.Application.Features.Hotels.Queries.SearchHotels;
using BookingHotel.Application.Interfaces.Services;
using BookingHotel.Domain.Entities;
using BookingHotel.Domain.Enums;
using BookingHotel.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ApplicationDbContext _db;
    private readonly IFileService _fileService;

    public HotelsController(IMediator mediator, ApplicationDbContext db, IFileService fileService)
    {
        _mediator = mediator;
        _db = db;
        _fileService = fileService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] HotelSearchRequest request)
    {
        if (HasAdvancedFilters(request))
            return Ok(await SearchAdvanced(request));

        var result = await _mediator.Send(new SearchHotelsQuery
        {
            City = request.City,
            Keyword = request.Keyword,
            MinRating = request.MinRating,
            Page = request.Page,
            PageSize = request.PageSize
        });
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetHotel(int id)
    {
        var result = await _mediator.Send(new GetHotelDetailQuery { Id = id });
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateHotel(CreateHotelRequest request)
    {
        var managerId = GetCurrentUserId();
        if (managerId is null)
            return Unauthorized();

        var result = await _mediator.Send(new CreateHotelCommand
        {
            ManagerId = managerId.Value,
            HotelName = request.HotelName,
            Address = request.Address,
            City = request.City,
            District = request.District,
            Description = request.Description,
            StarRating = request.StarRating,
            Phone = request.Phone,
            Email = request.Email,
            Website = request.Website,
            BasePrice = request.BasePrice
        });
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateHotel(int id, UpdateHotelRequest request)
    {
        if (!await CanManageHotel(id))
            return Forbid();

        var result = await _mediator.Send(new UpdateHotelCommand
        {
            Id = id,
            HotelName = request.HotelName,
            Address = request.Address,
            City = request.City,
            District = request.District,
            Description = request.Description,
            StarRating = request.StarRating,
            Phone = request.Phone,
            Email = request.Email,
            Website = request.Website
        });
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var hotel = await _db.Hotels
            .Include(h => h.RoomTypes)
            .Include(h => h.Rooms)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hotel is null)
            return NotFound("Hotel not found");
        if (!await CanManageHotel(id))
            return Forbid();

        hotel.IsActive = false;
        foreach (var rt in hotel.RoomTypes)
        {
            rt.IsActive = false;
        }
        foreach (var r in hotel.Rooms)
        {
            r.IsActive = false;
        }
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var result = await _mediator.Send(new GetPendingHotelsQuery());
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await _mediator.Send(new ApproveHotelCommand(id));
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, RejectHotelRequest request)
    {
        var result = await _mediator.Send(new RejectHotelCommand(id, request.Reason ?? string.Empty));
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPost("{id:int}/images")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file, bool isThumbnail = false, string? altText = null)
    {
        if (file.Length == 0)
            return BadRequest("File is empty");
        if (file.Length > MaxImageBytes)
            return BadRequest("File is too large");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!IsAllowedImage(file.ContentType, extension))
            return BadRequest("Invalid image type");

        var hotel = await _db.Hotels.FindAsync(id);
        if (hotel is null)
            return NotFound("Hotel not found");
        if (!await CanManageHotel(id))
            return Forbid();

        var url = await _fileService.SaveFileAsync(file, "hotels");
        var image = new HotelImage
        {
            EntityType = (byte)ImageEntityType.Hotel,
            EntityId = id,
            ImageUrl = url,
            IsThumbnail = isThumbnail,
            AltText = altText
        };
        _db.Images.Add(image);
        await _db.SaveChangesAsync();
        return Ok(new { image.Id, image.ImageUrl });
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPost("room-types/{roomTypeId:int}/images")]
    public async Task<IActionResult> UploadRoomTypeImage(int roomTypeId, IFormFile file, bool isThumbnail = false, string? altText = null)
    {
        if (file.Length == 0)
            return BadRequest("File is empty");
        if (file.Length > MaxImageBytes)
            return BadRequest("File is too large");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!IsAllowedImage(file.ContentType, extension))
            return BadRequest("Invalid image type");

        var roomType = await _db.RoomTypes.FindAsync(roomTypeId);
        if (roomType is null)
            return NotFound("Room type not found");
        if (!await CanManageHotel(roomType.HotelId))
            return Forbid();

        var url = await _fileService.SaveFileAsync(file, "room-types");
        var image = new RoomTypeImage
        {
            EntityType = (byte)ImageEntityType.RoomType,
            EntityId = roomTypeId,
            ImageUrl = url,
            IsThumbnail = isThumbnail,
            AltText = altText
        };
        _db.Images.Add(image);
        await _db.SaveChangesAsync();
        return Ok(new { image.Id, image.ImageUrl });
    }

    public const long MaxImageBytes = 5 * 1024 * 1024;

    public static bool IsAllowedImage(string? contentType, string extension)
    {
        var allowed = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = [".jpg", ".jpeg"],
            ["image/png"] = [".png"],
            ["image/webp"] = [".webp"]
        };

        return contentType is not null && allowed.TryGetValue(contentType, out var extensions) && extensions.Contains(extension);
    }

    private static bool HasAdvancedFilters(HotelSearchRequest request) =>
        !string.IsNullOrWhiteSpace(request.District) ||
        request.MinPrice.HasValue ||
        request.MaxPrice.HasValue ||
        request.AmenityIds?.Length > 0 ||
        (request.CheckIn.HasValue && request.CheckOut.HasValue);

    private async Task<object> SearchAdvanced(HotelSearchRequest request)
    {
        var query = _db.Hotels
            .Include(h => h.RoomTypes)
            .Include(h => h.HotelAmenities)
            .Where(h => h.IsActive && h.Status == "Approved")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.City))
            query = query.Where(h => h.City.Contains(request.City));
        if (!string.IsNullOrWhiteSpace(request.District))
            query = query.Where(h => h.District != null && h.District.Contains(request.District));
        if (!string.IsNullOrWhiteSpace(request.Keyword))
            query = query.Where(h => h.HotelName.Contains(request.Keyword) || h.Address.Contains(request.Keyword));
        if (request.MinRating.HasValue)
            query = query.Where(h => h.StarRating >= request.MinRating.Value);
        if (request.MinPrice.HasValue)
            query = query.Where(h => h.RoomTypes.Any(rt => rt.IsActive && rt.Price >= request.MinPrice.Value));
        if (request.MaxPrice.HasValue)
            query = query.Where(h => h.RoomTypes.Any(rt => rt.IsActive && rt.Price <= request.MaxPrice.Value));
        if (request.AmenityIds?.Length > 0)
        {
            foreach (var amenityId in request.AmenityIds.Distinct())
                query = query.Where(h => h.HotelAmenities.Any(ha => ha.AmenityId == amenityId));
        }
        if (request.CheckIn.HasValue && request.CheckOut.HasValue)
        {
            query = query.Where(h => h.Rooms.Any(r => r.IsActive && r.Status == "Available" && !_db.BookingDetails.Any(bd =>
                bd.RoomId == r.Id &&
                (bd.Booking.Status == "Confirmed" || bd.Booking.Status == "CheckedIn") &&
                bd.Booking.CheckInDate < request.CheckOut.Value &&
                bd.Booking.CheckOutDate > request.CheckIn.Value)));
        }

        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        return await query.OrderByDescending(h => h.StarRating)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(h => new
            {
                h.Id,
                h.HotelName,
                h.Address,
                h.City,
                h.District,
                h.StarRating,
                h.Status,
                MinPrice = h.RoomTypes.Where(rt => rt.IsActive).Min(rt => (decimal?)rt.Price)
            })
            .ToListAsync();
    }

    private async Task<bool> CanManageHotel(int hotelId)
    {
        if (User.IsInRole("Admin"))
            return true;

        var userId = GetCurrentUserId();
        return userId.HasValue && await _db.Hotels.AnyAsync(h => h.Id == hotelId && h.ManagerId == userId.Value);
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId) ? userId : null;
    }
}

public record RejectHotelRequest(string? Reason);

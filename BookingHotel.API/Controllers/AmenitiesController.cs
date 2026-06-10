using BookingHotel.Domain.Entities;
using BookingHotel.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmenitiesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AmenitiesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAmenities(string? category = null, bool includeInactive = false)
    {
        var query = _db.Amenities.AsQueryable();
        if (!includeInactive)
            query = query.Where(a => a.IsActive);
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(a => a.Category == category);

        var amenities = await query.OrderBy(a => a.Category).ThenBy(a => a.AmenityName)
            .Select(a => new AmenityDto(a.Id, a.AmenityName, a.IconClass, a.Category, a.IsActive))
            .ToListAsync();
        return Ok(amenities);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateAmenity(CreateAmenityRequest request)
    {
        var amenity = new Amenity
        {
            AmenityName = request.AmenityName,
            IconClass = request.IconClass,
            Category = request.Category,
            IsActive = true
        };
        _db.Amenities.Add(amenity);
        await _db.SaveChangesAsync();
        return Ok(new AmenityDto(amenity.Id, amenity.AmenityName, amenity.IconClass, amenity.Category, amenity.IsActive));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAmenity(int id, UpdateAmenityRequest request)
    {
        var amenity = await _db.Amenities.FindAsync(id);
        if (amenity is null)
            return NotFound("Amenity not found");

        amenity.AmenityName = request.AmenityName ?? amenity.AmenityName;
        amenity.IconClass = request.IconClass;
        amenity.Category = request.Category;
        amenity.IsActive = request.IsActive ?? amenity.IsActive;
        await _db.SaveChangesAsync();
        return Ok(new AmenityDto(amenity.Id, amenity.AmenityName, amenity.IconClass, amenity.Category, amenity.IsActive));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAmenity(int id)
    {
        var amenity = await _db.Amenities.FindAsync(id);
        if (amenity is null)
            return NotFound("Amenity not found");

        amenity.IsActive = false;
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    [Authorize(Roles = "HotelManager,Admin")]
    [HttpPost("hotels/{hotelId:int}")]
    public async Task<IActionResult> SetHotelAmenities(int hotelId, SetAmenitiesRequest request)
    {
        var hotel = await _db.Hotels.FindAsync(hotelId);
        if (hotel is null)
            return NotFound("Hotel not found");

        var current = _db.HotelAmenities.Where(ha => ha.HotelId == hotelId);
        _db.HotelAmenities.RemoveRange(current);
        foreach (var amenityId in request.AmenityIds.Distinct())
            _db.HotelAmenities.Add(new HotelAmenity { HotelId = hotelId, AmenityId = amenityId });

        await _db.SaveChangesAsync();
        return Ok(true);
    }
}

public record AmenityDto(int Id, string AmenityName, string? IconClass, string? Category, bool IsActive);
public record CreateAmenityRequest(string AmenityName, string? IconClass, string? Category);
public record UpdateAmenityRequest(string? AmenityName, string? IconClass, string? Category, bool? IsActive);
public record SetAmenitiesRequest(int[] AmenityIds);

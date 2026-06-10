using BookingHotel.Application.DTOs.Auth;
using BookingHotel.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public UsersController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetUsers(string? keyword = null, string? role = null, bool? isActive = null)
    {
        var query = _db.Users.Include(u => u.Role).AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(u => u.FullName.Contains(keyword) || u.Email.Contains(keyword));
        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.Role.RoleName == role);
        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        var users = await query.OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role.RoleName,
                IsActive = u.IsActive
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
            return NotFound("User not found");

        return Ok(new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role.RoleName,
            IsActive = user.IsActive
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserRequest request)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
            return NotFound("User not found");

        user.FullName = request.FullName ?? user.FullName;
        user.Phone = request.Phone;
        user.AvatarUrl = request.AvatarUrl;
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateUserStatusRequest request)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
            return NotFound("User not found");

        user.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    [HttpPatch("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(int id, UpdateUserRoleRequest request)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
            return NotFound("User not found");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId && r.IsActive);
        if (role is null)
            return BadRequest("Role not found");

        user.RoleId = request.RoleId;
        await _db.SaveChangesAsync();
        return Ok(true);
    }
}

public record UpdateUserRequest(string? FullName, string? Phone, string? AvatarUrl);
public record UpdateUserStatusRequest(bool IsActive);
public record UpdateUserRoleRequest(int RoleId);

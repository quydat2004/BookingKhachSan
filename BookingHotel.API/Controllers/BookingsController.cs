using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BookingHotel.Application.Features.Bookings.Commands.CreateBooking;
using BookingHotel.Application.Features.Bookings.Commands.CancelBooking;
using BookingHotel.Application.Features.Bookings.Commands.CheckIn;
using BookingHotel.Application.Features.Bookings.Commands.CheckOut;
using BookingHotel.Application.Features.Bookings.Commands.ConfirmBooking;
using BookingHotel.Application.Features.Bookings.Queries.GetBookingById;
using BookingHotel.Application.Features.Bookings.Queries.GetBookingHistory;
using BookingHotel.Application.Features.Bookings.Queries.GetManagerBookings;
using BookingHotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ApplicationDbContext _db;

    public BookingsController(IMediator mediator, ApplicationDbContext db)
    {
        _mediator = mediator;
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingCommand command)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        command = command with { UserId = userId };
        var result = await _mediator.Send(command);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (!await CanAccessBooking(id))
            return Forbid();

        var result = await _mediator.Send(new GetBookingByIdQuery { Id = id });
        return result.IsSuccess ? Ok(result.Data) : NotFound(new { error = result.Error });
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _mediator.Send(new GetBookingHistoryQuery { UserId = userId });
        return Ok(result.Data);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(string? status = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _db.Bookings
            .Include(b => b.User)
            .Include(b => b.Hotel)
            .Include(b => b.BookingDetails).ThenInclude(d => d.Room).ThenInclude(r => r.RoomType)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(b => b.Status == status);
        if (fromDate.HasValue)
            query = query.Where(b => b.CheckInDate >= fromDate.Value.Date);
        if (toDate.HasValue)
            query = query.Where(b => b.CheckOutDate <= toDate.Value.Date.AddDays(1).AddTicks(-1));

        var bookings = await query.OrderByDescending(b => b.CreatedAt)
            .Select(b => new
            {
                b.Id,
                b.BookingCode,
                CustomerName = b.User.FullName,
                HotelName = b.Hotel.HotelName,
                RoomNumber = string.Join(", ", b.BookingDetails.Select(d => d.Room.RoomNumber)),
                RoomTypeName = string.Join(", ", b.BookingDetails.Select(d => d.Room.RoomType.TypeName).Distinct()),
                b.CheckInDate,
                b.CheckOutDate,
                b.TotalAmount,
                b.Status,
                b.CreatedAt
            })
            .ToListAsync();

        return Ok(bookings);
    }

    [HttpGet("manager")]
    [Authorize(Roles = "HotelManager")]
    public async Task<IActionResult> GetManagerBookings(string? status = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var managerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _mediator.Send(new GetManagerBookingsQuery
        {
            ManagerId = managerId,
            Status = status,
            FromDate = fromDate,
            ToDate = toDate
        });
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] string? reason)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _mediator.Send(new CancelBookingCommand { BookingId = id, UserId = userId, Reason = reason });
        return result.IsSuccess ? NoContent() : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id}/confirm")]
    [Authorize(Roles = "Admin,HotelManager,Receptionist")]
    public async Task<IActionResult> Confirm(int id)
    {
        if (!await CanManageBooking(id))
            return Forbid();

        var result = await _mediator.Send(new ConfirmBookingCommand { BookingId = id });
        return result.IsSuccess ? NoContent() : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id}/checkin")]
    [Authorize(Roles = "Admin,HotelManager,Receptionist")]
    public async Task<IActionResult> CheckIn(int id)
    {
        if (!await CanManageBooking(id))
            return Forbid();

        var result = await _mediator.Send(new CheckInCommand { BookingId = id });
        return result.IsSuccess ? NoContent() : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id}/checkout")]
    [Authorize(Roles = "Admin,HotelManager,Receptionist")]
    public async Task<IActionResult> CheckOut(int id, [FromBody] decimal? additionalCharges)
    {
        if (!await CanManageBooking(id))
            return Forbid();

        var result = await _mediator.Send(new CheckOutCommand { BookingId = id, AdditionalCharges = additionalCharges });
        return result.IsSuccess ? NoContent() : BadRequest(new { error = result.Error });
    }

    private async Task<bool> CanAccessBooking(int bookingId)
    {
        if (User.IsInRole("Admin"))
            return true;

        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        return await _db.Bookings.AnyAsync(b => b.Id == bookingId &&
            (b.UserId == userId || b.Hotel.ManagerId == userId));
    }

    private async Task<bool> CanManageBooking(int bookingId)
    {
        if (User.IsInRole("Admin"))
            return true;

        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        return await _db.Bookings.AnyAsync(b => b.Id == bookingId && b.Hotel.ManagerId == userId);
    }
}

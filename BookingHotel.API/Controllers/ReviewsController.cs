using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BookingHotel.Application.Features.Reviews.Commands.CreateReview;
using BookingHotel.Application.Features.Reviews.Queries.GetHotelReviews;
using BookingHotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ApplicationDbContext _db;

    public ReviewsController(IMediator mediator, ApplicationDbContext db)
    {
        _mediator = mediator;
        _db = db;
    }

    [HttpGet("hotel/{hotelId}")]
    public async Task<IActionResult> GetHotelReviews(int hotelId)
    {
        var result = await _mediator.Send(new GetHotelReviewsQuery { HotelId = hotelId });
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateReviewCommand command)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        command = command with { UserId = userId };
        var result = await _mediator.Send(command);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPending()
    {
        var reviews = await _db.Reviews
            .Include(r => r.User)
            .Include(r => r.Hotel)
            .Where(r => !r.IsApproved)
            .OrderByDescending(r => r.ReviewDate)
            .Select(r => new
            {
                r.Id,
                r.HotelId,
                r.Hotel.HotelName,
                r.UserId,
                UserName = r.IsAnonymous ? "Anonymous" : r.User.FullName,
                r.Rating,
                r.Title,
                r.Comment,
                r.ReviewDate
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpPost("{id:int}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review is null)
            return NotFound("Review not found");

        review.IsApproved = true;
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    [HttpPost("{id:int}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reject(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review is null)
            return NotFound("Review not found");

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return Ok(true);
    }
}

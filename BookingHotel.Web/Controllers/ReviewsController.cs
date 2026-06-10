using BookingHotel.Web.Models;
using BookingHotel.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Web.Controllers;

public class ReviewsController : Controller
{
    private readonly IWebApiClient _apiClient;

    public ReviewsController(IWebApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    private string? UserToken => HttpContext.Session.GetString("UserToken");

    public async Task<IActionResult> Create(int bookingId, int hotelId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path + Request.QueryString });

        var booking = await _apiClient.GetBookingAsync(UserToken, bookingId, cancellationToken);
        if (booking is null)
            return NotFound();

        var model = new WebReviewCreateViewModel
        {
            Booking = booking,
            Request = new WebCreateReviewRequest { BookingId = bookingId, HotelId = hotelId, Rating = 5, StaffRating = 5, CleanlinessRating = 5, ComfortRating = 5, LocationRating = 5, ValueRating = 5 }
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Request")] WebCreateReviewRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account");

        var ok = await _apiClient.CreateReviewAsync(UserToken, request, cancellationToken);
        TempData["ReviewMessage"] = ok ? "Đã gửi đánh giá, chờ admin duyệt." : "Gửi đánh giá thất bại. Chỉ booking CheckedOut mới được đánh giá.";
        return RedirectToAction("Details", "Bookings", new { id = request.BookingId });
    }
}

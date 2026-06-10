using BookingHotel.Web.Models;
using BookingHotel.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Web.Controllers;

public class BookingsController : Controller
{
    private readonly IWebApiClient _apiClient;

    public BookingsController(IWebApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    private string? UserToken => HttpContext.Session.GetString("UserToken");

    public async Task<IActionResult> Create(int hotelId, int? roomTypeId, DateTime? checkInDate, DateTime? checkOutDate, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path + Request.QueryString });

        var hotel = await _apiClient.GetHotelAsync(hotelId, cancellationToken);
        if (hotel is null)
            return NotFound();

        var rooms = await _apiClient.GetRoomsAsync(hotelId, cancellationToken);
        if (roomTypeId.HasValue)
            rooms = rooms.Where(r => r.RoomTypeId == roomTypeId.Value && r.Status == "Available").ToList();

        var firstRoom = rooms.FirstOrDefault(r => r.Status == "Available") ?? rooms.FirstOrDefault();
        var model = new WebBookingCreateViewModel
        {
            Hotel = hotel,
            Rooms = rooms,
            Request = new WebCreateBookingRequest
            {
                HotelId = hotelId,
                RoomTypeId = roomTypeId ?? firstRoom?.RoomTypeId ?? 0,
                RoomId = firstRoom?.Id ?? 0,
                CheckInDate = checkInDate ?? DateTime.Today.AddDays(1),
                CheckOutDate = checkOutDate ?? DateTime.Today.AddDays(2)
            }
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Request")] WebCreateBookingRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account");

        var booking = await _apiClient.CreateBookingAsync(UserToken, request, cancellationToken);
        if (booking is null)
        {
            TempData["BookingError"] = "Tạo booking thất bại. Vui lòng kiểm tra phòng còn trống và ngày ở.";
            return RedirectToAction(nameof(Create), new { hotelId = request.HotelId, roomTypeId = request.RoomTypeId });
        }

        return RedirectToAction("Process", "Payments", new { bookingId = booking.Id });
    }

    public async Task<IActionResult> My(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });

        var bookings = await _apiClient.GetBookingHistoryAsync(UserToken, cancellationToken);
        return View(bookings);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });

        var booking = await _apiClient.GetBookingAsync(UserToken, id, cancellationToken);
        if (booking is null)
            return NotFound();
        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account");

        TempData["BookingMessage"] = await _apiClient.CancelBookingAsync(UserToken, id, "Customer cancelled", cancellationToken)
            ? "Đã hủy booking."
            : "Hủy booking thất bại.";
        return RedirectToAction(nameof(My));
    }
}

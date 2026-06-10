using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class BookingsController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public BookingsController(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(string? status, CancellationToken cancellationToken)
    {
        var bookings = await _apiClient.GetBookingsAsync(AdminToken, null, cancellationToken);
        ViewBag.PendingCount = bookings.Count(x => x.Status == "Pending");
        ViewBag.ConfirmedCount = bookings.Count(x => x.Status == "Confirmed");
        ViewBag.CheckedInCount = bookings.Count(x => x.Status == "CheckedIn");
        ViewBag.CheckedOutCount = bookings.Count(x => x.Status == "CheckedOut");
        ViewBag.Status = status;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? status, string? searchValue, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var bookings = await _apiClient.GetBookingsAsync(AdminToken, status, cancellationToken);
        
        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            bookings = bookings.Where(b => 
                b.BookingCode.ToLowerInvariant().Contains(searchValue) || 
                b.CustomerName.ToLowerInvariant().Contains(searchValue) ||
                b.HotelName.ToLowerInvariant().Contains(searchValue)
            ).ToList();
        }

        var rowCount = bookings.Count;
        var pagedBookings = bookings
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminBookingListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedBookings
        };

        ViewBag.Status = status;
        return PartialView("_Search", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.ConfirmBookingAsync(AdminToken, id, cancellationToken)
            ? "Đã xác nhận booking."
            : "Xác nhận booking thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int id, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.CheckInBookingAsync(AdminToken, id, cancellationToken)
            ? "Đã check-in booking."
            : "Check-in thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(int id, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.CheckOutBookingAsync(AdminToken, id, cancellationToken)
            ? "Đã check-out booking."
            : "Check-out thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string? reason, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.CancelBookingAsync(AdminToken, id, reason ?? "Admin cancelled", cancellationToken)
            ? "Đã hủy booking."
            : "Hủy booking thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

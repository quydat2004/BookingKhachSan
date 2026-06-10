using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BookingHotel.Admin.Controllers;

public class HomeController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public HomeController(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new AdminDashboardViewModel
        {
            Bookings = await _apiClient.GetBookingsAsync(AdminToken, cancellationToken: cancellationToken),
            PendingHotels = await _apiClient.GetPendingHotelsAsync(AdminToken, cancellationToken),
            PendingReviews = await _apiClient.GetPendingReviewsAsync(AdminToken, cancellationToken)
        };
        return View(model);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

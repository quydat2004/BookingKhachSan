using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class AmenitiesController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public AmenitiesController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _apiClient.GetAmenitiesAsync(AdminToken, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminAmenityListItem amenity, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.CreateAmenityAsync(AdminToken, amenity, cancellationToken)
            ? "Đã thêm tiện nghi."
            : "Thêm tiện nghi thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

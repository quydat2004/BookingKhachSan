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
        var amenities = await _apiClient.GetAmenitiesAsync(AdminToken, includeInactive: true, cancellationToken);
        ViewBag.TotalCount = amenities.Count;
        ViewBag.ActiveCount = amenities.Count(x => x.IsActive);
        ViewBag.CategoryCount = amenities.Select(x => x.Category).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Count();
        ViewBag.InactiveCount = amenities.Count(x => !x.IsActive);
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? category, string? searchValue, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var amenities = await _apiClient.GetAmenitiesAsync(AdminToken, includeInactive: true, cancellationToken);

        if (!string.IsNullOrWhiteSpace(category))
        {
            amenities = amenities.Where(a => a.Category == category).ToList();
        }

        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            amenities = amenities.Where(a => 
                a.AmenityName.ToLowerInvariant().Contains(searchValue) ||
                (a.Category != null && a.Category.ToLowerInvariant().Contains(searchValue))
            ).ToList();
        }

        var rowCount = amenities.Count;
        var pagedAmenities = amenities
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminAmenityListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedAmenities
        };

        return PartialView("_Search", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminAmenityListItem amenity, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(amenity.AmenityName))
        {
            TempData["AdminMessage"] = "Tên tiện nghi không được trống.";
            return RedirectToAction(nameof(Index));
        }

        amenity.IsActive = true;
        TempData["AdminMessage"] = await _apiClient.CreateAmenityAsync(AdminToken, amenity, cancellationToken)
            ? "Đã thêm tiện nghi mới."
            : "Thêm tiện nghi thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminAmenityListItem amenity, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(amenity.AmenityName))
        {
            TempData["AdminMessage"] = "Tên tiện nghi không được trống.";
            return RedirectToAction(nameof(Index));
        }

        TempData["AdminMessage"] = await _apiClient.UpdateAmenityAsync(AdminToken, id, amenity, cancellationToken)
            ? "Đã cập nhật tiện nghi."
            : "Cập nhật tiện nghi thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.DeleteAmenityAsync(AdminToken, id, cancellationToken)
            ? "Đã ẩn tiện nghi."
            : "Ẩn tiện nghi thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

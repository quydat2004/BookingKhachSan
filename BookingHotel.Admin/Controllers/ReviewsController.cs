using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class ReviewsController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public ReviewsController(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reviews = await _apiClient.GetPendingReviewsAsync(AdminToken, cancellationToken);
        return View(reviews);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.ApproveReviewAsync(AdminToken, id, cancellationToken)
            ? "Đã duyệt review."
            : "Duyệt review thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.RejectReviewAsync(AdminToken, id, cancellationToken)
            ? "Đã từ chối review."
            : "Từ chối review thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

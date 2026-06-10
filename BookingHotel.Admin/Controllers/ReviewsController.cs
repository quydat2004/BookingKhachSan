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
        ViewBag.PendingCount = reviews.Count;
        ViewBag.FiveStarCount = reviews.Count(x => x.Rating == 5);
        ViewBag.LowRatingCount = reviews.Count(x => x.Rating <= 2);
        ViewBag.UniqueHotelCount = reviews.Select(x => x.HotelId).Distinct().Count();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(byte? rating, string? searchValue, int page = 1, int pageSize = 4, CancellationToken cancellationToken = default)
    {
        var reviews = await _apiClient.GetPendingReviewsAsync(AdminToken, cancellationToken);

        if (rating.HasValue)
        {
            reviews = reviews.Where(r => r.Rating == rating.Value).ToList();
        }

        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            reviews = reviews.Where(r => 
                r.HotelName.ToLowerInvariant().Contains(searchValue) || 
                r.UserName.ToLowerInvariant().Contains(searchValue) ||
                (r.Title != null && r.Title.ToLowerInvariant().Contains(searchValue)) ||
                (r.Comment != null && r.Comment.ToLowerInvariant().Contains(searchValue))
            ).ToList();
        }

        var rowCount = reviews.Count;
        var pagedReviews = reviews
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminReviewListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedReviews
        };

        return PartialView("_Search", model);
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

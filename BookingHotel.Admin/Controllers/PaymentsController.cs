using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class PaymentsController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public PaymentsController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public async Task<IActionResult> Index(string? status, string? method, CancellationToken cancellationToken)
    {
        var payments = await _apiClient.GetPaymentsAsync(AdminToken, null, null, cancellationToken);
        ViewBag.TotalAmount = payments.Sum(p => p.Amount);
        ViewBag.TotalCount = payments.Count;
        ViewBag.CompletedCount = payments.Count(p => p.PaymentStatus == "Completed");
        ViewBag.PendingCount = payments.Count(p => p.PaymentStatus == "Pending");
        ViewBag.FailedCount = payments.Count(p => p.PaymentStatus is "Failed" or "Refunded");
        ViewBag.Status = status;
        ViewBag.Method = method;

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? status, string? method, string? searchValue, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var payments = await _apiClient.GetPaymentsAsync(AdminToken, status, method, cancellationToken);

        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            payments = payments.Where(p => 
                p.BookingCode.ToLowerInvariant().Contains(searchValue) || 
                p.CustomerName.ToLowerInvariant().Contains(searchValue) ||
                (p.TransactionId != null && p.TransactionId.ToLowerInvariant().Contains(searchValue)) ||
                (p.PaymentGateway != null && p.PaymentGateway.ToLowerInvariant().Contains(searchValue))
            ).ToList();
        }

        var rowCount = payments.Count;
        var pagedPayments = payments
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminPaymentListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedPayments
        };

        return PartialView("_Search", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, string status, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.UpdatePaymentStatusAsync(AdminToken, id, status, cancellationToken)
            ? "Đã cập nhật thanh toán."
            : "Cập nhật thanh toán thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

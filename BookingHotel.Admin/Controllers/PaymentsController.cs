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
        var model = new AdminPaymentsViewModel
        {
            Status = status,
            Method = method,
            Payments = await _apiClient.GetPaymentsAsync(AdminToken, status, method, cancellationToken)
        };
        return View(model);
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

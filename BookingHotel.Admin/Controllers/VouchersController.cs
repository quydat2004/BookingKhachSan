using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class VouchersController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public VouchersController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _apiClient.GetVouchersAsync(AdminToken, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminVoucherListItem voucher, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.CreateVoucherAsync(AdminToken, voucher, cancellationToken)
            ? "Đã tạo voucher."
            : "Tạo voucher thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, bool isActive, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.UpdateVoucherStatusAsync(AdminToken, id, isActive, cancellationToken)
            ? "Đã cập nhật voucher."
            : "Cập nhật voucher thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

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
        var vouchers = await _apiClient.GetVouchersAsync(AdminToken, cancellationToken);
        ViewBag.TotalCount = vouchers.Count;
        ViewBag.ActiveCount = vouchers.Count(x => x.IsActive && x.ValidTo >= DateTime.UtcNow);
        ViewBag.ExpiredCount = vouchers.Count(x => x.ValidTo < DateTime.UtcNow);
        ViewBag.UsedCount = vouchers.Sum(x => x.UsedCount);
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? searchValue, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var vouchers = await _apiClient.GetVouchersAsync(AdminToken, cancellationToken);

        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            vouchers = vouchers.Where(v => 
                v.VoucherCode.ToLowerInvariant().Contains(searchValue) ||
                v.DiscountType.ToLowerInvariant().Contains(searchValue)
            ).ToList();
        }

        var rowCount = vouchers.Count;
        var pagedVouchers = vouchers
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminVoucherListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedVouchers
        };

        return PartialView("_Search", model);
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
    public async Task<IActionResult> Edit(int id, AdminVoucherListItem voucher, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.UpdateVoucherAsync(AdminToken, id, voucher, cancellationToken)
            ? "Đã cập nhật voucher."
            : "Cập nhật voucher thất bại.";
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

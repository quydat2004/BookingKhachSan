using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class UsersController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public UsersController(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(string? keyword, string? role, bool? isActive, CancellationToken cancellationToken)
    {
        var model = new AdminUsersViewModel
        {
            Keyword = keyword,
            Role = role,
            IsActive = isActive,
            Users = await _apiClient.GetUsersAsync(AdminToken, keyword, role, isActive, cancellationToken)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, bool isActive, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.UpdateUserStatusAsync(AdminToken, id, isActive, cancellationToken)
            ? "Đã cập nhật trạng thái người dùng."
            : "Cập nhật trạng thái thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

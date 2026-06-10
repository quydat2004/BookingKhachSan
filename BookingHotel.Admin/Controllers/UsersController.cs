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

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var users = await _apiClient.GetUsersAsync(AdminToken, null, null, null, cancellationToken);
        ViewBag.TotalCount = users.Count;
        ViewBag.CustomerCount = users.Count(x => x.Role == "Customer");
        ViewBag.ManagerCount = users.Count(x => x.Role == "HotelManager");
        ViewBag.LockedCount = users.Count(x => !x.IsActive);
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? keyword, string? role, bool? isActive, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var users = await _apiClient.GetUsersAsync(AdminToken, keyword, role, isActive, cancellationToken);
        
        var rowCount = users.Count;
        var pagedUsers = users
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminUserListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedUsers
        };

        return PartialView("_Search", model);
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

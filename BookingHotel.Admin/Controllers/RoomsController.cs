using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class RoomsController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public RoomsController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public async Task<IActionResult> Index(string? status, CancellationToken cancellationToken)
    {
        ViewData["Status"] = status;
        var rooms = await _apiClient.GetRoomsAsync(AdminToken, status, cancellationToken);
        return View(rooms);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, string status, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.UpdateRoomStatusAsync(AdminToken, id, status, cancellationToken)
            ? "Đã cập nhật trạng thái phòng."
            : "Cập nhật trạng thái phòng thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

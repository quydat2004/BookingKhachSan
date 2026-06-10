using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class NotificationsController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public NotificationsController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public IActionResult Index() => View(new SendNotificationRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendTestEmail(SendNotificationRequest notification, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.SendTestEmailAsync(AdminToken, notification, cancellationToken)
            ? "Đã gửi email test."
            : "Gửi email thất bại. Kiểm tra cấu hình SMTP.";
        return RedirectToAction(nameof(Index));
    }
}

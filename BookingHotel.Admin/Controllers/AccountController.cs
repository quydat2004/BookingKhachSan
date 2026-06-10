using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class AccountController : Controller
{
    private readonly IAdminApiClient _apiClient;

    public AccountController(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public IActionResult Login() => View(new AdminLoginRequest { Email = "admin@booking.com" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginRequest request, string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.LoginAsync(request, cancellationToken);
        if (result is null || result.Role != "Admin")
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng, hoặc tài khoản không phải Admin.");
            return View(request);
        }

        HttpContext.Session.SetString("AdminToken", result.AccessToken);
        HttpContext.Session.SetString("AdminName", result.FullName);
        HttpContext.Session.SetString("AdminEmail", result.Email);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}

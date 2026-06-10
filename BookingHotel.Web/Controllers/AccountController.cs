using BookingHotel.Web.Models;
using BookingHotel.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Web.Controllers;

public class AccountController : Controller
{
    private readonly IWebApiClient _apiClient;

    public AccountController(IWebApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public IActionResult Login() => View(new WebLoginRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(WebLoginRequest request, string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.LoginAsync(request, cancellationToken);
        if (result is null)
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
            return View(request);
        }

        HttpContext.Session.SetString("UserToken", result.AccessToken);
        HttpContext.Session.SetString("UserName", result.FullName);
        HttpContext.Session.SetString("UserEmail", result.Email);
        HttpContext.Session.SetString("UserRole", result.Role);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new WebRegisterRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(WebRegisterRequest request, CancellationToken cancellationToken = default)
    {
        var ok = await _apiClient.RegisterAsync(request, cancellationToken);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Đăng ký thất bại. Email có thể đã tồn tại.");
            return View(request);
        }

        TempData["AuthMessage"] = "Đăng ký thành công. Vui lòng đăng nhập.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}

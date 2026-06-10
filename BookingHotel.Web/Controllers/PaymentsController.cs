using BookingHotel.Web.Models;
using BookingHotel.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Web.Controllers;

public class PaymentsController : Controller
{
    private readonly IWebApiClient _apiClient;

    public PaymentsController(IWebApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    private string? UserToken => HttpContext.Session.GetString("UserToken");

    public async Task<IActionResult> Process(int bookingId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path + Request.QueryString });

        var booking = await _apiClient.GetBookingAsync(UserToken, bookingId, cancellationToken);
        if (booking is null)
            return NotFound();

        var model = new WebPaymentProcessViewModel
        {
            Booking = booking,
            Request = new WebPaymentRequest { BookingId = bookingId, PaymentMethod = "VNPay" }
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Process([Bind(Prefix = "Request")] WebPaymentRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account");

        request.ReturnUrl = Url.Action(nameof(Success), "Payments", new { bookingId = request.BookingId }, Request.Scheme);
        var payment = await _apiClient.ProcessPaymentAsync(UserToken, request, cancellationToken);
        if (payment is null)
            return RedirectToAction(nameof(Failed), new { bookingId = request.BookingId });

        if (!string.IsNullOrWhiteSpace(payment.PaymentUrl))
        {
            if (payment.PaymentUrl.Contains("MOCK_TMN") || payment.PaymentUrl.Contains("test-payment.momo.vn"))
            {
                return RedirectToAction(nameof(MockGateway), new { bookingId = request.BookingId, method = request.PaymentMethod });
            }
            return Redirect(payment.PaymentUrl);
        }

        return RedirectToAction(nameof(Success), new { bookingId = request.BookingId });
    }

    public async Task<IActionResult> MockGateway(int bookingId, string method, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path + Request.QueryString });

        var booking = await _apiClient.GetBookingAsync(UserToken, bookingId, cancellationToken);
        if (booking is null)
            return NotFound();

        ViewData["Method"] = method;
        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SimulatePayment(int bookingId, string method, bool simulateSuccess, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account");

        var booking = await _apiClient.GetBookingAsync(UserToken, bookingId, cancellationToken);
        if (booking is null)
            return NotFound();

        var status = simulateSuccess ? "Success" : "Failed";
        var transactionId = "MOCK_TX_" + Guid.NewGuid().ToString().Substring(0, 8);

        var callbackSuccess = await _apiClient.SimulatePaymentCallbackAsync(transactionId, booking.BookingCode, status, method, cancellationToken);

        if (simulateSuccess && callbackSuccess)
        {
            return RedirectToAction(nameof(Success), new { bookingId = bookingId });
        }
        else
        {
            return RedirectToAction(nameof(Failed), new { bookingId = bookingId });
        }
    }

    public async Task<IActionResult> Success(int bookingId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(UserToken))
            return RedirectToAction("Login", "Account");

        if (Request.Query.ContainsKey("vnp_ResponseCode"))
        {
            var parameters = Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString());
            await _apiClient.ProcessVNPayCallbackAsync(parameters, cancellationToken);

            if (parameters.TryGetValue("vnp_ResponseCode", out var responseCode) && responseCode != "00")
            {
                return RedirectToAction(nameof(Failed), new { bookingId = bookingId });
            }
        }

        ViewData["BookingId"] = bookingId;
        ViewData["Payment"] = await _apiClient.GetPaymentStatusAsync(UserToken, bookingId, cancellationToken);
        return View();
    }

    public IActionResult Failed(int bookingId)
    {
        ViewData["BookingId"] = bookingId;
        return View();
    }
}

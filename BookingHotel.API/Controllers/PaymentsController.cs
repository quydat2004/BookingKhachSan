using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BookingHotel.Application.Features.Payments.Commands.ProcessPayment;
using BookingHotel.Application.Features.Payments.Commands.UpdatePaymentStatus;
using BookingHotel.Application.Features.Payments.Queries.GetPaymentStatus;
using Microsoft.Extensions.Configuration;
using BookingHotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _db;

    public PaymentsController(IMediator mediator, IConfiguration configuration, ApplicationDbContext db)
    {
        _mediator = mediator;
        _configuration = configuration;
        _db = db;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Process(ProcessPaymentCommand command)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        command = command with { UserId = userId };
        var result = await _mediator.Send(command);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    [Authorize]
    [HttpGet("booking/{bookingId}")]
    public async Task<IActionResult> GetStatus(int bookingId)
    {
        var result = await _mediator.Send(new GetPaymentStatusQuery { BookingId = bookingId });
        return Ok(result.Data);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetAll(string? status = null, string? method = null)
    {
        var query = _db.Payments
            .Include(p => p.Booking).ThenInclude(b => b.Hotel)
            .Include(p => p.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(p => p.PaymentStatus == status);
        if (!string.IsNullOrWhiteSpace(method))
            query = query.Where(p => p.PaymentMethod == method);

        var payments = await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.Id,
                p.BookingId,
                p.Booking.BookingCode,
                HotelName = p.Booking.Hotel.HotelName,
                CustomerName = p.User.FullName,
                p.Amount,
                p.PaymentMethod,
                p.PaymentStatus,
                p.TransactionId,
                p.PaymentGateway,
                p.PaymentDate,
                p.CreatedAt
            })
            .ToListAsync();

        return Ok(payments);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateAdminStatus(int id, UpdatePaymentAdminStatusRequest request)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null)
            return NotFound("Payment not found");

        if (!IsValidPaymentStatus(request.Status))
            return BadRequest("Invalid payment status");

        payment.PaymentStatus = request.Status;
        payment.PaymentDate ??= DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    [HttpPost("callback")]
    public async Task<IActionResult> Callback(PaymentCallbackRequest request)
    {
        if (!ValidateCallbackToken(request.Token, _configuration))
            return Unauthorized();

        var result = await _mediator.Send(new UpdatePaymentStatusCommand
        {
            TransactionId = request.TransactionId,
            BookingCode = request.BookingCode,
            Status = request.Status,
            PaymentGateway = request.PaymentGateway
        });

        return result.IsSuccess ? Ok(true) : BadRequest(new { error = result.Error });
    }

    [HttpGet("return")]
    public async Task<IActionResult> Return([FromQuery] PaymentCallbackRequest request)
    {
        if (!ValidateCallbackToken(request.Token, _configuration))
            return Unauthorized();

        var result = await _mediator.Send(new UpdatePaymentStatusCommand
        {
            TransactionId = request.TransactionId,
            BookingCode = request.BookingCode,
            Status = request.Status,
            PaymentGateway = request.PaymentGateway
        });

        return result.IsSuccess ? Ok(true) : BadRequest(new { error = result.Error });
    }
    public static bool ValidateCallbackToken(string? token, IConfiguration configuration)
    {
        var expected = configuration["PaymentCallback:Token"];
        return !string.IsNullOrWhiteSpace(expected) && token == expected;
    }

    [HttpGet("vnpay-callback")]
    public async Task<IActionResult> VNPayCallback()
    {
        var query = Request.Query;
        var parameters = query.ToDictionary(q => q.Key, q => q.Value.ToString());

        var hashSecret = _configuration["VNPay:HashSecret"] ?? "MOCK_SECRET";

        if (parameters.TryGetValue("vnp_SecureHash", out var vnp_SecureHash))
        {
            var sortedList = new SortedList<string, string>();
            foreach (var kv in parameters)
            {
                if (kv.Key.StartsWith("vnp_") && kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType" && !string.IsNullOrEmpty(kv.Value))
                {
                    sortedList.Add(kv.Key, kv.Value);
                }
            }

            var data = new System.Text.StringBuilder();
            foreach (var kv in sortedList)
            {
                data.Append(Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value) + "&");
            }
            string queryString = data.ToString().TrimEnd('&');
            string myHash = HmacSha512(hashSecret, queryString);

            if (!myHash.Equals(vnp_SecureHash, System.StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { error = "Invalid signature" });
            }
        }
        else
        {
            return BadRequest(new { error = "Missing secure hash" });
        }

        var bookingCode = parameters.TryGetValue("vnp_TxnRef", out var code) ? code : "";
        var responseCode = parameters.TryGetValue("vnp_ResponseCode", out var rCode) ? rCode : "";
        var transactionNo = parameters.TryGetValue("vnp_TransactionNo", out var tNo) ? tNo : "";

        var result = await _mediator.Send(new UpdatePaymentStatusCommand
        {
            TransactionId = transactionNo,
            BookingCode = bookingCode,
            Status = responseCode == "00" ? "Success" : "Failed",
            PaymentGateway = "VNPay"
        });

        return result.IsSuccess ? Ok(true) : BadRequest(new { error = result.Error });
    }

    private string HmacSha512(string key, string inputData)
    {
        var hash = new System.Text.StringBuilder();
        byte[] keyBytes = System.Text.Encoding.UTF8.GetBytes(key);
        byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(inputData);
        using (var hmac = new System.Security.Cryptography.HMACSHA512(keyBytes))
        {
            byte[] hashValue = hmac.ComputeHash(inputBytes);
            foreach (var theByte in hashValue)
            {
                hash.Append(theByte.ToString("x2"));
            }
        }
        return hash.ToString();
    }

    private static bool IsValidPaymentStatus(string status) =>
        status is "Pending" or "Success" or "Failed" or "Refunded" or "Cancelled";
}

public record PaymentCallbackRequest(string TransactionId, string BookingCode, string Status, string? PaymentGateway, string? Token);
public record UpdatePaymentAdminStatusRequest(string Status);

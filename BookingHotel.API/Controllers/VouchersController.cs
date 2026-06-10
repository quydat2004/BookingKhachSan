using BookingHotel.Application.DTOs.Vouchers;
using BookingHotel.Application.Features.Vouchers.Commands.ApplyVoucher;
using BookingHotel.Application.Features.Vouchers.Queries.GetValidVouchers;
using BookingHotel.Domain.Entities;
using BookingHotel.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingHotel.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VouchersController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IMediator _mediator;

    public VouchersController(ApplicationDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetVouchers()
    {
        var vouchers = await _db.Vouchers.OrderByDescending(v => v.CreatedAt).Select(v => ToDto(v)).ToListAsync();
        return Ok(vouchers);
    }

    [HttpGet("valid")]
    public async Task<IActionResult> GetValidVouchers(decimal orderAmount)
    {
        var result = await _mediator.Send(new GetValidVouchersQuery { OrderAmount = orderAmount });
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateVoucher(CreateVoucherRequest request)
    {
        if (!IsValidDiscountType(request.DiscountType))
            return BadRequest("Invalid discount type");

        if (await _db.Vouchers.AnyAsync(v => v.VoucherCode == request.VoucherCode))
            return BadRequest("Voucher code already exists");

        var voucher = new Voucher
        {
            VoucherCode = request.VoucherCode,
            DiscountType = request.DiscountType,
            DiscountValue = request.DiscountValue,
            MinOrderAmount = request.MinOrderAmount,
            MaxDiscount = request.MaxDiscount,
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo,
            UsageLimit = request.UsageLimit,
            IsActive = true
        };

        _db.Vouchers.Add(voucher);
        await _db.SaveChangesAsync();
        return Ok(ToDto(voucher));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateVoucher(int id, UpdateVoucherRequest request)
    {
        var voucher = await _db.Vouchers.FindAsync(id);
        if (voucher is null)
            return NotFound("Voucher not found");

        if (request.DiscountType is not null && !IsValidDiscountType(request.DiscountType))
            return BadRequest("Invalid discount type");

        voucher.DiscountType = request.DiscountType ?? voucher.DiscountType;
        voucher.DiscountValue = request.DiscountValue ?? voucher.DiscountValue;
        voucher.MinOrderAmount = request.MinOrderAmount;
        voucher.MaxDiscount = request.MaxDiscount;
        voucher.ValidFrom = request.ValidFrom ?? voucher.ValidFrom;
        voucher.ValidTo = request.ValidTo ?? voucher.ValidTo;
        voucher.UsageLimit = request.UsageLimit;
        await _db.SaveChangesAsync();
        return Ok(ToDto(voucher));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateVoucherStatusRequest request)
    {
        var voucher = await _db.Vouchers.FindAsync(id);
        if (voucher is null)
            return NotFound("Voucher not found");

        voucher.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        return Ok(true);
    }

    [Authorize]
    [HttpPost("apply")]
    public async Task<IActionResult> ApplyVoucher(ApplyVoucherRequest request)
    {
        var result = await _mediator.Send(new ApplyVoucherCommand
        {
            VoucherCode = request.VoucherCode,
            OrderAmount = request.OrderAmount
        });

        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    private static bool IsValidDiscountType(string discountType) =>
        discountType is "Percentage" or "FixedAmount";

    private static VoucherDto ToDto(Voucher voucher) => new()
    {
        Id = voucher.Id,
        VoucherCode = voucher.VoucherCode,
        DiscountType = voucher.DiscountType,
        DiscountValue = voucher.DiscountValue,
        MinOrderAmount = voucher.MinOrderAmount,
        MaxDiscount = voucher.MaxDiscount,
        ValidFrom = voucher.ValidFrom,
        ValidTo = voucher.ValidTo,
        UsageLimit = voucher.UsageLimit,
        UsedCount = voucher.UsedCount,
        IsActive = voucher.IsActive
    };
}

public record CreateVoucherRequest(string VoucherCode, string DiscountType, decimal DiscountValue, decimal? MinOrderAmount, decimal? MaxDiscount, DateTime ValidFrom, DateTime ValidTo, int? UsageLimit);
public record UpdateVoucherRequest(string? DiscountType, decimal? DiscountValue, decimal? MinOrderAmount, decimal? MaxDiscount, DateTime? ValidFrom, DateTime? ValidTo, int? UsageLimit);
public record UpdateVoucherStatusRequest(bool IsActive);

using AutoMapper;
using BookingHotel.API.Controllers;
using BookingHotel.Application.Common.Mappings;
using BookingHotel.Application.DTOs.Payments;
using BookingHotel.Application.Features.Bookings.Commands.CheckOut;
using BookingHotel.Application.Features.Bookings.Commands.ConfirmBooking;
using BookingHotel.Application.Features.Payments.Commands.ProcessPayment;
using BookingHotel.Application.Interfaces.Repositories;
using BookingHotel.Application.Interfaces.Services;
using BookingHotel.Domain.Common;
using BookingHotel.Domain.Entities;
using BookingHotel.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BookingHotel.API.Tests.Controllers;

public class ApiBugFixTests
{
    [Fact]
    public async Task ProcessPayment_rejects_payment_for_another_users_booking()
    {
        var bookingRepo = new Mock<IBookingRepository>();
        var paymentRepo = new Mock<IPaymentRepository>();
        var vnpay = new Mock<IVNPayService>();
        var momo = new Mock<IMoMoService>();
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();
        bookingRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Booking
        {
            Id = 1,
            UserId = 10,
            Status = "Pending",
            TotalAmount = 100m
        });
        var handler = new ProcessPaymentCommandHandler(bookingRepo.Object, paymentRepo.Object, vnpay.Object, momo.Object, mapper);

        var result = await handler.Handle(new ProcessPaymentCommand
        {
            BookingId = 1,
            UserId = 20,
            PaymentMethod = "Cash"
        }, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        paymentRepo.Verify(r => r.CreateAsync(It.IsAny<Payment>()), Times.Never);
    }

    [Fact]
    public async Task CreateRoom_rejects_room_type_from_another_hotel()
    {
        await using var db = CreateDbContext();
        db.Hotels.Add(new Hotel { Id = 1, ManagerId = 7, HotelName = "A", Address = "A", City = "Hue", Status = "Approved" });
        db.Hotels.Add(new Hotel { Id = 2, ManagerId = 7, HotelName = "B", Address = "B", City = "Hue", Status = "Approved" });
        db.RoomTypes.Add(new RoomType { Id = 2, HotelId = 2, TypeName = "Other", Capacity = 2, Price = 100m });
        await db.SaveChangesAsync();
        var controller = new RoomsController(db, Mock.Of<IMediator>());
        controller.ControllerContext = AdminContext();

        var result = await controller.CreateRoom(1, new CreateRoomRequest(2, "101", 1, "Available", null));

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Room type does not belong to this hotel", badRequest.Value);
        Assert.Empty(db.Rooms);
    }

    [Fact]
    public async Task UpdateRoom_rejects_room_type_from_another_hotel()
    {
        await using var db = CreateDbContext();
        db.Hotels.Add(new Hotel { Id = 1, ManagerId = 7, HotelName = "A", Address = "A", City = "Hue", Status = "Approved" });
        db.Hotels.Add(new Hotel { Id = 2, ManagerId = 7, HotelName = "B", Address = "B", City = "Hue", Status = "Approved" });
        db.RoomTypes.Add(new RoomType { Id = 1, HotelId = 1, TypeName = "Own", Capacity = 2, Price = 100m });
        db.RoomTypes.Add(new RoomType { Id = 2, HotelId = 2, TypeName = "Other", Capacity = 2, Price = 100m });
        db.Rooms.Add(new Room { Id = 1, HotelId = 1, RoomTypeId = 1, RoomNumber = "101", Status = "Available" });
        await db.SaveChangesAsync();
        var controller = new RoomsController(db, Mock.Of<IMediator>());
        controller.ControllerContext = AdminContext();

        var result = await controller.UpdateRoom(1, new UpdateRoomRequest(2, null, null, null, null, null));

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Room type does not belong to this hotel", badRequest.Value);
        Assert.Equal(1, (await db.Rooms.FindAsync(1))!.RoomTypeId);
    }

    [Fact]
    public async Task Payment_admin_status_rejects_invalid_status()
    {
        await using var db = CreateDbContext();
        db.Payments.Add(new Payment { Id = 1, BookingId = 1, UserId = 1, Amount = 100m, PaymentMethod = "Cash", PaymentStatus = "Pending" });
        await db.SaveChangesAsync();
        var controller = new PaymentsController(Mock.Of<IMediator>(), new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build(), db);

        var result = await controller.UpdateAdminStatus(1, new UpdatePaymentAdminStatusRequest("BadStatus"));

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid payment status", badRequest.Value);
        Assert.Equal("Pending", (await db.Payments.FindAsync(1))!.PaymentStatus);
    }

    [Fact]
    public async Task Voucher_create_rejects_invalid_discount_type()
    {
        await using var db = CreateDbContext();
        var controller = new VouchersController(db, Mock.Of<IMediator>());

        var result = await controller.CreateVoucher(new CreateVoucherRequest("BAD", "Invalid", 10m, null, null, DateTime.UtcNow, DateTime.UtcNow.AddDays(1), null));

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid discount type", badRequest.Value);
        Assert.Empty(db.Vouchers);
    }

    [Fact]
    public async Task ConfirmBooking_returns_success_when_email_sending_fails_after_status_update()
    {
        var bookingRepo = new Mock<IBookingRepository>();
        var userRepo = new Mock<IUserRepository>();
        var email = new Mock<IEmailService>();
        var booking = new Booking
        {
            Id = 1,
            UserId = 7,
            BookingCode = "BK-1",
            Status = "Pending",
            Hotel = new Hotel { HotelName = "Hotel A" }
        };
        bookingRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(booking);
        userRepo.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new User { Id = 7, Email = "u@test.com", FullName = "User" });
        email.Setup(e => e.SendBookingConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>()))
            .ThrowsAsync(new InvalidOperationException("SMTP down"));
        var handler = new ConfirmBookingCommandHandler(bookingRepo.Object, userRepo.Object, email.Object);

        var result = await handler.Handle(new ConfirmBookingCommand { BookingId = 1 }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Confirmed", booking.Status);
    }

    [Fact]
    public async Task CheckOut_saves_booking_and_rooms_once()
    {
        var bookingRepo = new Mock<IBookingRepository>();
        var roomRepo = new Mock<IRoomRepository>();
        var room = new Room { Id = 1, Status = "Occupied" };
        var booking = new Booking
        {
            Id = 1,
            Status = "CheckedIn",
            BookingDetails = { new BookingDetail { Room = room } }
        };
        bookingRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(booking);
        var handler = new CheckOutCommandHandler(bookingRepo.Object, roomRepo.Object);

        var result = await handler.Handle(new CheckOutCommand { BookingId = 1 }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("CheckedOut", booking.Status);
        Assert.Equal("Cleaning", room.Status);
        bookingRepo.Verify(r => r.Update(booking), Times.Once);
        roomRepo.Verify(r => r.Update(It.IsAny<Room>()), Times.Never);
    }

    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private static ControllerContext AdminContext()
    {
        var user = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[]
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Admin")
        }, "TestAuth"));
        return new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
    }
}

using BookingHotel.API.Controllers;
using BookingHotel.Application.Features.Payments.Commands.UpdatePaymentStatus;
using BookingHotel.Domain.Common;
using BookingHotel.Infrastructure.Data;
using BookingHotel.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace BookingHotel.API.Tests.Controllers;

public class PaymentCallbackTests
{
    [Fact]
    public void ValidateCallbackToken_accepts_configured_token()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["PaymentCallback:Token"] = "secret" })
            .Build();

        Assert.True(PaymentsController.ValidateCallbackToken("secret", configuration));
    }

    [Fact]
    public void ValidateCallbackToken_rejects_wrong_token()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["PaymentCallback:Token"] = "secret" })
            .Build();

        Assert.False(PaymentsController.ValidateCallbackToken("bad", configuration));
    }

    [Fact]
    public async Task VNPayCallback_Verifies_Own_Generated_Signature()
    {
        // Arrange
        var secret = "AZNLRGTYUWFZRXRTXGZRZWXGZWXGZWXG";
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> 
            { 
                ["VNPay:TmnCode"] = "2QXG2Y4R",
                ["VNPay:HashSecret"] = secret,
                ["VNPay:Url"] = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html"
            })
            .Build();

        var vnpayService = new VNPayService(configuration);
        
        var bookingCode = "BK-00120260510-0001";
        var amount = 1500000m;
        var returnUrl = "http://localhost:5000/payments/success";
        var ip = "192.168.1.1";
        
        var paymentUrl = vnpayService.CreatePaymentUrl(amount, bookingCode, returnUrl, ip);
        
        var uri = new Uri(paymentUrl);
        
        // Setup controller
        var mediatorMock = new Mock<IMediator>();
        mediatorMock.Setup(m => m.Send(It.IsAny<UpdatePaymentStatusCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
            
        var dbOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var db = new ApplicationDbContext(dbOptions);
        
        var controller = new PaymentsController(mediatorMock.Object, configuration, db);
        
        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString(uri.Query);
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        
        // Act
        var result = await controller.VNPayCallback();
        
        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.True((bool)okResult.Value!);
    }
}


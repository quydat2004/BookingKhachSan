using System.Security.Claims;
using BookingHotel.API.Controllers;
using BookingHotel.Application.DTOs.Auth;
using BookingHotel.Application.Features.Auth.Commands.ChangePassword;
using BookingHotel.Application.Features.Auth.Commands.Login;
using BookingHotel.Application.Features.Auth.Commands.Register;
using BookingHotel.Application.Features.Auth.Queries.GetProfile;
using BookingHotel.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BookingHotel.API.Tests.Controllers;

public class AuthControllerTests
{
    [Fact]
    public async Task Register_returns_ok_with_token_when_command_succeeds()
    {
        var mediator = new Mock<IMediator>();
        var token = new TokenDto { AccessToken = "token", Email = "user@test.com", FullName = "User", Role = "Customer" };
        mediator.Setup(m => m.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TokenDto>.Success(token));
        var controller = new AuthController(mediator.Object);

        var result = await controller.Register(new RegisterRequest
        {
            FullName = "User",
            Email = "user@test.com",
            Password = "Password123!"
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(token, ok.Value);
    }

    [Fact]
    public async Task Login_returns_bad_request_when_command_fails()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TokenDto>.Failure("Invalid email or password", "INVALID_CREDENTIALS"));
        var controller = new AuthController(mediator.Object);

        var result = await controller.Login(new LoginRequest { Email = "bad@test.com", Password = "wrong" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid email or password", badRequest.Value);
    }

    [Fact]
    public async Task Profile_sends_current_user_id_to_query()
    {
        var mediator = new Mock<IMediator>();
        var profile = new ProfileDto { UserId = 7, Email = "user@test.com", FullName = "User", Role = "Customer" };
        mediator.Setup(m => m.Send(It.Is<GetProfileQuery>(q => q.UserId == 7), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProfileDto>.Success(profile));
        var controller = new AuthController(mediator.Object);
        controller.ControllerContext = CreateContext(7);

        var result = await controller.Profile();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(profile, ok.Value);
    }

    [Fact]
    public async Task ChangePassword_sends_current_user_id_to_command()
    {
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.Is<ChangePasswordCommand>(c => c.UserId == 7 && c.CurrentPassword == "old" && c.NewPassword == "new"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        var controller = new AuthController(mediator.Object);
        controller.ControllerContext = CreateContext(7);

        var result = await controller.ChangePassword(new ChangePasswordRequest("old", "new"));

        Assert.IsType<OkObjectResult>(result);
    }

    private static ControllerContext CreateContext(int userId)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        }, "TestAuth"));

        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }
}

using System.Reflection;
using BookingHotel.API.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.API.Tests.Controllers;

public class ApiSurfaceTests
{
    [Theory]
    [InlineData(typeof(UsersController), "api/[controller]")]
    [InlineData(typeof(VouchersController), "api/[controller]")]
    [InlineData(typeof(HotelsController), "api/[controller]")]
    [InlineData(typeof(RoomsController), "api/[controller]")]
    [InlineData(typeof(RoomTypesController), "api/[controller]")]
    [InlineData(typeof(AmenitiesController), "api/[controller]")]
    [InlineData(typeof(NotificationsController), "api/[controller]")]
    public void Api_controller_uses_api_controller_route(Type controllerType, string route)
    {
        Assert.NotNull(controllerType.GetCustomAttribute<ApiControllerAttribute>());
        Assert.Equal(route, controllerType.GetCustomAttribute<RouteAttribute>()?.Template);
    }

    [Theory]
    [InlineData(typeof(UsersController), "GetUsers")]
    [InlineData(typeof(UsersController), "GetUser")]
    [InlineData(typeof(UsersController), "UpdateUser")]
    [InlineData(typeof(UsersController), "UpdateStatus")]
    [InlineData(typeof(UsersController), "UpdateRole")]
    [InlineData(typeof(VouchersController), "GetVouchers")]
    [InlineData(typeof(VouchersController), "GetValidVouchers")]
    [InlineData(typeof(VouchersController), "CreateVoucher")]
    [InlineData(typeof(VouchersController), "UpdateVoucher")]
    [InlineData(typeof(VouchersController), "UpdateStatus")]
    [InlineData(typeof(VouchersController), "ApplyVoucher")]
    [InlineData(typeof(HotelsController), "Search")]
    [InlineData(typeof(HotelsController), "GetHotel")]
    [InlineData(typeof(HotelsController), "CreateHotel")]
    [InlineData(typeof(HotelsController), "UpdateHotel")]
    [InlineData(typeof(HotelsController), "DeleteHotel")]
    [InlineData(typeof(HotelsController), "GetPending")]
    [InlineData(typeof(HotelsController), "Approve")]
    [InlineData(typeof(HotelsController), "Reject")]
    [InlineData(typeof(HotelsController), "UploadImage")]
    [InlineData(typeof(RoomsController), "GetRooms")]
    [InlineData(typeof(RoomsController), "CreateRoom")]
    [InlineData(typeof(RoomsController), "UpdateRoom")]
    [InlineData(typeof(RoomsController), "SearchAvailable")]
    [InlineData(typeof(RoomTypesController), "GetRoomTypes")]
    [InlineData(typeof(RoomTypesController), "CreateRoomType")]
    [InlineData(typeof(RoomTypesController), "UpdateRoomType")]
    [InlineData(typeof(AmenitiesController), "GetAmenities")]
    [InlineData(typeof(AmenitiesController), "CreateAmenity")]
    [InlineData(typeof(AmenitiesController), "UpdateAmenity")]
    [InlineData(typeof(AmenitiesController), "DeleteAmenity")]
    [InlineData(typeof(AmenitiesController), "SetHotelAmenities")]
    [InlineData(typeof(NotificationsController), "SendTestEmail")]
    [InlineData(typeof(BookingsController), "GetAll")]
    [InlineData(typeof(BookingsController), "GetManagerBookings")]
    [InlineData(typeof(PaymentsController), "Callback")]
    [InlineData(typeof(PaymentsController), "Return")]
    [InlineData(typeof(PaymentsController), "ValidateCallbackToken")]
    [InlineData(typeof(HotelsController), "UploadRoomTypeImage")]
    [InlineData(typeof(ReviewsController), "GetPending")]
    [InlineData(typeof(ReviewsController), "Approve")]
    [InlineData(typeof(ReviewsController), "Reject")]
    public void Api_controller_exposes_expected_action(Type controllerType, string actionName)
    {
        Assert.NotNull(controllerType.GetMethod(actionName));
    }
}

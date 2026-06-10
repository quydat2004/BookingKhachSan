using AutoMapper;
using BookingHotel.Application.Common.Mappings;
using BookingHotel.Application.Features.Bookings.Commands.CreateBooking;
using BookingHotel.Application.Interfaces.Repositories;
using BookingHotel.Domain.Entities;
using Moq;

namespace BookingHotel.API.Tests.Controllers;

public class CreateBookingCommandTests
{
    [Fact]
    public async Task Handle_returns_booking_dto_after_creating_booking()
    {
        var bookingRepo = new Mock<IBookingRepository>();
        var roomRepo = new Mock<IRoomRepository>();
        var hotelRepo = new Mock<IHotelRepository>();
        var voucherRepo = new Mock<IVoucherRepository>();
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();

        hotelRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Hotel
        {
            Id = 1,
            HotelName = "Hotel A",
            Status = "Approved"
        });

        roomRepo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(new Room
        {
            Id = 10,
            HotelId = 1,
            RoomTypeId = 2,
            RoomNumber = "101",
            RoomType = new RoomType
            {
                Id = 2,
                HotelId = 1,
                TypeName = "Deluxe",
                Price = 100m
            }
        });

        bookingRepo.Setup(r => r.IsRoomAvailableAsync(10, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync(true);
        bookingRepo.Setup(r => r.CreateAsync(It.IsAny<Booking>()))
            .ReturnsAsync((Booking b) => b);

        var handler = new CreateBookingCommandHandler(
            bookingRepo.Object,
            roomRepo.Object,
            hotelRepo.Object,
            voucherRepo.Object,
            mapper);

        var result = await handler.Handle(new CreateBookingCommand
        {
            UserId = 7,
            HotelId = 1,
            RoomIds = new List<int> { 10 },
            CheckInDate = new DateTime(2026, 7, 1),
            CheckOutDate = new DateTime(2026, 7, 3),
            NumberOfGuests = 2
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("Hotel A", result.Data!.HotelName);
        Assert.Single(result.Data.Details);
        Assert.Equal("101", result.Data.Details[0].RoomNumber);
    }
}

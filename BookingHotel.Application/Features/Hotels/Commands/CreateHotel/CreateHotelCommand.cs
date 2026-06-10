using MediatR;
using BookingHotel.Domain.Common;
using BookingHotel.Domain.Entities;
using BookingHotel.Domain.Exceptions;
using BookingHotel.Application.Interfaces.Repositories;
using BookingHotel.Application.Interfaces.Services;
using AutoMapper;
using BookingHotel.Application.DTOs.Hotels;

namespace BookingHotel.Application.Features.Hotels.Commands.CreateHotel;

public record CreateHotelCommand : IRequest<Result<HotelDto>>
{
    public int ManagerId { get; init; }
    public string HotelName { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string? District { get; init; }
    public string? Description { get; init; }
    public byte StarRating { get; init; } = 3;
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? Website { get; init; }
    public decimal? BasePrice { get; init; }
}

public class CreateHotelCommandHandler : IRequestHandler<CreateHotelCommand, Result<HotelDto>>
{
    private readonly IHotelRepository _hotelRepo;
    private readonly IMapper _mapper;

    public CreateHotelCommandHandler(IHotelRepository hotelRepo, IMapper mapper)
    {
        _hotelRepo = hotelRepo;
        _mapper = mapper;
    }

    public async Task<Result<HotelDto>> Handle(CreateHotelCommand request, CancellationToken ct)
    {
        var hotel = new Hotel
        {
            ManagerId = request.ManagerId,
            HotelName = request.HotelName,
            Address = request.Address,
            City = request.City,
            District = request.District,
            Description = request.Description,
            StarRating = request.StarRating,
            Phone = request.Phone,
            Email = request.Email,
            Website = request.Website,
            Status = "Pending"
        };

        if (request.BasePrice.HasValue && request.BasePrice.Value > 0)
        {
            var roomType = new RoomType
            {
                Hotel = hotel,
                TypeName = "Standard",
                Description = "Phòng tiêu chuẩn (tạo tự động)",
                Capacity = 2,
                BedCount = 1,
                BedType = "Double",
                RoomSize = 25,
                Price = request.BasePrice.Value,
                WeekendPrice = request.BasePrice.Value * 1.2m,
                HolidayPrice = request.BasePrice.Value * 1.5m,
                MaxAdults = 2,
                MaxChildren = 1,
                IsActive = true
            };

            var room101 = new Room
            {
                Hotel = hotel,
                RoomType = roomType,
                RoomNumber = "101",
                FloorNumber = 1,
                Status = "Available",
                IsActive = true
            };

            hotel.RoomTypes.Add(roomType);
            hotel.Rooms.Add(room101);
        }

        await _hotelRepo.CreateAsync(hotel);
        return Result<HotelDto>.Success(_mapper.Map<HotelDto>(hotel));
    }
}

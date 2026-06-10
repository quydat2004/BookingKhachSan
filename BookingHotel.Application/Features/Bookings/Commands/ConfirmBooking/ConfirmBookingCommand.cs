using MediatR;
using BookingHotel.Domain.Common;
using BookingHotel.Application.Interfaces.Repositories;
using BookingHotel.Application.Interfaces.Services;

namespace BookingHotel.Application.Features.Bookings.Commands.ConfirmBooking;

public record ConfirmBookingCommand : IRequest<Result<Unit>>
{
    public int BookingId { get; init; }
}

public class ConfirmBookingCommandHandler : IRequestHandler<ConfirmBookingCommand, Result<Unit>>
{
    private readonly IBookingRepository _bookingRepo;
    private readonly IUserRepository _userRepo;
    private readonly IEmailService _emailService;

    public ConfirmBookingCommandHandler(IBookingRepository bookingRepo, IUserRepository userRepo, IEmailService emailService)
    {
        _bookingRepo = bookingRepo;
        _userRepo = userRepo;
        _emailService = emailService;
    }

    public async Task<Result<Unit>> Handle(ConfirmBookingCommand request, CancellationToken ct)
    {
        var booking = await _bookingRepo.GetByIdAsync(request.BookingId);
        if (booking is null)
            return Result<Unit>.Failure("Booking not found", "NOT_FOUND");

        if (booking.Status != "Pending")
            return Result<Unit>.Failure("Only pending bookings can be confirmed", "INVALID_STATUS");

        booking.Status = "Confirmed";
        _bookingRepo.Update(booking);

        var user = await _userRepo.GetByIdAsync(booking.UserId);
        if (user is not null)
        {
            try
            {
                await _emailService.SendBookingConfirmationAsync(
                    user.Email,
                    user.FullName,
                    booking.BookingCode,
                    booking.Hotel.HotelName,
                    booking.CheckInDate,
                    booking.CheckOutDate,
                    booking.TotalAmount);
            }
            catch
            {
                // Email notification failure must not roll back a confirmed booking.
            }
        }

        return Result<Unit>.Success(Unit.Value);
    }
}

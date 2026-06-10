namespace BookingHotel.Web.Models;

public class WebLoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class WebRegisterRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class WebLoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class WebHotelSearchRequest
{
    public string? City { get; set; }
    public string? Keyword { get; set; }
    public byte? MinRating { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class WebHotelListItem
{
    public int Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? District { get; set; }
    public byte StarRating { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public decimal? MinPrice { get; set; }
    public double? AvgRating { get; set; }
    public int TotalReviews { get; set; }
}

public class WebHotelDetail
{
    public int Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? District { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Description { get; set; }
    public byte StarRating { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Status { get; set; }
    public List<string> Images { get; set; } = [];
    public List<WebHotelAmenity> Amenities { get; set; } = [];
    public List<WebRoomTypeSummary> RoomTypes { get; set; } = [];
    public double? AvgRating { get; set; }
    public int TotalReviews { get; set; }
}

public class WebHotelAmenity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? IconClass { get; set; }
}

public class WebRoomTypeSummary
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int BedCount { get; set; }
    public decimal Price { get; set; }
    public int AvailableRooms { get; set; }
}

public class WebReviewListItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int HotelId { get; set; }
    public byte Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
}

public class WebHotelsIndexViewModel
{
    public WebHotelSearchRequest Search { get; set; } = new();
    public IReadOnlyList<WebHotelListItem> Hotels { get; set; } = [];
}

public class WebHotelDetailsViewModel
{
    public WebHotelDetail? Hotel { get; set; }
    public IReadOnlyList<WebReviewListItem> Reviews { get; set; } = [];
}

public class WebRoomListItem
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int? FloorNumber { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class WebCreateBookingRequest
{
    public int HotelId { get; set; }
    public int RoomTypeId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);
    public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(2);
    public int NumberOfGuests { get; set; } = 2;
    public string? SpecialRequests { get; set; }
    public string? VoucherCode { get; set; }
}

public class WebBookingDto
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int NumberOfGuests { get; set; }
    public string? SpecialRequests { get; set; }
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<WebBookingDetailDto> Details { get; set; } = [];
    public List<WebBookingPaymentDto> Payments { get; set; } = [];
}

public class WebBookingDetailDto
{
    public int DetailId { get; set; }
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}

public class WebBookingPaymentDto
{
    public int PaymentId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime? PaymentDate { get; set; }
}

public class WebBookingCreateViewModel
{
    public WebHotelDetail? Hotel { get; set; }
    public IReadOnlyList<WebRoomListItem> Rooms { get; set; } = [];
    public WebCreateBookingRequest Request { get; set; } = new();
}

public class WebPaymentRequest
{
    public int BookingId { get; set; }
    public string PaymentMethod { get; set; } = "VNPay";
    public string? ReturnUrl { get; set; }
}

public class WebPaymentDto
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public string? PaymentGateway { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? PaymentUrl { get; set; }
}

public class WebPaymentProcessViewModel
{
    public WebBookingDto? Booking { get; set; }
    public WebPaymentRequest Request { get; set; } = new();
}

public class WebCreateReviewRequest
{
    public int HotelId { get; set; }
    public int BookingId { get; set; }
    public byte Rating { get; set; } = 5;
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public byte? StaffRating { get; set; }
    public byte? CleanlinessRating { get; set; }
    public byte? ComfortRating { get; set; }
    public byte? LocationRating { get; set; }
    public byte? ValueRating { get; set; }
    public bool IsAnonymous { get; set; }
}

public class WebReviewCreateViewModel
{
    public WebBookingDto? Booking { get; set; }
    public WebCreateReviewRequest Request { get; set; } = new();
}

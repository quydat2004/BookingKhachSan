namespace BookingHotel.Admin.Models;

public class AdminPaymentListItem
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string HotelName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public string? PaymentGateway { get; set; }
    public DateTime? PaymentDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminPaymentsViewModel
{
    public string? Status { get; set; }
    public string? Method { get; set; }
    public IReadOnlyList<AdminPaymentListItem> Payments { get; set; } = [];
}

public class AdminRoomTypeListItem
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string TypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public int BedCount { get; set; }
    public string? BedType { get; set; }
    public decimal Price { get; set; }
    public decimal? WeekendPrice { get; set; }
    public bool IsActive { get; set; }
    public int RoomCount { get; set; }
}

public class AdminRoomTypeDetailDto
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string TypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public int BedCount { get; set; } = 1;
    public string? BedType { get; set; }
    public decimal? RoomSize { get; set; }
    public decimal Price { get; set; }
    public decimal? WeekendPrice { get; set; }
    public decimal? HolidayPrice { get; set; }
    public int MaxAdults { get; set; } = 2;
    public int MaxChildren { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}

public class AdminRoomListItem
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public int RoomTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int? FloorNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class AdminRoomDetailDto
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public int RoomTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int? FloorNumber { get; set; }
    public string Status { get; set; } = "Available";
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
}

public class AdminAmenityListItem
{
    public int Id { get; set; }
    public string AmenityName { get; set; } = string.Empty;
    public string? IconClass { get; set; }
    public string? Category { get; set; }
    public bool IsActive { get; set; }
}

public class AdminVoucherListItem
{
    public int Id { get; set; }
    public string VoucherCode { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscount { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public int? UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public bool IsActive { get; set; }
}

public class SendNotificationRequest
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = "BookingKS thông báo";
    public string Body { get; set; } = string.Empty;
}

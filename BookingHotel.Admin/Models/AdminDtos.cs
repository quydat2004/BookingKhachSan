namespace BookingHotel.Admin.Models;

public class AdminLoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class AdminLoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class AdminBookingListItem
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string HotelName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AdminHotelListItem
{
    public int Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public byte StarRating { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ManagerName { get; set; }
    public decimal? MinPrice { get; set; }
    public double? AvgRating { get; set; }
    public int TotalReviews { get; set; }
}

public class AdminReviewListItem
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public byte Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
}

public class AdminDashboardViewModel
{
    public IReadOnlyList<AdminBookingListItem> Bookings { get; set; } = [];
    public IReadOnlyList<AdminHotelListItem> PendingHotels { get; set; } = [];
    public IReadOnlyList<AdminReviewListItem> PendingReviews { get; set; } = [];

    public int PendingBookings => Bookings.Count(x => x.Status == "Pending");
    public int ConfirmedBookings => Bookings.Count(x => x.Status == "Confirmed");
    public int CheckedInBookings => Bookings.Count(x => x.Status == "CheckedIn");
    public decimal TodayRevenue => Bookings.Where(x => x.CreatedAt.Date == DateTime.Today).Sum(x => x.TotalAmount);
}

public class AdminBookingsViewModel
{
    public string? Status { get; set; }
    public IReadOnlyList<AdminBookingListItem> Bookings { get; set; } = [];
}

public class AdminHotelsViewModel
{
    public IReadOnlyList<AdminHotelListItem> PendingHotels { get; set; } = [];
    public IReadOnlyList<AdminHotelListItem> Hotels { get; set; } = [];
}

public class AdminHotelDetailDto
{
    public int Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? District { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Description { get; set; }
    public byte StarRating { get; set; } = 3;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public List<string> Images { get; set; } = new();
    public decimal? BasePrice { get; set; }
}

public class AdminCreateHotelRequest
{
    public string HotelName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? District { get; set; }
    public string? Description { get; set; }
    public byte StarRating { get; set; } = 3;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public decimal? BasePrice { get; set; }
}

public class AdminUpdateHotelRequest
{
    public string HotelName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? District { get; set; }
    public string? Description { get; set; }
    public byte StarRating { get; set; } = 3;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
}

public class AdminUserListItem
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class AdminUsersViewModel
{
    public string? Keyword { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
    public IReadOnlyList<AdminUserListItem> Users { get; set; } = [];
}

public class PaginationSearchInput
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SearchValue { get; set; } = string.Empty;
}

public class PageRepresentation
{
    public int Page { get; set; }
    public bool IsCurrent { get; set; }
    public bool IsEllipsis { get; set; }
}

public class PagedResult<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int RowCount { get; set; }
    public int PageCount => RowCount > 0 ? (int)Math.Ceiling((double)RowCount / PageSize) : 0;
    public IReadOnlyList<T> DataItems { get; set; } = [];

    public List<PageRepresentation> GetDisplayPages()
    {
        var list = new List<PageRepresentation>();
        int totalPages = PageCount;
        int currentPage = Page;

        if (totalPages <= 7)
        {
            for (int i = 1; i <= totalPages; i++)
            {
                list.Add(new PageRepresentation { Page = i, IsCurrent = i == currentPage });
            }
        }
        else
        {
            list.Add(new PageRepresentation { Page = 1, IsCurrent = 1 == currentPage });

            if (currentPage > 4)
            {
                list.Add(new PageRepresentation { IsEllipsis = true });
            }

            int start = Math.Max(2, currentPage - 2);
            int end = Math.Min(totalPages - 1, currentPage + 2);

            for (int i = start; i <= end; i++)
            {
                list.Add(new PageRepresentation { Page = i, IsCurrent = i == currentPage });
            }

            if (currentPage < totalPages - 3)
            {
                list.Add(new PageRepresentation { IsEllipsis = true });
            }

            list.Add(new PageRepresentation { Page = totalPages, IsCurrent = totalPages == currentPage });
        }

        return list;
    }
}

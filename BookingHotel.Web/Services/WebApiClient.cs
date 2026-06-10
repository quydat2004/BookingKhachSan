using System.Net.Http.Json;
using BookingHotel.Web.Models;

namespace BookingHotel.Web.Services;

public interface IWebApiClient
{
    Task<WebLoginResponse?> LoginAsync(WebLoginRequest request, CancellationToken cancellationToken = default);
    Task<bool> RegisterAsync(WebRegisterRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WebHotelListItem>> SearchHotelsAsync(WebHotelSearchRequest request, CancellationToken cancellationToken = default);
    Task<WebHotelDetail?> GetHotelAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WebReviewListItem>> GetHotelReviewsAsync(int hotelId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WebRoomListItem>> GetRoomsAsync(int hotelId, CancellationToken cancellationToken = default);
    Task<WebBookingDto?> CreateBookingAsync(string? token, WebCreateBookingRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WebBookingDto>> GetBookingHistoryAsync(string? token, CancellationToken cancellationToken = default);
    Task<WebBookingDto?> GetBookingAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> CancelBookingAsync(string? token, int id, string reason, CancellationToken cancellationToken = default);
    Task<WebPaymentDto?> ProcessPaymentAsync(string? token, WebPaymentRequest request, CancellationToken cancellationToken = default);
    Task<WebPaymentDto?> GetPaymentStatusAsync(string? token, int bookingId, CancellationToken cancellationToken = default);
    Task<bool> CreateReviewAsync(string? token, WebCreateReviewRequest request, CancellationToken cancellationToken = default);
    Task<bool> SimulatePaymentCallbackAsync(string transactionId, string bookingCode, string status, string paymentGateway, CancellationToken cancellationToken = default);
    Task<bool> ProcessVNPayCallbackAsync(IDictionary<string, string> parameters, CancellationToken cancellationToken = default);
}

public class WebApiClient : IWebApiClient
{
    private readonly HttpClient _httpClient;

    public WebApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WebLoginResponse?> LoginAsync(WebLoginRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<WebLoginResponse>(cancellationToken);
    }

    public async Task<bool> RegisterAsync(WebRegisterRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<IReadOnlyList<WebHotelListItem>> SearchHotelsAsync(WebHotelSearchRequest request, CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.City)) query.Add($"city={Uri.EscapeDataString(request.City)}");
        if (!string.IsNullOrWhiteSpace(request.Keyword)) query.Add($"keyword={Uri.EscapeDataString(request.Keyword)}");
        if (request.MinRating.HasValue) query.Add($"minRating={request.MinRating.Value}");
        if (request.MinPrice.HasValue) query.Add($"minPrice={request.MinPrice.Value}");
        if (request.MaxPrice.HasValue) query.Add($"maxPrice={request.MaxPrice.Value}");
        if (request.CheckIn.HasValue) query.Add($"checkIn={request.CheckIn.Value:yyyy-MM-dd}");
        if (request.CheckOut.HasValue) query.Add($"checkOut={request.CheckOut.Value:yyyy-MM-dd}");
        query.Add($"page={Math.Max(1, request.Page)}");
        query.Add($"pageSize={Math.Clamp(request.PageSize, 1, 100)}");

        var path = "api/hotels/search?" + string.Join("&", query);
        return await _httpClient.GetFromJsonAsync<List<WebHotelListItem>>(path, cancellationToken) ?? [];
    }

    public async Task<WebHotelDetail?> GetHotelAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<WebHotelDetail>($"api/hotels/{id}", cancellationToken);
    }

    public async Task<IReadOnlyList<WebReviewListItem>> GetHotelReviewsAsync(int hotelId, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<List<WebReviewListItem>>($"api/reviews/hotel/{hotelId}", cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<WebRoomListItem>> GetRoomsAsync(int hotelId, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<List<WebRoomListItem>>($"api/rooms/hotel/{hotelId}", cancellationToken) ?? [];
    }

    public async Task<WebBookingDto?> CreateBookingAsync(string? token, WebCreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        var body = new
        {
            request.HotelId,
            RoomIds = new[] { request.RoomId },
            request.CheckInDate,
            request.CheckOutDate,
            request.NumberOfGuests,
            request.SpecialRequests,
            request.VoucherCode
        };
        using var message = WebApiRequest.CreateJson(HttpMethod.Post, "api/bookings", body, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<WebBookingDto>(cancellationToken);
    }

    public async Task<IReadOnlyList<WebBookingDto>> GetBookingHistoryAsync(string? token, CancellationToken cancellationToken = default)
    {
        using var request = WebApiRequest.Create(HttpMethod.Get, "api/bookings/history", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return [];
        return await response.Content.ReadFromJsonAsync<List<WebBookingDto>>(cancellationToken) ?? [];
    }

    public async Task<WebBookingDto?> GetBookingAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = WebApiRequest.Create(HttpMethod.Get, $"api/bookings/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<WebBookingDto>(cancellationToken);
    }

    public async Task<bool> CancelBookingAsync(string? token, int id, string reason, CancellationToken cancellationToken = default)
    {
        using var request = WebApiRequest.CreateJson(HttpMethod.Post, $"api/bookings/{id}/cancel", reason, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<WebPaymentDto?> ProcessPaymentAsync(string? token, WebPaymentRequest request, CancellationToken cancellationToken = default)
    {
        using var message = WebApiRequest.CreateJson(HttpMethod.Post, "api/payments", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<WebPaymentDto>(cancellationToken);
    }

    public async Task<WebPaymentDto?> GetPaymentStatusAsync(string? token, int bookingId, CancellationToken cancellationToken = default)
    {
        using var request = WebApiRequest.Create(HttpMethod.Get, $"api/payments/booking/{bookingId}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        var payments = await response.Content.ReadFromJsonAsync<List<WebPaymentDto>>(cancellationToken);
        return payments?.OrderByDescending(p => p.Id).FirstOrDefault();
    }

    public async Task<bool> CreateReviewAsync(string? token, WebCreateReviewRequest request, CancellationToken cancellationToken = default)
    {
        using var message = WebApiRequest.CreateJson(HttpMethod.Post, "api/reviews", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SimulatePaymentCallbackAsync(string transactionId, string bookingCode, string status, string paymentGateway, CancellationToken cancellationToken = default)
    {
        var body = new
        {
            TransactionId = transactionId,
            BookingCode = bookingCode,
            Status = status,
            PaymentGateway = paymentGateway,
            Token = "BookingHotelPaymentCallbackSecret2026"
        };
        var response = await _httpClient.PostAsJsonAsync("api/payments/callback", body, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ProcessVNPayCallbackAsync(IDictionary<string, string> parameters, CancellationToken cancellationToken = default)
    {
        var query = string.Join("&", parameters.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
        var response = await _httpClient.GetAsync($"api/payments/vnpay-callback?{query}", cancellationToken);
        return response.IsSuccessStatusCode;
    }
}

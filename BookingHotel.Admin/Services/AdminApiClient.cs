using System.Net.Http.Json;
using BookingHotel.Admin.Models;

namespace BookingHotel.Admin.Services;

public interface IAdminApiClient
{
    Task<AdminLoginResponse?> LoginAsync(AdminLoginRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminBookingListItem>> GetBookingsAsync(string? token, string? status = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminHotelListItem>> SearchHotelsAsync(string? token, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminHotelListItem>> GetPendingHotelsAsync(string? token, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminReviewListItem>> GetPendingReviewsAsync(string? token, CancellationToken cancellationToken = default);
    Task<bool> ApproveHotelAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> RejectHotelAsync(string? token, int id, string reason, CancellationToken cancellationToken = default);
    Task<AdminHotelDetailDto?> GetHotelAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> UploadHotelImageAsync(string? token, int id, byte[] fileBytes, string fileName, string contentType, bool isThumbnail = false, string? altText = null, CancellationToken cancellationToken = default);
    Task<bool> CreateHotelAsync(string? token, AdminCreateHotelRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateHotelAsync(string? token, int id, AdminUpdateHotelRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteHotelAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> ApproveReviewAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> RejectReviewAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminUserListItem>> GetUsersAsync(string? token, string? keyword = null, string? role = null, bool? isActive = null, CancellationToken cancellationToken = default);
    Task<bool> UpdateUserStatusAsync(string? token, int id, bool isActive, CancellationToken cancellationToken = default);
    Task<bool> ConfirmBookingAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> CheckInBookingAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> CheckOutBookingAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> CancelBookingAsync(string? token, int id, string? reason, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminPaymentListItem>> GetPaymentsAsync(string? token, string? status = null, string? method = null, CancellationToken cancellationToken = default);
    Task<bool> UpdatePaymentStatusAsync(string? token, int id, string status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminRoomTypeListItem>> GetRoomTypesAsync(string? token, CancellationToken cancellationToken = default);
    Task<AdminRoomTypeDetailDto?> GetRoomTypeAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> CreateRoomTypeAsync(string? token, int hotelId, AdminRoomTypeDetailDto request, CancellationToken cancellationToken = default);
    Task<bool> UpdateRoomTypeAsync(string? token, int id, AdminRoomTypeDetailDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteRoomTypeAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminRoomListItem>> GetRoomsAsync(string? token, string? status = null, CancellationToken cancellationToken = default);
    Task<AdminRoomDetailDto?> GetRoomAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> CreateRoomAsync(string? token, int hotelId, AdminRoomDetailDto request, CancellationToken cancellationToken = default);
    Task<bool> UpdateRoomAsync(string? token, int id, AdminRoomDetailDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteRoomAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<bool> UpdateRoomStatusAsync(string? token, int id, string status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAmenityListItem>> GetAmenitiesAsync(string? token, bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<bool> CreateAmenityAsync(string? token, AdminAmenityListItem amenity, CancellationToken cancellationToken = default);
    Task<bool> UpdateAmenityAsync(string? token, int id, AdminAmenityListItem request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAmenityAsync(string? token, int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminVoucherListItem>> GetVouchersAsync(string? token, CancellationToken cancellationToken = default);
    Task<bool> CreateVoucherAsync(string? token, AdminVoucherListItem voucher, CancellationToken cancellationToken = default);
    Task<bool> UpdateVoucherAsync(string? token, int id, AdminVoucherListItem request, CancellationToken cancellationToken = default);
    Task<bool> UpdateVoucherStatusAsync(string? token, int id, bool isActive, CancellationToken cancellationToken = default);
    Task<bool> SendTestEmailAsync(string? token, SendNotificationRequest notification, CancellationToken cancellationToken = default);
}

public class AdminApiClient : IAdminApiClient
{
    private readonly HttpClient _httpClient;

    public AdminApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AdminLoginResponse?> LoginAsync(AdminLoginRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<AdminLoginResponse>(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminBookingListItem>> GetBookingsAsync(string? token, string? status = null, CancellationToken cancellationToken = default)
    {
        var path = "api/bookings/admin";
        if (!string.IsNullOrWhiteSpace(status))
            path += $"?status={Uri.EscapeDataString(status)}";

        return await GetListAsync<AdminBookingListItem>(token, path, cancellationToken);
    }

    public Task<IReadOnlyList<AdminHotelListItem>> SearchHotelsAsync(string? token, CancellationToken cancellationToken = default) =>
        GetListAsync<AdminHotelListItem>(token, "api/hotels/search?pageSize=100", cancellationToken);

    public Task<IReadOnlyList<AdminHotelListItem>> GetPendingHotelsAsync(string? token, CancellationToken cancellationToken = default) =>
        GetListAsync<AdminHotelListItem>(token, "api/hotels/pending", cancellationToken);

    public Task<IReadOnlyList<AdminReviewListItem>> GetPendingReviewsAsync(string? token, CancellationToken cancellationToken = default) =>
        GetListAsync<AdminReviewListItem>(token, "api/reviews/pending", cancellationToken);

    public async Task<bool> ApproveHotelAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Post, $"api/hotels/{id}/approve", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RejectHotelAsync(string? token, int id, string reason, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Post, $"api/hotels/{id}/reject", new { Reason = reason }, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<AdminHotelDetailDto?> GetHotelAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Get, $"api/hotels/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<AdminHotelDetailDto>(cancellationToken);
    }

    public async Task<bool> UploadHotelImageAsync(string? token, int id, byte[] fileBytes, string fileName, string contentType, bool isThumbnail = false, string? altText = null, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"api/hotels/{id}/images");
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        content.Add(fileContent, "file", fileName);
        content.Add(new StringContent(isThumbnail.ToString().ToLowerInvariant()), "isThumbnail");
        if (altText != null)
            content.Add(new StringContent(altText), "altText");

        request.Content = content;
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CreateHotelAsync(string? token, AdminCreateHotelRequest request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Post, "api/hotels", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateHotelAsync(string? token, int id, AdminUpdateHotelRequest request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Put, $"api/hotels/{id}", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteHotelAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Delete, $"api/hotels/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public Task<bool> ApproveReviewAsync(string? token, int id, CancellationToken cancellationToken = default) =>
        PostAsync(token, $"api/reviews/{id}/approve", cancellationToken);

    public Task<bool> RejectReviewAsync(string? token, int id, CancellationToken cancellationToken = default) =>
        PostAsync(token, $"api/reviews/{id}/reject", cancellationToken);

    public async Task<IReadOnlyList<AdminUserListItem>> GetUsersAsync(string? token, string? keyword = null, string? role = null, bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(keyword))
            query.Add($"keyword={Uri.EscapeDataString(keyword)}");
        if (!string.IsNullOrWhiteSpace(role))
            query.Add($"role={Uri.EscapeDataString(role)}");
        if (isActive.HasValue)
            query.Add($"isActive={isActive.Value.ToString().ToLowerInvariant()}");

        var path = "api/users" + (query.Count == 0 ? string.Empty : "?" + string.Join("&", query));
        return await GetListAsync<AdminUserListItem>(token, path, cancellationToken);
    }

    public async Task<bool> UpdateUserStatusAsync(string? token, int id, bool isActive, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Patch, $"api/users/{id}/status", new { IsActive = isActive }, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public Task<bool> ConfirmBookingAsync(string? token, int id, CancellationToken cancellationToken = default) =>
        PostAsync(token, $"api/bookings/{id}/confirm", cancellationToken);

    public Task<bool> CheckInBookingAsync(string? token, int id, CancellationToken cancellationToken = default) =>
        PostAsync(token, $"api/bookings/{id}/checkin", cancellationToken);

    public async Task<bool> CheckOutBookingAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Post, $"api/bookings/{id}/checkout", (decimal?)null, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CancelBookingAsync(string? token, int id, string? reason, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Post, $"api/bookings/{id}/cancel", reason, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<IReadOnlyList<AdminPaymentListItem>> GetPaymentsAsync(string? token, string? status = null, string? method = null, CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(status)) query.Add($"status={Uri.EscapeDataString(status)}");
        if (!string.IsNullOrWhiteSpace(method)) query.Add($"method={Uri.EscapeDataString(method)}");
        var path = "api/payments/admin" + (query.Count == 0 ? string.Empty : "?" + string.Join("&", query));
        return await GetListAsync<AdminPaymentListItem>(token, path, cancellationToken);
    }

    public async Task<bool> UpdatePaymentStatusAsync(string? token, int id, string status, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Patch, $"api/payments/{id}/status", new { Status = status }, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public Task<IReadOnlyList<AdminRoomTypeListItem>> GetRoomTypesAsync(string? token, CancellationToken cancellationToken = default) =>
        GetListAsync<AdminRoomTypeListItem>(token, "api/roomtypes/admin", cancellationToken);

    public async Task<AdminRoomTypeDetailDto?> GetRoomTypeAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Get, $"api/roomtypes/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<AdminRoomTypeDetailDto>(cancellationToken);
    }

    public async Task<bool> CreateRoomTypeAsync(string? token, int hotelId, AdminRoomTypeDetailDto request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Post, $"api/roomtypes/hotel/{hotelId}", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateRoomTypeAsync(string? token, int id, AdminRoomTypeDetailDto request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Put, $"api/roomtypes/{id}", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteRoomTypeAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Delete, $"api/roomtypes/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<IReadOnlyList<AdminRoomListItem>> GetRoomsAsync(string? token, string? status = null, CancellationToken cancellationToken = default)
    {
        var path = "api/rooms/admin";
        if (!string.IsNullOrWhiteSpace(status)) path += $"?status={Uri.EscapeDataString(status)}";
        return await GetListAsync<AdminRoomListItem>(token, path, cancellationToken);
    }

    public async Task<AdminRoomDetailDto?> GetRoomAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Get, $"api/rooms/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<AdminRoomDetailDto>(cancellationToken);
    }

    public async Task<bool> CreateRoomAsync(string? token, int hotelId, AdminRoomDetailDto request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Post, $"api/rooms/hotel/{hotelId}", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateRoomAsync(string? token, int id, AdminRoomDetailDto request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Put, $"api/rooms/{id}", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteRoomAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Delete, $"api/rooms/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateRoomStatusAsync(string? token, int id, string status, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Put, $"api/rooms/{id}", new { Status = status }, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public Task<IReadOnlyList<AdminAmenityListItem>> GetAmenitiesAsync(string? token, bool includeInactive = false, CancellationToken cancellationToken = default) =>
        GetListAsync<AdminAmenityListItem>(token, $"api/amenities?includeInactive={includeInactive}", cancellationToken);

    public async Task<bool> CreateAmenityAsync(string? token, AdminAmenityListItem amenity, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Post, "api/amenities", amenity, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAmenityAsync(string? token, int id, AdminAmenityListItem request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Put, $"api/amenities/{id}", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAmenityAsync(string? token, int id, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Delete, $"api/amenities/{id}", token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public Task<IReadOnlyList<AdminVoucherListItem>> GetVouchersAsync(string? token, CancellationToken cancellationToken = default) =>
        GetListAsync<AdminVoucherListItem>(token, "api/vouchers", cancellationToken);

    public async Task<bool> CreateVoucherAsync(string? token, AdminVoucherListItem voucher, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Post, "api/vouchers", voucher, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateVoucherAsync(string? token, int id, AdminVoucherListItem request, CancellationToken cancellationToken = default)
    {
        using var message = AdminApiRequest.CreateJson(HttpMethod.Put, $"api/vouchers/{id}", request, token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateVoucherStatusAsync(string? token, int id, bool isActive, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Patch, $"api/vouchers/{id}/status", new { IsActive = isActive }, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SendTestEmailAsync(string? token, SendNotificationRequest notification, CancellationToken cancellationToken = default)
    {
        using var request = AdminApiRequest.CreateJson(HttpMethod.Post, "api/notifications/test-email", notification, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    private async Task<bool> PostAsync(string? token, string path, CancellationToken cancellationToken)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Post, path, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    private async Task<IReadOnlyList<T>> GetListAsync<T>(string? token, string path, CancellationToken cancellationToken)
    {
        using var request = AdminApiRequest.Create(HttpMethod.Get, path, token);
        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return [];

        return await response.Content.ReadFromJsonAsync<List<T>>(cancellationToken) ?? [];
    }
}

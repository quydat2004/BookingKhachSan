using BookingHotel.Admin.Services;

namespace BookingHotel.API.Tests.Admin;

public class AdminApiRequestTests
{
    [Fact]
    public void CreateRequest_AddsBearerToken_WhenTokenProvided()
    {
        var request = AdminApiRequest.Create(HttpMethod.Get, "api/bookings/admin", "token-123");

        Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
        Assert.Equal("token-123", request.Headers.Authorization?.Parameter);
    }

    [Fact]
    public void CreateRequest_DoesNotAddAuthorization_WhenTokenMissing()
    {
        var request = AdminApiRequest.Create(HttpMethod.Get, "api/bookings/admin", null);

        Assert.Null(request.Headers.Authorization);
    }

    [Fact]
    public void CreateJsonRequest_SerializesBodyAndAddsBearerToken()
    {
        var request = AdminApiRequest.CreateJson(HttpMethod.Post, "api/hotels/1/reject", new { Reason = "Thiếu giấy tờ" }, "token-123");

        Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
        Assert.Equal("application/json", request.Content?.Headers.ContentType?.MediaType);
    }
}

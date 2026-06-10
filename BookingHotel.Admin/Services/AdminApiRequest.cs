using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BookingHotel.Admin.Services;

public static class AdminApiRequest
{
    public static HttpRequestMessage Create(HttpMethod method, string requestUri, string? accessToken = null)
    {
        var request = new HttpRequestMessage(method, requestUri);
        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        return request;
    }

    public static HttpRequestMessage CreateJson<T>(HttpMethod method, string requestUri, T body, string? accessToken = null)
    {
        var request = Create(method, requestUri, accessToken);
        request.Content = JsonContent.Create(body);
        return request;
    }
}

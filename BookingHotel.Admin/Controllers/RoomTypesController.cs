using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class RoomTypesController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public RoomTypesController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var roomTypes = await _apiClient.GetRoomTypesAsync(AdminToken, cancellationToken);
        return View(roomTypes);
    }
}

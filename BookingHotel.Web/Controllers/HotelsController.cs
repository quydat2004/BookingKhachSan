using BookingHotel.Web.Models;
using BookingHotel.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Web.Controllers;

public class HotelsController : Controller
{
    private readonly IWebApiClient _apiClient;

    public HotelsController(IWebApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index([FromQuery] WebHotelSearchRequest search, CancellationToken cancellationToken)
    {
        var model = new WebHotelsIndexViewModel
        {
            Search = search,
            Hotels = await _apiClient.SearchHotelsAsync(search, cancellationToken)
        };
        return View(model);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var hotel = await _apiClient.GetHotelAsync(id, cancellationToken);
        if (hotel is null)
            return NotFound();

        var model = new WebHotelDetailsViewModel
        {
            Hotel = hotel,
            Reviews = await _apiClient.GetHotelReviewsAsync(id, cancellationToken)
        };
        return View(model);
    }
}

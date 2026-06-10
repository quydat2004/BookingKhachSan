using BookingHotel.Web.Models;
using BookingHotel.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BookingHotel.Web.Controllers;

public class HomeController : Controller
{
    private readonly IWebApiClient _apiClient;

    public HomeController(IWebApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var hotels = await _apiClient.SearchHotelsAsync(new WebHotelSearchRequest { PageSize = 3 }, cancellationToken);
        return View(hotels);
    }

    public IActionResult About() => View();

    public IActionResult Contact() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

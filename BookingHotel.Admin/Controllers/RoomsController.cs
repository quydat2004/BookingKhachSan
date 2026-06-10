using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class RoomsController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public RoomsController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public IActionResult Index(string? status)
    {
        ViewData["Status"] = status;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? status, string? searchValue, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var rooms = await _apiClient.GetRoomsAsync(AdminToken, status, cancellationToken);
        
        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            rooms = rooms.Where(r => 
                r.RoomNumber.ToLowerInvariant().Contains(searchValue) || 
                r.HotelName.ToLowerInvariant().Contains(searchValue) ||
                r.TypeName.ToLowerInvariant().Contains(searchValue)
            ).ToList();
        }

        var rowCount = rooms.Count;
        var pagedRooms = rooms
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminRoomListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedRooms
        };

        ViewData["Status"] = status;
        return PartialView("_Search", model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewBag.Title = "Bổ sung phòng";
        ViewBag.Hotels = await _apiClient.SearchHotelsAsync(AdminToken, cancellationToken);
        var model = new AdminRoomDetailDto { Id = 0, Status = "Available" };
        return View("Edit", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var room = await _apiClient.GetRoomAsync(AdminToken, id, cancellationToken);
        if (room == null)
        {
            TempData["AdminMessage"] = "Không tìm thấy phòng.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Title = "Cập nhật thông tin phòng";
        ViewBag.Hotels = await _apiClient.SearchHotelsAsync(AdminToken, cancellationToken);
        
        // Load RoomTypes of this hotel
        var allRoomTypes = await _apiClient.GetRoomTypesAsync(AdminToken, cancellationToken);
        ViewBag.RoomTypes = allRoomTypes.Where(rt => rt.HotelId == room.HotelId).ToList();

        return View(room);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AdminRoomDetailDto model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.RoomNumber))
            ModelState.AddModelError(nameof(model.RoomNumber), "Số phòng không được để trống.");
        if (model.RoomTypeId <= 0)
            ModelState.AddModelError(nameof(model.RoomTypeId), "Vui lòng chọn loại phòng.");

        if (!ModelState.IsValid)
        {
            ViewBag.Title = model.Id == 0 ? "Bổ sung phòng" : "Cập nhật thông tin phòng";
            ViewBag.Hotels = await _apiClient.SearchHotelsAsync(AdminToken, cancellationToken);
            var allRoomTypes = await _apiClient.GetRoomTypesAsync(AdminToken, cancellationToken);
            ViewBag.RoomTypes = allRoomTypes.Where(rt => rt.HotelId == model.HotelId).ToList();
            return View("Edit", model);
        }

        bool success;
        if (model.Id == 0)
        {
            success = await _apiClient.CreateRoomAsync(AdminToken, model.HotelId, model, cancellationToken);
            TempData["AdminMessage"] = success ? "Bổ sung phòng thành công." : "Bổ sung phòng thất bại.";
        }
        else
        {
            success = await _apiClient.UpdateRoomAsync(AdminToken, model.Id, model, cancellationToken);
            TempData["AdminMessage"] = success ? "Cập nhật phòng thành công." : "Cập nhật phòng thất bại.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var success = await _apiClient.DeleteRoomAsync(AdminToken, id, cancellationToken);
        TempData["AdminMessage"] = success ? "Đã xóa phòng thành công." : "Xóa phòng thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, string status, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.UpdateRoomStatusAsync(AdminToken, id, status, cancellationToken)
            ? "Đã cập nhật trạng thái phòng."
            : "Cập nhật trạng thái phòng thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetRoomTypesByHotel(int hotelId, CancellationToken cancellationToken)
    {
        var allRoomTypes = await _apiClient.GetRoomTypesAsync(AdminToken, cancellationToken);
        var filtered = allRoomTypes.Where(rt => rt.HotelId == hotelId).Select(rt => new { rt.Id, rt.TypeName }).ToList();
        return Json(filtered);
    }
}

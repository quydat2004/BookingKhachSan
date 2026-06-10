using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class RoomTypesController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public RoomTypesController(IAdminApiClient apiClient) => _apiClient = apiClient;

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? searchValue, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var roomTypes = await _apiClient.GetRoomTypesAsync(AdminToken, cancellationToken);
        
        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            roomTypes = roomTypes.Where(rt => 
                rt.TypeName.ToLowerInvariant().Contains(searchValue) || 
                rt.HotelName.ToLowerInvariant().Contains(searchValue) ||
                (rt.Description != null && rt.Description.ToLowerInvariant().Contains(searchValue))
            ).ToList();
        }

        var rowCount = roomTypes.Count;
        var pagedRoomTypes = roomTypes
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminRoomTypeListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedRoomTypes
        };

        return PartialView("_Search", model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewBag.Title = "Bổ sung loại phòng";
        ViewBag.Hotels = await _apiClient.SearchHotelsAsync(AdminToken, cancellationToken);
        var model = new AdminRoomTypeDetailDto { Id = 0, Capacity = 2, BedCount = 1, BedType = "Double", MaxAdults = 2, MaxChildren = 1, Price = 500000 };
        return View("Edit", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var roomType = await _apiClient.GetRoomTypeAsync(AdminToken, id, cancellationToken);
        if (roomType == null)
        {
            TempData["AdminMessage"] = "Không tìm thấy loại phòng.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Title = "Cập nhật loại phòng";
        ViewBag.Hotels = await _apiClient.SearchHotelsAsync(AdminToken, cancellationToken);
        return View(roomType);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AdminRoomTypeDetailDto model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.TypeName))
            ModelState.AddModelError(nameof(model.TypeName), "Tên loại phòng không được để trống.");
        if (model.Capacity <= 0)
            ModelState.AddModelError(nameof(model.Capacity), "Sức chứa phải lớn hơn 0.");
        if (model.Price <= 0)
            ModelState.AddModelError(nameof(model.Price), "Giá phòng phải lớn hơn 0.");

        if (!ModelState.IsValid)
        {
            ViewBag.Title = model.Id == 0 ? "Bổ sung loại phòng" : "Cập nhật loại phòng";
            ViewBag.Hotels = await _apiClient.SearchHotelsAsync(AdminToken, cancellationToken);
            return View("Edit", model);
        }

        bool success;
        if (model.Id == 0)
        {
            success = await _apiClient.CreateRoomTypeAsync(AdminToken, model.HotelId, model, cancellationToken);
            TempData["AdminMessage"] = success ? "Bổ sung loại phòng thành công." : "Bổ sung loại phòng thất bại.";
        }
        else
        {
            success = await _apiClient.UpdateRoomTypeAsync(AdminToken, model.Id, model, cancellationToken);
            TempData["AdminMessage"] = success ? "Cập nhật loại phòng thành công." : "Cập nhật loại phòng thất bại.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var success = await _apiClient.DeleteRoomTypeAsync(AdminToken, id, cancellationToken);
        TempData["AdminMessage"] = success ? "Đã xóa loại phòng thành công." : "Xóa loại phòng thất bại.";
        return RedirectToAction(nameof(Index));
    }
}

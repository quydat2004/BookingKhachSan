using BookingHotel.Admin.Models;
using BookingHotel.Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingHotel.Admin.Controllers;

public class HotelsController : AdminControllerBase
{
    private readonly IAdminApiClient _apiClient;

    public HotelsController(IAdminApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var pendingHotels = await _apiClient.GetPendingHotelsAsync(AdminToken, cancellationToken);
        return View(pendingHotels);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? searchValue, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var hotels = await _apiClient.SearchHotelsAsync(AdminToken, cancellationToken);
        
        if (!string.IsNullOrWhiteSpace(searchValue))
        {
            searchValue = searchValue.Trim().ToLowerInvariant();
            hotels = hotels.Where(h => 
                h.HotelName.ToLowerInvariant().Contains(searchValue) || 
                h.Address.ToLowerInvariant().Contains(searchValue) ||
                h.City.ToLowerInvariant().Contains(searchValue)
            ).ToList();
        }

        var rowCount = hotels.Count;
        var pagedHotels = hotels
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new PagedResult<AdminHotelListItem>
        {
            Page = page,
            PageSize = pageSize,
            RowCount = rowCount,
            DataItems = pagedHotels
        };

        return PartialView("_Search", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.ApproveHotelAsync(AdminToken, id, cancellationToken)
            ? "Đã duyệt khách sạn."
            : "Duyệt khách sạn thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? reason, CancellationToken cancellationToken)
    {
        TempData["AdminMessage"] = await _apiClient.RejectHotelAsync(AdminToken, id, reason ?? "Rejected by admin", cancellationToken)
            ? "Đã từ chối khách sạn."
            : "Từ chối khách sạn thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Title = "Bổ sung khách sạn";
        var model = new AdminHotelDetailDto { Id = 0 };
        return View("Edit", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var hotel = await _apiClient.GetHotelAsync(AdminToken, id, cancellationToken);
        if (hotel == null)
        {
            TempData["AdminMessage"] = "Không tìm thấy khách sạn.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Title = "Cập nhật thông tin khách sạn";
        return View(hotel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AdminHotelDetailDto model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.HotelName))
            ModelState.AddModelError(nameof(model.HotelName), "Tên khách sạn không được để trống.");
        if (string.IsNullOrWhiteSpace(model.Address))
            ModelState.AddModelError(nameof(model.Address), "Địa chỉ không được để trống.");
        if (string.IsNullOrWhiteSpace(model.City))
            ModelState.AddModelError(nameof(model.City), "Thành phố không được để trống.");

        if (!ModelState.IsValid)
        {
            ViewBag.Title = model.Id == 0 ? "Bổ sung khách sạn" : "Cập nhật thông tin khách sạn";
            return View("Edit", model);
        }

        bool success;
        if (model.Id == 0)
        {
            var request = new AdminCreateHotelRequest
            {
                HotelName = model.HotelName,
                Address = model.Address,
                City = model.City,
                District = model.District,
                Description = model.Description,
                StarRating = model.StarRating,
                Phone = model.Phone,
                Email = model.Email,
                Website = model.Website,
                BasePrice = model.BasePrice
            };
            success = await _apiClient.CreateHotelAsync(AdminToken, request, cancellationToken);
            TempData["AdminMessage"] = success ? "Bổ sung khách sạn thành công." : "Bổ sung khách sạn thất bại.";
        }
        else
        {
            var request = new AdminUpdateHotelRequest
            {
                HotelName = model.HotelName,
                Address = model.Address,
                City = model.City,
                District = model.District,
                Description = model.Description,
                StarRating = model.StarRating,
                Phone = model.Phone,
                Email = model.Email,
                Website = model.Website
            };
            success = await _apiClient.UpdateHotelAsync(AdminToken, model.Id, request, cancellationToken);
            TempData["AdminMessage"] = success ? "Cập nhật khách sạn thành công." : "Cập nhật khách sạn thất bại.";
        }

        if (success && model.Id > 0)
            return RedirectToAction(nameof(Edit), new { id = model.Id });

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var success = await _apiClient.DeleteHotelAsync(AdminToken, id, cancellationToken);
        TempData["AdminMessage"] = success ? "Đã xóa khách sạn thành công." : "Xóa khách sạn thất bại.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var hotel = await _apiClient.GetHotelAsync(AdminToken, id, cancellationToken);
        if (hotel == null)
        {
            TempData["AdminMessage"] = "Không tìm thấy khách sạn.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Title = "Chi tiết khách sạn";
        return View(hotel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadImage(int id, IFormFile file, bool isThumbnail, string? altText, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            TempData["AdminMessage"] = "Vui lòng chọn một file ảnh.";
            return RedirectToAction(nameof(Edit), new { id });
        }

        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream, cancellationToken);
        var fileBytes = memoryStream.ToArray();

        var success = await _apiClient.UploadHotelImageAsync(
            AdminToken, 
            id, 
            fileBytes, 
            file.FileName, 
            file.ContentType, 
            isThumbnail, 
            altText, 
            cancellationToken
        );

        TempData["AdminMessage"] = success ? "Tải ảnh lên thành công!" : "Tải ảnh lên thất bại.";
        return RedirectToAction(nameof(Edit), new { id });
    }
}

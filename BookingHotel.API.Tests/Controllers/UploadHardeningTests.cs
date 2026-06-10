using BookingHotel.API.Controllers;

namespace BookingHotel.API.Tests.Controllers;

public class UploadHardeningTests
{
    [Theory]
    [InlineData("image/jpeg", ".jpg")]
    [InlineData("image/png", ".png")]
    [InlineData("image/webp", ".webp")]
    public void IsAllowedImage_accepts_supported_type_and_extension(string contentType, string extension)
    {
        Assert.True(HotelsController.IsAllowedImage(contentType, extension));
    }

    [Theory]
    [InlineData("text/plain", ".jpg")]
    [InlineData("image/jpeg", ".exe")]
    [InlineData("application/octet-stream", ".png")]
    public void IsAllowedImage_rejects_mismatched_or_unsupported_file(string contentType, string extension)
    {
        Assert.False(HotelsController.IsAllowedImage(contentType, extension));
    }
}

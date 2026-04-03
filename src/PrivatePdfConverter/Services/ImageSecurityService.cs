using ImageMagick;

namespace PrivatePdfConverter.Services;

public static class ImageSecurityService
{
    private const ulong OneMiB = 1024UL * 1024UL;

    public const ulong MaxInputFileBytes = 50UL * OneMiB;
    public const uint MaxImageWidth = 10_000;
    public const uint MaxImageHeight = 10_000;
    public const ulong MaxImagePixels = 100_000_000UL;
    public const ulong MaxMemoryBytes = 256UL * OneMiB;
    public const ulong MaxDiskBytes = 512UL * OneMiB;

    public static void ConfigureResourceLimits()
    {
        ResourceLimits.Width = MaxImageWidth;
        ResourceLimits.Height = MaxImageHeight;
        ResourceLimits.Area = MaxImagePixels;
        ResourceLimits.Memory = MaxMemoryBytes;
        ResourceLimits.Disk = MaxDiskBytes;
    }

    public static bool TryValidateImage(string path, out string reason)
    {
        reason = string.Empty;

        var fileInfo = new FileInfo(path);
        if (!fileInfo.Exists)
        {
            reason = "File does not exist.";
            return false;
        }

        if ((ulong)fileInfo.Length > MaxInputFileBytes)
        {
            reason = $"Input file exceeds the {MaxInputFileBytes / OneMiB} MiB limit.";
            return false;
        }

        try
        {
            var imageInfo = new MagickImageInfo(path);
            var totalPixels = (ulong)imageInfo.Width * imageInfo.Height;

            if (imageInfo.Width > MaxImageWidth || imageInfo.Height > MaxImageHeight)
            {
                reason = $"Image dimensions {imageInfo.Width}x{imageInfo.Height} exceed the allowed limit of {MaxImageWidth}x{MaxImageHeight}.";
                return false;
            }

            if (totalPixels > MaxImagePixels)
            {
                reason = $"Image pixel count {totalPixels} exceeds the allowed limit of {MaxImagePixels}.";
                return false;
            }
        }
        catch (MagickException ex)
        {
            reason = $"Image metadata could not be read safely: {ex.Message}";
            return false;
        }

        return true;
    }
}

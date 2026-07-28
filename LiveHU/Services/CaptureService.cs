using LiveHU.Models;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;

namespace LiveHU.Services;

/// <summary>
/// Captures a rectangular desktop area to a PNG file.
/// The service is independent from the UI so OCR can reuse it later.
/// </summary>
public sealed class CaptureService
{
    public async Task<string> CaptureAsync(SelectionRegion region, string outputPath)
    {
        Validate(region);

        string fullOutputPath = Path.GetFullPath(outputPath);
        string? directory = Path.GetDirectoryName(fullOutputPath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await Task.Run(() =>
        {
            using var bitmap = new Bitmap(region.Width, region.Height, PixelFormat.Format32bppArgb);
            using Graphics graphics = Graphics.FromImage(bitmap);

            graphics.CopyFromScreen(region.X, region.Y, 0, 0, new Size(region.Width, region.Height), CopyPixelOperation.SourceCopy);
            bitmap.Save(fullOutputPath, ImageFormat.Png);
        });

        return fullOutputPath;
    }

    private static void Validate(SelectionRegion region)
    {
        ArgumentNullException.ThrowIfNull(region);

        if (region.Width <= 0 || region.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(region), "A kijelölt terület méretének pozitívnak kell lennie.");
        }
    }
}

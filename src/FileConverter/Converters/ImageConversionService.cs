using ImageMagick;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Tiff;
using SixLabors.ImageSharp.Formats.Webp;

namespace FileConverter.Converters;

public sealed class ImageConversionService
{
    public async Task<string> ConvertAsync(string inputPath, string outputDirectory, string targetFormat, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            throw new ArgumentException("Input path is required", nameof(inputPath));
        }

        if (!File.Exists(inputPath))
        {
            throw new FileNotFoundException("The input image could not be found", inputPath);
        }

        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            throw new ArgumentException("Output directory is required", nameof(outputDirectory));
        }

        targetFormat = NormalizeFormat(targetFormat);

        Directory.CreateDirectory(outputDirectory);

        var outputFilePath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + "." + targetFormat);

        if (RequiresMagick(targetFormat))
        {
            await ConvertWithMagickAsync(inputPath, outputFilePath, cancellationToken);
        }
        else
        {
            await ConvertWithImageSharpAsync(inputPath, outputFilePath, targetFormat, cancellationToken);
        }

        return outputFilePath;
    }

    private static string NormalizeFormat(string format)
    {
        if (string.IsNullOrWhiteSpace(format))
        {
            return "png";
        }

        return format.Trim().ToLowerInvariant();
    }

    private static bool RequiresMagick(string format) => format is "gif" or "tiff" or "tif" or "svg" or "ico";

    private static async Task ConvertWithImageSharpAsync(string inputPath, string outputFilePath, string format, CancellationToken cancellationToken)
    {
        await using var inputStream = File.OpenRead(inputPath);
        using var image = await Image.LoadAsync(inputStream, cancellationToken);
        await using var outputStream = File.Create(outputFilePath);
        await image.SaveAsync(outputStream, ResolveEncoder(format), cancellationToken);
    }

    private static IImageEncoder ResolveEncoder(string format) => format switch
    {
        "jpg" or "jpeg" => new JpegEncoder
        {
            Quality = 90
        },
        "bmp" => new BmpEncoder(),
        "png" => new PngEncoder
        {
            CompressionLevel = PngCompressionLevel.BestCompression
        },
        "tiff" or "tif" => new TiffEncoder(),
        "webp" => new WebpEncoder(),
        _ => new PngEncoder()
    };

    private static Task ConvertWithMagickAsync(string inputPath, string outputFilePath, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            using var image = new MagickImage(inputPath);
            image.Write(outputFilePath);
        }, cancellationToken);
    }
}

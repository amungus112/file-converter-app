using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Tiff;
using SixLabors.ImageSharp.Formats.Webp;

namespace ConversionEngines;

public sealed class ImageConversionEngine : IConversionEngine
{
    private static readonly IReadOnlyCollection<string> SupportedFormats = new[]
    {
        "png",
        "jpg",
        "jpeg",
        "gif",
        "bmp",
        "tif",
        "tiff",
        "webp"
    };

    private readonly IReadOnlyDictionary<string, IImageEncoder> _encoders;

    public ImageConversionEngine()
    {
        _encoders = new Dictionary<string, IImageEncoder>(StringComparer.OrdinalIgnoreCase)
        {
            ["png"] = new PngEncoder(),
            ["jpg"] = new JpegEncoder(),
            ["jpeg"] = new JpegEncoder(),
            ["gif"] = new GifEncoder(),
            ["bmp"] = new BmpEncoder(),
            ["tif"] = new TiffEncoder(),
            ["tiff"] = new TiffEncoder(),
            ["webp"] = new WebpEncoder()
        };
    }

    public string Name => "Image Conversion";

    public IReadOnlyCollection<string> SupportedInputFormats => SupportedFormats;

    public IReadOnlyCollection<string> SupportedOutputFormats => SupportedFormats;

    public bool CanConvert(string inputExtension, string outputExtension)
    {
        return SupportedFormats.Contains(inputExtension.ToLowerInvariant()) && _encoders.ContainsKey(outputExtension);
    }

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(request.InputPath))
        {
            throw new FileNotFoundException($"Image input file '{request.InputPath}' was not found.", request.InputPath);
        }

        if (!_encoders.ContainsKey(request.OutputExtension))
        {
            throw new ConversionException($"Image output format '{request.OutputExtension}' is not supported.");
        }

        var directory = Path.GetDirectoryName(request.OutputPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var inputFormat = await Image.DetectFormatAsync(request.InputPath, cancellationToken);
            var inputInfo = await Image.IdentifyAsync(request.InputPath, cancellationToken);

            await using var inputStream = File.OpenRead(request.InputPath);
            using var image = await Image.LoadAsync(inputStream, cancellationToken);

            await using var outputStream = File.Open(request.OutputPath, FileMode.Create, FileAccess.Write, FileShare.None);
            var encoder = _encoders[request.OutputExtension];
            await image.SaveAsync(outputStream, encoder, cancellationToken);
            await outputStream.FlushAsync(cancellationToken);

            stopwatch.Stop();

            var outputInfo = await Image.IdentifyAsync(request.OutputPath, cancellationToken);
            var outputFormat = await Image.DetectFormatAsync(request.OutputPath, cancellationToken);

            var metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["InputFormat"] = inputFormat?.Name ?? request.InputExtension,
                ["OutputFormat"] = outputFormat?.Name ?? request.OutputExtension,
                ["Width"] = outputInfo?.Width.ToString() ?? string.Empty,
                ["Height"] = outputInfo?.Height.ToString() ?? string.Empty,
                ["SourceWidth"] = inputInfo?.Width.ToString() ?? string.Empty,
                ["SourceHeight"] = inputInfo?.Height.ToString() ?? string.Empty
            };

            return new ConversionResult(Name, true, stopwatch.Elapsed, "Image conversion completed.", null, metadata);
        }
        catch (Exception ex) when (ex is not ConversionException && ex is not OperationCanceledException)
        {
            stopwatch.Stop();
            throw new ConversionException($"Failed to convert image '{Path.GetFileName(request.InputPath)}' to '{request.OutputExtension}'.", ex);
        }
    }
}

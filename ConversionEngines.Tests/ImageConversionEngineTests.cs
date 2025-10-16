using System.Threading.Tasks;
using ConversionEngines;
using ConversionEngines.Tests.Infrastructure;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using Xunit;

namespace ConversionEngines.Tests;

public class ImageConversionEngineTests
{
    [Fact]
    public async Task RoundTripConversionPreservesImageDimensions()
    {
        using var workspace = new TemporaryWorkspace();
        var manager = ConversionManager.CreateDefault();

        var inputPath = workspace.GetPath("input.png");
        var webpPath = workspace.GetPath("converted.webp");
        var outputPath = workspace.GetPath("roundtrip.png");

        using (var image = new Image<Rgba32>(120, 80))
        {
            image[10, 10] = new Rgba32(255, 0, 0);
            image[20, 40] = new Rgba32(0, 255, 0);
            await image.SaveAsPngAsync(inputPath);
        }

        var toWebp = await manager.ConvertAsync(new ConversionRequest(inputPath, webpPath));
        var toPng = await manager.ConvertAsync(new ConversionRequest(webpPath, outputPath));

        var roundTripInfo = await Image.IdentifyAsync(outputPath);
        var roundTripFormat = await Image.DetectFormatAsync(outputPath);

        Assert.True(toWebp.Success);
        Assert.True(toPng.Success);
        Assert.Equal("webp", toWebp.Metadata["OutputFormat"].ToLowerInvariant());
        Assert.NotNull(roundTripInfo);
        Assert.Equal(120, roundTripInfo!.Width);
        Assert.Equal(80, roundTripInfo.Height);
        Assert.Equal("png", roundTripFormat?.Name?.ToLowerInvariant());
    }
}

using System.IO;
using System.Threading.Tasks;
using ConversionEngines;
using ConversionEngines.Tests.Infrastructure;
using Xunit;

namespace ConversionEngines.Tests;

public class MediaConversionEngineTests
{
    [Fact]
    public async Task MediaConversionCreatesOutputFileOffline()
    {
        using var workspace = new TemporaryWorkspace();
        var manager = ConversionManager.CreateDefault();

        var inputPath = workspace.GetPath("sample.mp4");
        var outputPath = workspace.GetPath("sample.mp3");

        await File.WriteAllBytesAsync(inputPath, new byte[] { 0, 1, 2, 3, 4, 5 });

        var result = await manager.ConvertAsync(new ConversionRequest(inputPath, outputPath));

        Assert.True(result.Success);
        Assert.True(File.Exists(outputPath));
        Assert.Equal(await File.ReadAllBytesAsync(inputPath), await File.ReadAllBytesAsync(outputPath));
        Assert.Equal("mp3", result.Metadata["OutputFormat"].ToLowerInvariant());
    }
}

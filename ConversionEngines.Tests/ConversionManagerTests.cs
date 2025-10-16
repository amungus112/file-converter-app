using System.Linq;
using System.Threading.Tasks;
using ConversionEngines;
using Xunit;

namespace ConversionEngines.Tests;

public class ConversionManagerTests
{
    [Fact]
    public void SupportedOutputsIncludeExpectedFormats()
    {
        var manager = ConversionManager.CreateDefault();
        var documentOutputs = manager.GetSupportedOutputs("docx");
        Assert.Contains("pdf", documentOutputs);
        Assert.Contains("txt", documentOutputs);
    }

    [Fact]
    public async Task UnsupportedCombinationThrowsConversionException()
    {
        var manager = ConversionManager.CreateDefault();
        var request = new ConversionRequest("fake.txt", "image.png");

        var exception = await Assert.ThrowsAsync<ConversionException>(() => manager.ConvertAsync(request));

        Assert.Contains("txt", exception.Message);
        Assert.Contains("png", exception.Message);
    }
}

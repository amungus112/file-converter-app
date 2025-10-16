using System.IO;
using System.Threading.Tasks;
using ConversionEngines;
using ConversionEngines.Tests.Infrastructure;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using Spectre.Console;
using Spectre.Console.Testing;
using Xceed.Words.NET;
using Xunit;

namespace ConversionEngines.Tests;

public class SpectreSmokeTests
{
    [Fact]
    public async Task SpectreConsoleSmokeSummaryReportsSuccess()
    {
        using var workspace = new TemporaryWorkspace();
        var manager = ConversionManager.CreateDefault();
        var console = new TestConsole();

        var table = new Table().Centered();
        table.AddColumn("Conversion");
        table.AddColumn("Result");

        // Image conversion
        var imageInput = workspace.GetPath("image.png");
        var imageOutput = workspace.GetPath("image.webp");
        using (var image = new Image<Rgba32>(32, 32))
        {
            await image.SaveAsPngAsync(imageInput);
        }
        var imageResult = await manager.ConvertAsync(new ConversionRequest(imageInput, imageOutput));
        table.AddRow("Image PNG → WEBP", imageResult.Success ? "Success" : "Failure");

        // Document conversion
        var docxInput = workspace.GetPath("doc.docx");
        var pdfOutput = workspace.GetPath("doc.pdf");
        using (var doc = DocX.Create(docxInput))
        {
            doc.InsertParagraph("Spectre smoke test");
            doc.Save();
        }
        var docResult = await manager.ConvertAsync(new ConversionRequest(docxInput, pdfOutput));
        table.AddRow("Document DOCX → PDF", docResult.Success ? "Success" : "Failure");

        // Media conversion
        var mediaInput = workspace.GetPath("media.mp4");
        var mediaOutput = workspace.GetPath("media.mp3");
        await File.WriteAllBytesAsync(mediaInput, new byte[] { 1, 2, 3, 4 });
        var mediaResult = await manager.ConvertAsync(new ConversionRequest(mediaInput, mediaOutput));
        table.AddRow("Media MP4 → MP3", mediaResult.Success ? "Success" : "Failure");

        console.Write(table);

        var output = console.Output;
        Assert.Contains("Image PNG", output);
        Assert.Contains("Document DOCX", output);
        Assert.Contains("Media MP4", output);
        Assert.DoesNotContain("Failure", output);
    }
}

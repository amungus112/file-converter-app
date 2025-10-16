using System.IO;
using System.Threading.Tasks;
using ConversionEngines;
using ConversionEngines.Tests.Infrastructure;
using Xceed.Words.NET;
using Xunit;

namespace ConversionEngines.Tests;

public class DocumentConversionEngineTests
{
    [Fact]
    public async Task DocxTxtPdfRoundTripPreservesContent()
    {
        using var workspace = new TemporaryWorkspace();
        var manager = ConversionManager.CreateDefault();

        var docxPath = workspace.GetPath("source.docx");
        var txtPath = workspace.GetPath("source.txt");
        var pdfPath = workspace.GetPath("source.pdf");
        var roundTripDocxPath = workspace.GetPath("roundtrip.docx");
        var pdfToTxtPath = workspace.GetPath("pdf.txt");

        const string sampleText = "Offline conversion test for documents.";

        using (var doc = DocX.Create(docxPath))
        {
            doc.InsertParagraph(sampleText);
            doc.Save();
        }

        var docxToTxt = await manager.ConvertAsync(new ConversionRequest(docxPath, txtPath));
        var docxToPdf = await manager.ConvertAsync(new ConversionRequest(docxPath, pdfPath));
        var txtToDocx = await manager.ConvertAsync(new ConversionRequest(txtPath, roundTripDocxPath));
        var pdfToTxt = await manager.ConvertAsync(new ConversionRequest(pdfPath, pdfToTxtPath));

        var txtContent = await File.ReadAllTextAsync(txtPath);
        var pdfTextContent = await File.ReadAllTextAsync(pdfToTxtPath);

        using var roundTripDoc = DocX.Load(roundTripDocxPath);

        Assert.True(docxToTxt.Success);
        Assert.True(docxToPdf.Success);
        Assert.True(txtToDocx.Success);
        Assert.True(pdfToTxt.Success);
        Assert.Contains(sampleText, txtContent);
        Assert.Contains(sampleText, roundTripDoc.Text);
        Assert.Contains(sampleText, pdfTextContent);
        Assert.True(File.Exists(pdfPath));
    }
}

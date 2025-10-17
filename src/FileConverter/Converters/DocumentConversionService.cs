using iTextSharp.text;
using iTextSharp.text.pdf;
using Xceed.Words.NET;

namespace FileConverter.Converters;

public sealed class DocumentConversionService
{
    public async Task<string> ConvertDocxToPdfAsync(string inputPath, string outputDirectory, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(inputPath))
        {
            throw new FileNotFoundException("Document input file not found", inputPath);
        }

        Directory.CreateDirectory(outputDirectory);
        var outputFilePath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

        using var document = DocX.Load(inputPath);
        using var pdfStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var pdfDoc = new Document(PageSize.A4, 50, 50, 50, 50);
        PdfWriter.GetInstance(pdfDoc, pdfStream);
        pdfDoc.Open();

        foreach (var paragraph in document.Paragraphs)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var content = paragraph.Text.Trim();
            if (!string.IsNullOrEmpty(content))
            {
                pdfDoc.Add(new Paragraph(content));
            }
        }

        pdfDoc.Close();

        await pdfStream.FlushAsync(cancellationToken);
        return outputFilePath;
    }
}

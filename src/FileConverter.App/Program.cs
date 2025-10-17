using ImageMagick;
using iTextSharp.text;
using iTextSharp.text.pdf;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Xceed.Words.NET;

namespace FileConverter;

internal static class Program
{
    private static int Main(string[] args)
    {
        Console.WriteLine("FileConverter bootstrapper");
        DependencySanityCheck();

        if (args.Length == 0)
        {
            Console.WriteLine("All bundled dependencies are available. Ready to convert files!");
            return 0;
        }

        // Placeholder for real conversion logic
        Console.WriteLine($"Received {args.Length} argument(s). This is where conversion routines would run.");
        return 0;
    }

    private static void DependencySanityCheck()
    {
        using var image = new Image<Rgba32>(1, 1);
        image[0, 0] = new Rgba32(255, 0, 0, 255);

        using var doc = DocX.Create(new MemoryStream());
        doc.InsertParagraph("FileConverter dependency check");
        doc.SaveAs(new MemoryStream());

        using var pdfDocument = new Document();
        using var pdfStream = new MemoryStream();
        PdfWriter.GetInstance(pdfDocument, pdfStream);
        pdfDocument.Open();
        pdfDocument.Add(new Paragraph("FileConverter dependency check"));
        pdfDocument.Close();

        using var magickImage = new MagickImage(MagickColors.Red, 1, 1);
        magickImage.Format = MagickFormat.Png;
    }
}

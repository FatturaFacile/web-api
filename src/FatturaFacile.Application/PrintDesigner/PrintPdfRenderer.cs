// <copyright file="PrintPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Writes a resolved template as a dependency-free PDF 1.4 document: one page per sheet of the template, Helvetica text, rules, frames, barcodes drawn
/// as filled rectangles, the pictures of the letterhead (PNG, JPEG, GIF and SVG) and the embedded files (the FatturaPA XML). The euro sign is written in WinAnsi;
/// the other characters outside Latin-1 become question marks.
/// </summary>
/// <param name="barcodes">The barcode encoder.</param>
public sealed class PrintPdfRenderer(BarcodeService barcodes) : IPrintFormatRenderer
{
    private const double PointsPerMm = 72d / 25.4d;
    private const double AverageGlyphWidth = 0.5d;
    private const double AscentShare = 0.8d;
    private const double DefaultBarcodeHeightMm = 15d;
    private const double DefaultBarcodeWidthMm = 50d;
    private const double DefaultQrSizeMm = 30d;
    private const char LatinLimit = (char)255;
    private const double CircleHandle = 0.5523d;
    private const string EuroEscape = "\\200";

    /// <inheritdoc/>
    public string Format => PrintOutputFormats.Pdf;

    /// <inheritdoc/>
    public PrintRenderedOutput Render(PrintRenderModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var width = Pt(model.Geometry.Width);
        var height = Pt(model.Geometry.Height);
        var pdf = new PrintPdfDocument();
        var catalog = pdf.Reserve();
        var pages = pdf.Reserve();
        var regular = pdf.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
        var bold = pdf.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");
        var pictures = WritePictures(pdf, model.Images);
        var resources = Resources(regular, bold, pictures);
        var kids = new List<string>();
        foreach (var page in model.Pages)
        {
            var content = pdf.AddStream(string.Empty, Encoding.Latin1.GetBytes(DrawPage(page, model.Geometry.Height, pictures)));
            var number = pdf.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent {pages} 0 R /MediaBox [0 0 {width} {height}] /Resources {resources} /Contents {content} 0 R >>"));
            kids.Add(number.ToString(CultureInfo.InvariantCulture) + " 0 R");
        }

        pdf.Set(pages, string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{string.Join(' ', kids)}] /Count {kids.Count} >>"));
        var (entries, hasXml) = WriteAttachments(pdf, model.Attachments);
        pdf.Set(catalog, string.Create(CultureInfo.InvariantCulture, $"<< /Type /Catalog /Pages {pages} 0 R{entries} >>"));
        return new PrintRenderedOutput(pdf.Build(catalog), model.Pages.Count) { XmlEmbedded = hasXml };
    }

    private static string Pt(double millimetres) => (millimetres * PointsPerMm).ToString("0.###", CultureInfo.InvariantCulture);

    private static BarcodeType? TypeOf(string? symbology) => symbology switch
    {
        "qr" => BarcodeType.QrCode,
        "ean13" => BarcodeType.Ean13,
        "code128" => BarcodeType.Code128,
        _ => null,
    };

    private static void DrawText(StringBuilder content, PrintPrimitive primitive, double pageHeight)
    {
        if (primitive.Text.Length == 0)
        {
            return;
        }

        var textWidth = primitive.Text.Length * primitive.FontSizePt * AverageGlyphWidth / PointsPerMm;
        var x = primitive.Align switch
        {
            "right" => primitive.X + Math.Max(0d, primitive.Width - textWidth),
            "center" => primitive.X + (Math.Max(0d, primitive.Width - textWidth) / 2d),
            _ => primitive.X,
        };
        var y = pageHeight - primitive.Y - (primitive.FontSizePt * AscentShare / PointsPerMm);
        _ = content.Append(CultureInfo.InvariantCulture, $"BT /{(primitive.Bold ? "F2" : "F1")} {primitive.FontSizePt.ToString("0.##", CultureInfo.InvariantCulture)} Tf {Pt(x)} {Pt(y)} Td (");
        foreach (var character in primitive.Text)
        {
            _ = character switch
            {
                '\\' or '(' or ')' => content.Append('\\').Append(character),
                '\u20AC' => content.Append(EuroEscape),
                < ' ' or > LatinLimit => content.Append('?'),
                _ => content.Append(character),
            };
        }

        _ = content.Append(") Tj ET\n");
    }

    private static void DrawShape(StringBuilder content, PrintPrimitive primitive, double pageHeight)
    {
        var bottom = pageHeight - primitive.Y - primitive.Height;
        _ = primitive.Kind switch
        {
            PrintPrimitiveKind.Line => content.Append(CultureInfo.InvariantCulture, $"0.5 w {Pt(primitive.X)} {Pt(pageHeight - primitive.Y)} m {Pt(primitive.X + primitive.Width)} {Pt(pageHeight - primitive.Y)} l S\n"),
            PrintPrimitiveKind.FilledBox => content.Append(Rectangle(primitive.X, bottom, primitive.Width, primitive.Height)),
            PrintPrimitiveKind.WhiteBox => content.Append("1 g\n").Append(Rectangle(primitive.X, bottom, primitive.Width, primitive.Height)).Append("0 g\n"),
            PrintPrimitiveKind.Box => content.Append(CultureInfo.InvariantCulture, $"0.5 w {Pt(primitive.X)} {Pt(bottom)} {Pt(primitive.Width)} {Pt(primitive.Height)} re S\n"),
            PrintPrimitiveKind.Scissors => DrawScissors(content, primitive, pageHeight),
            PrintPrimitiveKind.Text or PrintPrimitiveKind.Barcode or PrintPrimitiveKind.Image => content,
            _ => content,
        };
    }

    private static StringBuilder DrawScissors(StringBuilder content, PrintPrimitive primitive, double pageHeight)
    {
        _ = content.Append("q 0.4 w\n");
        foreach (var (x0, y0, x1, y1) in PrintScissorsGlyph.Blades(primitive))
        {
            _ = content.Append(CultureInfo.InvariantCulture, $"{Pt(x0)} {Pt(pageHeight - y0)} m {Pt(x1)} {Pt(pageHeight - y1)} l S\n");
        }

        foreach (var (cx, cy, radius) in PrintScissorsGlyph.Rings(primitive))
        {
            var (x, y, handle) = (cx, pageHeight - cy, radius * CircleHandle);
            _ = content.Append(CultureInfo.InvariantCulture, $"{Pt(x + radius)} {Pt(y)} m ")
                .Append(CultureInfo.InvariantCulture, $"{Pt(x + radius)} {Pt(y + handle)} {Pt(x + handle)} {Pt(y + radius)} {Pt(x)} {Pt(y + radius)} c ")
                .Append(CultureInfo.InvariantCulture, $"{Pt(x - handle)} {Pt(y + radius)} {Pt(x - radius)} {Pt(y + handle)} {Pt(x - radius)} {Pt(y)} c ")
                .Append(CultureInfo.InvariantCulture, $"{Pt(x - radius)} {Pt(y - handle)} {Pt(x - handle)} {Pt(y - radius)} {Pt(x)} {Pt(y - radius)} c ")
                .Append(CultureInfo.InvariantCulture, $"{Pt(x + handle)} {Pt(y - radius)} {Pt(x + radius)} {Pt(y - handle)} {Pt(x + radius)} {Pt(y)} c S\n");
        }

        return content.Append("Q\n");
    }

    private static string Rectangle(double x, double y, double width, double height) =>
        $"{Pt(x)} {Pt(y)} {Pt(width)} {Pt(height)} re f\n";

    private static void Fill(StringBuilder content, double x, double y, double width, double height) => _ = content.Append(Rectangle(x, y, width, height));

    private static void DrawBars(StringBuilder content, PrintPrimitive primitive, IReadOnlyList<bool> modules, double pageHeight)
    {
        var width = primitive.Width > 0d ? primitive.Width : DefaultBarcodeWidthMm;
        var height = primitive.Height > 0d ? primitive.Height : DefaultBarcodeHeightMm;
        var unit = width / modules.Count;
        var index = 0;
        while (index < modules.Count)
        {
            if (!modules[index])
            {
                index++;
                continue;
            }

            var start = index;
            while (index < modules.Count && modules[index])
            {
                index++;
            }

            Fill(content, primitive.X + (start * unit), pageHeight - primitive.Y - height, (index - start) * unit, height);
        }
    }

    private static void DrawPicture(StringBuilder content, PrintPrimitive primitive, double pageHeight, IReadOnlyDictionary<string, PdfPicture> pictures)
    {
        if (!pictures.TryGetValue(primitive.Text, out var picture) || primitive.Width <= 0d || primitive.Height <= 0d)
        {
            return;
        }

        // The picture keeps its proportions inside the box of the element, anchored at the top left corner.
        var scale = Math.Min(primitive.Width / picture.Width, primitive.Height / picture.Height);
        var drawnWidth = picture.Width * scale;
        var drawnHeight = picture.Height * scale;
        _ = content.Append(CultureInfo.InvariantCulture, $"q {Pt(drawnWidth)} 0 0 {Pt(drawnHeight)} {Pt(primitive.X)} {Pt(pageHeight - primitive.Y - drawnHeight)} cm /{picture.Name} Do Q\n");
    }

    private static Dictionary<string, PdfPicture> WritePictures(PrintPdfDocument pdf, IReadOnlyDictionary<string, PrintImage> images)
    {
        var pictures = new Dictionary<string, PdfPicture>(StringComparer.Ordinal);
        foreach (var (key, image) in images.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (PrintImageDecoder.Decode(image.Content.Span) is not { } decoded)
            {
                continue;
            }

            var name = "Im" + (pictures.Count + 1).ToString(CultureInfo.InvariantCulture);
            pictures[key] = new PdfPicture(name, WritePicture(pdf, decoded), decoded.Width, decoded.Height);
        }

        return pictures;
    }

    private static int WritePicture(PrintPdfDocument pdf, PrintDecodedImage image)
    {
        var space = image.Components == 1 ? "/DeviceGray" : "/DeviceRGB";
        var size = string.Create(CultureInfo.InvariantCulture, $"/Type /XObject /Subtype /Image /Width {image.Width} /Height {image.Height}");
        var entries = $"{size} /ColorSpace {space} /BitsPerComponent 8";
        if (image.IsJpeg)
        {
            return pdf.AddStream(entries + " /Filter /DCTDecode", image.Data.Span);
        }

        if (!image.Alpha.IsEmpty)
        {
            var mask = pdf.AddStream($"{size} /ColorSpace /DeviceGray /BitsPerComponent 8 /Filter /FlateDecode", Deflate(image.Alpha.Span));
            entries += string.Create(CultureInfo.InvariantCulture, $" /SMask {mask} 0 R");
        }

        return pdf.AddStream(entries + " /Filter /FlateDecode", Deflate(image.Data.Span));
    }

    private static byte[] Deflate(ReadOnlySpan<byte> data)
    {
        using var output = new MemoryStream();
        using (var zlib = new ZLibStream(output, CompressionLevel.Optimal, leaveOpen: true))
        {
            zlib.Write(data);
        }

        return output.ToArray();
    }

    private static string Resources(int regular, int bold, IReadOnlyDictionary<string, PdfPicture> pictures)
    {
        var xObjects = pictures.Count == 0
            ? string.Empty
            : " /XObject << " + string.Join(' ', pictures.Values.Select(picture => string.Create(CultureInfo.InvariantCulture, $"/{picture.Name} {picture.ObjectId} 0 R"))) + " >>";
        return string.Create(CultureInfo.InvariantCulture, $"<< /Font << /F1 {regular} 0 R /F2 {bold} 0 R >>{xObjects} >>");
    }

    private static (string Entries, bool HasXml) WriteAttachments(PrintPdfDocument pdf, IReadOnlyList<PrintAttachment> attachments)
    {
        if (attachments.Count == 0)
        {
            return (string.Empty, false);
        }

        var names = new List<string>();
        var specs = new List<string>();
        foreach (var attachment in attachments.OrderBy(file => file.FileName, StringComparer.Ordinal))
        {
            var name = SafeName(attachment.FileName);
            var subtype = attachment.MimeType.Replace("/", "#2F", StringComparison.Ordinal);
            var stream = pdf.AddStream(string.Create(CultureInfo.InvariantCulture, $"/Type /EmbeddedFile /Subtype /{subtype} /Params << /Size {attachment.Content.Length} >>"), attachment.Content.Span);
            var spec = pdf.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Filespec /F ({name}) /UF ({name}) /AFRelationship /Alternative /EF << /F {stream} 0 R /UF {stream} 0 R >> >>"));
            names.Add(string.Create(CultureInfo.InvariantCulture, $"({name}) {spec} 0 R"));
            specs.Add(string.Create(CultureInfo.InvariantCulture, $"{spec} 0 R"));
        }

        var entries = $" /Names << /EmbeddedFiles << /Names [{string.Join(' ', names)}] >> >> /AF [{string.Join(' ', specs)}]";
        return (entries, attachments.Any(file => file.MimeType.EndsWith("xml", StringComparison.OrdinalIgnoreCase)));
    }

    private static string SafeName(string fileName)
    {
        var safe = new string([.. fileName.Select(character => char.IsAsciiLetterOrDigit(character) || character is '.' or '_' or '-' ? character : '_')]);
        return safe.Length == 0 ? "attachment" : safe;
    }

    private void DrawBarcode(StringBuilder content, PrintPrimitive primitive, double pageHeight)
    {
        if (TypeOf(primitive.Symbology) is not { } type)
        {
            return;
        }

        BarcodeSymbol symbol;
        try
        {
            symbol = barcodes.Encode(type, primitive.Text);
        }
        catch (BarcodeGenerationException)
        {
            return;
        }

        if (symbol.Matrix is { } matrix)
        {
            var size = primitive.Width > 0d && primitive.Height > 0d ? Math.Min(primitive.Width, primitive.Height) : DefaultQrSizeMm;
            var module = size / matrix.Size;
            for (var row = 0; row < matrix.Size; row++)
            {
                for (var column = 0; column < matrix.Size; column++)
                {
                    if (matrix.IsDark(row, column))
                    {
                        Fill(content, primitive.X + (column * module), pageHeight - primitive.Y - ((row + 1) * module), module, module);
                    }
                }
            }

            return;
        }

        DrawBars(content, primitive, symbol.Linear!, pageHeight);
    }

    private string DrawPage(IReadOnlyList<PrintPrimitive> primitives, double pageHeight, IReadOnlyDictionary<string, PdfPicture> pictures)
    {
        var content = new StringBuilder();
        foreach (var primitive in primitives)
        {
            if (primitive.Kind == PrintPrimitiveKind.Text)
            {
                DrawText(content, primitive, pageHeight);
            }
            else if (primitive.Kind == PrintPrimitiveKind.Barcode)
            {
                DrawBarcode(content, primitive, pageHeight);
            }
            else if (primitive.Kind == PrintPrimitiveKind.Image)
            {
                DrawPicture(content, primitive, pageHeight, pictures);
            }
            else
            {
                DrawShape(content, primitive, pageHeight);
            }
        }

        return content.ToString();
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct PdfPicture(string Name, int ObjectId, int Width, int Height);
}

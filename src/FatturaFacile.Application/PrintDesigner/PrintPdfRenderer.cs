// <copyright file="PrintPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Writes a resolved template as a dependency-free PDF 1.4 document: one page per sheet of the template, Helvetica text, rules, frames and barcodes
/// drawn as filled rectangles. Characters outside Latin-1 become question marks.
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

    /// <inheritdoc/>
    public string Format => PrintOutputFormats.Pdf;

    /// <inheritdoc/>
    public PrintRenderedOutput Render(PrintRenderModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var width = Pt(model.Geometry.Width);
        var height = Pt(model.Geometry.Height);
        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            string.Empty,
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>",
        };
        var kids = new List<string>();
        foreach (var page in model.Pages)
        {
            var content = DrawPage(page, model.Geometry.Height);
            var pageNumber = objects.Count + 1;
            kids.Add(pageNumber.ToString(CultureInfo.InvariantCulture) + " 0 R");
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {width} {height}] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {pageNumber + 1} 0 R >>"));
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n{content}\nendstream"));
        }

        objects[1] = string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{string.Join(' ', kids)}] /Count {kids.Count} >>");
        return new PrintRenderedOutput(Serialize(objects), model.Pages.Count);
    }

    private static byte[] Serialize(List<string> objects)
    {
        // Every character is Latin-1, so the length of the text is its length in bytes.
        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int>(objects.Count);
        for (var index = 0; index < objects.Count; index++)
        {
            offsets.Add(pdf.Length);
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{index + 1} 0 obj\n{objects[index]}\nendobj\n");
        }

        var xref = pdf.Length;
        _ = pdf.Append(CultureInfo.InvariantCulture, $"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{offset:0000000000} 00000 n \n");
        }

        _ = pdf.Append(CultureInfo.InvariantCulture, $"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        return Encoding.Latin1.GetBytes(pdf.ToString());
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
                < ' ' or > LatinLimit => content.Append('?'),
                _ => content.Append(character),
            };
        }

        _ = content.Append(") Tj ET\n");
    }

    private static void DrawShape(StringBuilder content, PrintPrimitive primitive, double pageHeight) =>
        _ = primitive.Kind == PrintPrimitiveKind.Line
            ? content.Append(CultureInfo.InvariantCulture, $"0.5 w {Pt(primitive.X)} {Pt(pageHeight - primitive.Y)} m {Pt(primitive.X + primitive.Width)} {Pt(pageHeight - primitive.Y)} l S\n")
            : content.Append(CultureInfo.InvariantCulture, $"0.5 w {Pt(primitive.X)} {Pt(pageHeight - primitive.Y - primitive.Height)} {Pt(primitive.Width)} {Pt(primitive.Height)} re S\n");

    private static void Fill(StringBuilder content, double x, double y, double width, double height) =>
        _ = content.Append(CultureInfo.InvariantCulture, $"{Pt(x)} {Pt(y)} {Pt(width)} {Pt(height)} re f\n");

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

    private string DrawPage(IReadOnlyList<PrintPrimitive> primitives, double pageHeight)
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
            else
            {
                DrawShape(content, primitive, pageHeight);
            }
        }

        return content.ToString();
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
}

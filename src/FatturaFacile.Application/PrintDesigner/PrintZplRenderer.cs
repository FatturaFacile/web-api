// <copyright file="PrintZplRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Writes a resolved template as ZPL II for a 203 dpi Zebra printer, one label per page, UTF-8 text. Pictures of the letterhead are printed as
/// one-bit graphic fields; a QR code is printed as a graphic field of the exact size of its box (so the Swiss payment part keeps its 46 mm QR code) and
/// the scissors of the perforation line are drawn with diagonals and ellipses.
/// </summary>
/// <param name="barcodes">The barcode encoder, for the QR graphic fields.</param>
public sealed class PrintZplRenderer(BarcodeService barcodes) : IPrintFormatRenderer
{
    private const double DotsPerMm = 8d;
    private const double DotsPerPoint = 203d / 72d;
    private const int QrMagnification = 6;
    private const int MinBarHeightDots = 40;

    /// <inheritdoc/>
    public string Format => PrintOutputFormats.Zpl;

    /// <inheritdoc/>
    public PrintRenderedOutput Render(PrintRenderModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var pictures = new Dictionary<string, PrintDecodedImage?>(StringComparer.Ordinal);
        var zpl = new StringBuilder();
        foreach (var page in model.Pages)
        {
            _ = zpl.Append(CultureInfo.InvariantCulture, $"^XA\n^CI28\n^PW{Dots(model.Geometry.Width)}\n^LL{Dots(model.Geometry.Height)}\n");
            foreach (var primitive in page)
            {
                _ = zpl.Append(Command(primitive, model.Images, pictures));
            }

            _ = zpl.Append("^XZ\n");
        }

        return new PrintRenderedOutput(Encoding.UTF8.GetBytes(zpl.ToString()), model.Pages.Count);
    }

    private static int Dots(double millimetres) => (int)Math.Round(millimetres * DotsPerMm, MidpointRounding.AwayFromZero);

    private static string Clean(string text) => text.Replace('^', ' ').Replace('~', ' ').Replace('\n', ' ').Replace('\r', ' ');

    private static string Text(string origin, PrintPrimitive primitive)
    {
        var height = (int)Math.Round(primitive.FontSizePt * DotsPerPoint, MidpointRounding.AwayFromZero);
        var align = primitive.Align switch
        {
            "right" => "R",
            "center" => "C",
            _ => "L",
        };
        var block = primitive.Width > 0d ? string.Create(CultureInfo.InvariantCulture, $"^FB{Math.Max(1, Dots(primitive.Width))},1,0,{align}") : string.Empty;
        return string.Create(CultureInfo.InvariantCulture, $"{origin}^A0N,{height},{height}{block}^FD{Clean(primitive.Text)}^FS\n");
    }

    private static string Box(string origin, PrintPrimitive primitive, string thickness, string color) =>
        string.Create(CultureInfo.InvariantCulture, $"{origin}^GB{Math.Max(1, Dots(primitive.Width))},{Math.Max(1, Dots(primitive.Height))},{thickness}{color}^FS\n");

    private static string Filled(string origin, PrintPrimitive primitive, string color) =>
        Box(origin, primitive, Math.Max(1, Math.Min(Dots(primitive.Width), Dots(primitive.Height))).ToString(CultureInfo.InvariantCulture), color);

    private static string Scissors(PrintPrimitive primitive)
    {
        var glyph = new StringBuilder();
        foreach (var (x0, y0, x1, y1) in PrintScissorsGlyph.Blades(primitive))
        {
            var leaning = (x1 - x0) * (y1 - y0) >= 0d ? "L" : "R";
            _ = glyph.Append(CultureInfo.InvariantCulture, $"^FO{Dots(Math.Min(x0, x1))},{Dots(Math.Min(y0, y1))}^GD{Math.Max(1, Dots(Math.Abs(x1 - x0)))},{Math.Max(1, Dots(Math.Abs(y1 - y0)))},2,B,{leaning}^FS\n");
        }

        foreach (var (cx, cy, radius) in PrintScissorsGlyph.Rings(primitive))
        {
            var diameter = Math.Max(2, Dots(2d * radius));
            _ = glyph.Append(CultureInfo.InvariantCulture, $"^FO{Dots(cx - radius)},{Dots(cy - radius)}^GE{diameter},{diameter},1,B^FS\n");
        }

        return glyph.ToString();
    }

    private static string NativeQr(string origin, string value) => string.Create(CultureInfo.InvariantCulture, $"{origin}^BQN,2,{QrMagnification}^FDQA,{value}^FS\n");

    private static string Picture(string origin, PrintPrimitive primitive, IReadOnlyDictionary<string, PrintImage> images, Dictionary<string, PrintDecodedImage?> pictures)
    {
        if (primitive.Width <= 0d || primitive.Height <= 0d || !images.TryGetValue(primitive.Text, out var image))
        {
            return string.Empty;
        }

        if (!pictures.TryGetValue(primitive.Text, out var decoded))
        {
            decoded = PrintImageDecoder.DecodePixels(image.Content.Span);
            pictures[primitive.Text] = decoded;
        }

        if (decoded is null)
        {
            return string.Empty;
        }

        // The picture keeps its proportions inside the box of the element, anchored at the top left corner.
        var scale = Math.Min(Dots(primitive.Width) / (double)decoded.Width, Dots(primitive.Height) / (double)decoded.Height);
        var (width, height) = (Math.Max(1, (int)Math.Round(decoded.Width * scale, MidpointRounding.AwayFromZero)), Math.Max(1, (int)Math.Round(decoded.Height * scale, MidpointRounding.AwayFromZero)));
        return width * height > PrintZplBitmap.MaxBytes * 8 ? string.Empty : PrintZplBitmap.Graphic(origin, width, height, PrintZplBitmap.Dots(decoded, width, height));
    }

    private string Command(PrintPrimitive primitive, IReadOnlyDictionary<string, PrintImage> images, Dictionary<string, PrintDecodedImage?> pictures)
    {
        var origin = string.Create(CultureInfo.InvariantCulture, $"^FO{Dots(primitive.X)},{Dots(primitive.Y)}");
        return primitive.Kind switch
        {
            PrintPrimitiveKind.Text => primitive.Text.Length == 0 ? string.Empty : Text(origin, primitive),
            PrintPrimitiveKind.Line => string.Create(CultureInfo.InvariantCulture, $"{origin}^GB{Math.Max(1, Dots(primitive.Width))},1,1^FS\n"),
            PrintPrimitiveKind.Box => Box(origin, primitive, "2", string.Empty),
            PrintPrimitiveKind.FilledBox => Filled(origin, primitive, string.Empty),
            PrintPrimitiveKind.WhiteBox => Filled(origin, primitive, ",W"),
            PrintPrimitiveKind.Barcode => Barcode(origin, primitive),
            PrintPrimitiveKind.Image => Picture(origin, primitive, images, pictures),
            PrintPrimitiveKind.Scissors => Scissors(primitive),
            _ => string.Empty,
        };
    }

    private string Barcode(string origin, PrintPrimitive primitive)
    {
        var value = Clean(primitive.Text);
        var height = Math.Max(MinBarHeightDots, Dots(primitive.Height));
        return primitive.Symbology switch
        {
            "qr" => QrCode(origin, primitive, value),
            "ean13" => string.Create(CultureInfo.InvariantCulture, $"{origin}^BEN,{height},Y,N^FD{value}^FS\n"),
            "code128" => string.Create(CultureInfo.InvariantCulture, $"{origin}^BCN,{height},Y,N,N^FD{value}^FS\n"),
            _ => string.Empty,
        };
    }

    private string QrCode(string origin, PrintPrimitive primitive, string value)
    {
        if (primitive.Width <= 0d || primitive.Height <= 0d)
        {
            return NativeQr(origin, value);
        }

        BarcodeSymbol symbol;
        try
        {
            symbol = barcodes.Encode(BarcodeType.QrCode, primitive.Text);
        }
        catch (BarcodeGenerationException)
        {
            return NativeQr(origin, value);
        }

        var side = Dots(Math.Min(primitive.Width, primitive.Height));
        return symbol.Matrix is { } matrix && side * side <= PrintZplBitmap.MaxBytes * 8
            ? PrintZplBitmap.Graphic(origin, side, side, PrintZplBitmap.Dots(matrix, side))
            : NativeQr(origin, value);
    }
}

// <copyright file="PrintEscPosRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Writes a resolved template as an ESC/POS byte stream for a thermal receipt printer: the elements are placed on character rows of 48 columns
/// (80 mm paper), rules become dashes, pictures and QR codes are printed as raster bit images of their real size (at most the paper width), one-
/// dimensional barcodes use the printer commands, the Swiss payment part is listed in one column with its QR code, and the paper is cut after
/// every page.
/// </summary>
/// <param name="barcodes">The barcode encoder, for the QR raster images.</param>
public sealed class PrintEscPosRenderer(BarcodeService barcodes) : IPrintFormatRenderer
{
    private const int Columns = 48;
    private const double RowToleranceMm = 1.5d;
    private const byte Escape = 0x1B;
    private const byte GroupSeparator = 0x1D;
    private const double DotsPerMm = 8d;
    private const double SwissQrMm = 46d;
    private const int MaxPictureRows = 1200;
    private const int MinModuleDots = 3;

    /// <inheritdoc/>
    public string Format => PrintOutputFormats.EscPos;

    /// <inheritdoc/>
    public PrintRenderedOutput Render(PrintRenderModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var bytes = new List<byte> { Escape, (byte)'@' };
        var pictures = new Dictionary<string, PrintDecodedImage?>(StringComparer.Ordinal);
        foreach (var page in model.Pages)
        {
            foreach (var row in Rows(page, model))
            {
                if (row.Symbol is not { } symbol)
                {
                    bytes.AddRange(Line(new string(row.Cells)));
                }
                else if (symbol.InPaymentPart && model.QrBill is { } bill)
                {
                    bytes.AddRange(PaymentPart(bill));
                }
                else if (symbol.Kind == PrintPrimitiveKind.Image)
                {
                    bytes.AddRange(Picture(symbol, model, pictures));
                }
                else
                {
                    bytes.AddRange(Barcode(symbol));
                }
            }

            bytes.AddRange([GroupSeparator, (byte)'V', 66, 0]);
        }

        return new PrintRenderedOutput(bytes.ToArray(), model.Pages.Count);
    }

    private static byte[] Latin1(string text) => Encoding.Latin1.GetBytes(new string([.. text.Select(character => character > 255 ? '?' : character)]));

    private static byte[] Line(string text) => Latin1(text.TrimEnd() + "\n");

    private static List<Row> Rows(IReadOnlyList<PrintPrimitive> page, PrintRenderModel model)
    {
        var rows = new List<Row>();
        var paymentPart = false;
        foreach (var primitive in page.OrderBy(item => item.Y).ThenBy(item => item.X))
        {
            if (primitive.InPaymentPart && model.QrBill is not null)
            {
                // The drawing of the slip is replaced by one block, where its first primitive is.
                if (!paymentPart)
                {
                    rows.Add(new Row(primitive.Y) { Symbol = primitive });
                    paymentPart = true;
                }

                continue;
            }

            if (primitive.Kind is PrintPrimitiveKind.Barcode or PrintPrimitiveKind.Image)
            {
                rows.Add(new Row(primitive.Y) { Symbol = primitive });
                continue;
            }

            if (rows.Count == 0 || rows[^1].Symbol is not null || primitive.Y - rows[^1].Y > RowToleranceMm)
            {
                rows.Add(new Row(primitive.Y));
            }

            Place(rows[^1].Cells, primitive, model.Geometry.Width);
        }

        return rows;
    }

    private static void Place(char[] cells, PrintPrimitive primitive, double sheetWidth)
    {
        var start = (int)Math.Round(primitive.X / sheetWidth * Columns, MidpointRounding.AwayFromZero);
        var text = primitive.Kind switch
        {
            PrintPrimitiveKind.Line => new string('-', Math.Max(1, (int)Math.Round(primitive.Width / sheetWidth * Columns, MidpointRounding.AwayFromZero))),
            PrintPrimitiveKind.Text => primitive.Text,
            PrintPrimitiveKind.Box or PrintPrimitiveKind.Barcode => string.Empty,
            PrintPrimitiveKind.Image or PrintPrimitiveKind.FilledBox or PrintPrimitiveKind.WhiteBox or PrintPrimitiveKind.Scissors => string.Empty,
            _ => string.Empty,
        };
        var span = Math.Max(1, (int)Math.Round(primitive.Width / sheetWidth * Columns, MidpointRounding.AwayFromZero));
        if (primitive.Kind == PrintPrimitiveKind.Text && primitive.Width > 0d)
        {
            text = text.Length > span ? text[..span] : text;
            start += primitive.Align switch
            {
                "right" => span - text.Length,
                "center" => (span - text.Length) / 2,
                _ => 0,
            };
        }

        for (var offset = 0; offset < text.Length && start + offset < Columns; offset++)
        {
            if (start + offset >= 0)
            {
                cells[start + offset] = text[offset];
            }
        }
    }

    private static byte[] Picture(PrintPrimitive primitive, PrintRenderModel model, Dictionary<string, PrintDecodedImage?> pictures)
    {
        if (primitive.Width <= 0d || primitive.Height <= 0d || !model.Images.TryGetValue(primitive.Text, out var image))
        {
            return [];
        }

        if (!pictures.TryGetValue(primitive.Text, out var decoded))
        {
            decoded = PrintImageDecoder.DecodePixels(image.Content.Span);
            pictures[primitive.Text] = decoded;
        }

        if (decoded is null)
        {
            return [];
        }

        // The picture keeps its proportions inside the box of the element at 8 dots per millimetre, no wider than the paper.
        var scale = Math.Min(
            Math.Min(primitive.Width * DotsPerMm, PrintEscPosBitmap.PaperDots) / decoded.Width,
            Math.Min(primitive.Height * DotsPerMm, MaxPictureRows) / decoded.Height);
        var width = Math.Clamp((int)Math.Round(decoded.Width * scale, MidpointRounding.AwayFromZero), 1, PrintEscPosBitmap.PaperDots);
        var height = Math.Max(1, (int)Math.Round(decoded.Height * scale, MidpointRounding.AwayFromZero));

        // The left edge is where the element is on the sheet, moved left as far as needed to stay on the paper.
        var left = (int)Math.Round(primitive.X / model.Geometry.Width * PrintEscPosBitmap.PaperDots, MidpointRounding.AwayFromZero);
        left = Math.Clamp(left, 0, PrintEscPosBitmap.PaperDots - width);
        return PrintEscPosBitmap.Raster(left, width, height, PrintZplBitmap.Dots(decoded, width, height));
    }

    private static byte[] NativeQr(string value)
    {
        var data = Encoding.UTF8.GetBytes(value);
        var length = data.Length + 3;
        return
        [
            GroupSeparator, (byte)'(', (byte)'k', 4, 0, 49, 65, 50, 0,
            GroupSeparator, (byte)'(', (byte)'k', 3, 0, 49, 67, 6,
            GroupSeparator, (byte)'(', (byte)'k', 3, 0, 49, 69, 48,
            GroupSeparator, (byte)'(', (byte)'k', (byte)(length % 256), (byte)(length / 256), 49, 80, 48,
            .. data,
            GroupSeparator, (byte)'(', (byte)'k', 3, 0, 49, 81, 48,
            (byte)'\n',
        ];
    }

    private byte[] PaymentPart(PrintQrBillData bill)
    {
        var bytes = new List<byte>();
        foreach (var line in PrintEscPosQrBill.Title(bill))
        {
            bytes.AddRange(Line(line));
        }

        bytes.AddRange(QrCode(bill.Payload, SwissQrMm, swissCross: true));
        foreach (var line in PrintEscPosQrBill.Details(bill))
        {
            bytes.AddRange(Line(line.Length > Columns ? line[..Columns] : line));
        }

        return [.. bytes];
    }

    /// <summary>A QR code centred on the paper with blank lines around it, or the printer command when it cannot be drawn.</summary>
    /// <param name="value">The content of the code.</param>
    /// <param name="sideMm">The wanted side in millimetres.</param>
    /// <param name="swissCross">Whether the Swiss cross is drawn in the middle.</param>
    /// <returns>The commands.</returns>
    private byte[] QrCode(string value, double sideMm, bool swissCross)
    {
        BarcodeSymbol symbol;
        try
        {
            symbol = barcodes.Encode(BarcodeType.QrCode, value);
        }
        catch (BarcodeGenerationException)
        {
            return NativeQr(value);
        }

        if (symbol.Matrix is not { } matrix || matrix.Size * MinModuleDots > PrintEscPosBitmap.PaperDots)
        {
            return NativeQr(value);
        }

        // A box without a size, or one too small to scan, gets the smallest readable module size.
        var side = Math.Clamp((int)Math.Round(sideMm * DotsPerMm, MidpointRounding.AwayFromZero), matrix.Size * MinModuleDots, PrintEscPosBitmap.PaperDots);
        var dots = PrintZplBitmap.Dots(matrix, side);
        if (swissCross)
        {
            PrintEscPosBitmap.SwissCross(dots, side);
        }

        return [(byte)'\n', .. PrintEscPosBitmap.Raster((PrintEscPosBitmap.PaperDots - side) / 2, side, side, dots), (byte)'\n'];
    }

    private byte[] Barcode(PrintPrimitive primitive)
    {
        if (string.Equals(primitive.Symbology, "qr", StringComparison.Ordinal))
        {
            return QrCode(primitive.Text, Math.Min(primitive.Width, primitive.Height), swissCross: false);
        }

        var data = Encoding.ASCII.GetBytes(primitive.Text);
        var bytes = new List<byte>();
        switch (primitive.Symbology)
        {
            case "ean13":
                bytes.AddRange([GroupSeparator, (byte)'k', 67, (byte)data.Length]);
                bytes.AddRange(data);
                break;
            case "code128":
                bytes.AddRange([GroupSeparator, (byte)'h', 60, GroupSeparator, (byte)'k', 73, (byte)(data.Length + 2), (byte)'{', (byte)'B']);
                bytes.AddRange(data);
                break;
            default:
                return [];
        }

        bytes.Add((byte)'\n');
        return [.. bytes];
    }

    private sealed class Row(double y)
    {
        public double Y { get; } = y;

        public char[] Cells { get; } = [.. new string(' ', Columns)];

        public PrintPrimitive? Symbol { get; init; }
    }
}

// <copyright file="PrintQrBillPainter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using System.Text.Json;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Draws the Swiss payment part inside its swiss_qr_bill frame, to the layout of the SIX Implementation Guidelines: the receipt (62 mm) and the
/// payment section (148 mm), the 46 x 46 mm QR code with the 7 x 7 mm Swiss cross, the headings and values in the sizes of the style guide, and the
/// perforation lines with their scissors. The scissors are not a font character (the PDF font is Latin-1): they are drawn as a glyph of lines and
/// circles (<see cref="PrintPrimitiveKind.Scissors"/>).
/// </summary>
public static class PrintQrBillPainter
{
    private const double PointsPerMm = 72d / 25.4d;
    private const double AscentShare = 0.8d;
    private const double ReceiptWidth = 62d;
    private const double ReceiptTextWidth = 52d;
    private const double PaymentTextWidth = 87d;
    private const double QrX = 67d;
    private const double QrY = 17d;
    private const double QrSize = 46d;
    private const double CrossSize = 7d;
    private const double DashMm = 1d;
    private const double CornerMm = 3d;
    private const double ScissorsLengthMm = 5d;
    private const double ScissorsWidthMm = 4d;
    private const double ScissorsOffsetMm = 8d;

    /// <summary>Draws the payment part.</summary>
    /// <param name="element">The swiss_qr_bill element, with its position on the sheet.</param>
    /// <param name="bill">The bill and the texts in the language of the document.</param>
    /// <returns>The primitives, in drawing order.</returns>
    public static IReadOnlyList<PrintPrimitive> Paint(PrintLayoutElement element, PrintQrBillData bill)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(bill);
        var canvas = new Canvas(element.AbsoluteX, element.AbsoluteY, bill.Labels);
        var config = PrintLayoutJson.Get(element.Raw, "qr_bill") ?? default;
        var sizes = new Sizes(
            Size(config, "title_pt", 11d),
            new SectionStyle(Size(config, "receipt_heading_pt", 6d), Size(config, "receipt_value_pt", 8d), 3.5d),
            new SectionStyle(Size(config, "payment_heading_pt", 8d), Size(config, "payment_value_pt", 10d), 4.2d));
        if (PerforationEnabled(config))
        {
            Perforation(canvas, element.Width, element.Height);
        }

        Receipt(canvas, bill.Request, sizes);
        PaymentPart(canvas, bill.Request, sizes);
        QrCode(canvas, bill.Payload);
        return canvas.Primitives;
    }

    private static double Size(JsonElement config, string key, double fallback) => PrintLayoutJson.GetNumber(config, key) ?? fallback;

    private static bool PerforationEnabled(JsonElement config) =>
        PrintLayoutJson.Get(config, "perforation_scissors_line") is not { ValueKind: JsonValueKind.False };

    private static void Perforation(Canvas canvas, double width, double height)
    {
        for (var x = 0d; x + DashMm <= width; x += 2d * DashMm)
        {
            canvas.Add(new PrintPrimitive(PrintPrimitiveKind.Line, canvas.X + x, canvas.Y, DashMm, 0d));
        }

        for (var y = 0d; y + DashMm <= height; y += 2d * DashMm)
        {
            canvas.Add(new PrintPrimitive(PrintPrimitiveKind.Box, canvas.X + ReceiptWidth, canvas.Y + y, 0d, DashMm));
        }

        // One pair of scissors on each line, over a white patch that interrupts the dashes.
        Scissors(canvas, canvas.X + ScissorsOffsetMm, canvas.Y - (ScissorsWidthMm / 2d), ScissorsLengthMm, ScissorsWidthMm, "right");
        Scissors(canvas, canvas.X + ReceiptWidth - (ScissorsWidthMm / 2d), canvas.Y + ScissorsOffsetMm, ScissorsWidthMm, ScissorsLengthMm, "up");
    }

    private static void Scissors(Canvas canvas, double x, double y, double width, double height, string direction)
    {
        canvas.Add(new PrintPrimitive(PrintPrimitiveKind.WhiteBox, x - 0.5d, y - 0.5d, width + 1d, height + 1d));
        canvas.Add(new PrintPrimitive(PrintPrimitiveKind.Scissors, x, y, width, height, direction));
    }

    private static void Receipt(Canvas canvas, SwissQrBillRequest request, Sizes sizes)
    {
        canvas.Text(5d, 10d, ReceiptTextWidth, sizes.Title, bold: true, canvas.Label(PrintQrBillLabels.Receipt));
        var y = 17d;
        y = Section(canvas, 5d, y, ReceiptTextWidth, canvas.Label(PrintQrBillLabels.AccountPayableTo), AccountLines(request), sizes.ReceiptStyle);
        if (!string.Equals(request.ReferenceType, "NON", StringComparison.Ordinal))
        {
            var reference = SwissQrBillSvgRenderer.FormatReference(request.ReferenceType, request.Reference);
            y = Section(canvas, 5d, y, ReceiptTextWidth, canvas.Label(PrintQrBillLabels.Reference), [reference], sizes.ReceiptStyle);
        }

        if (request.Debtor is { } debtor)
        {
            _ = Section(canvas, 5d, y, ReceiptTextWidth, canvas.Label(PrintQrBillLabels.PayableBy), SwissQrBillSvgRenderer.AddressLines(debtor), sizes.ReceiptStyle);
        }
        else
        {
            canvas.Text(5d, y, ReceiptTextWidth, sizes.ReceiptStyle.Heading, bold: true, canvas.Label(PrintQrBillLabels.PayableByNameAddress));
            CornerBox(canvas, 5d, y + 1.5d, 52d, 20d);
        }

        canvas.Text(5d, 71d, ReceiptTextWidth, sizes.ReceiptStyle.Heading, bold: true, canvas.Label(PrintQrBillLabels.Currency));
        canvas.Text(5d, 75d, ReceiptTextWidth, sizes.ReceiptStyle.Value, bold: false, request.Currency);
        canvas.Text(20d, 71d, ReceiptTextWidth, sizes.ReceiptStyle.Heading, bold: true, canvas.Label(PrintQrBillLabels.Amount));
        if (request.Amount is { } amount)
        {
            canvas.Text(20d, 75d, ReceiptTextWidth, sizes.ReceiptStyle.Value, bold: false, SwissQrBillSvgRenderer.FormatAmount(amount));
        }
        else
        {
            CornerBox(canvas, 27d, 69d, 30d, 10d);
        }

        canvas.Text(5d, 86d, ReceiptTextWidth, sizes.ReceiptStyle.Heading, bold: true, canvas.Label(PrintQrBillLabels.AcceptancePoint), "right");
    }

    private static void PaymentPart(Canvas canvas, SwissQrBillRequest request, Sizes sizes)
    {
        canvas.Text(QrX, 10d, PaymentTextWidth, sizes.Title, bold: true, canvas.Label(PrintQrBillLabels.PaymentPart));
        canvas.Text(QrX, 71d, PaymentTextWidth, sizes.PaymentStyle.Heading, bold: true, canvas.Label(PrintQrBillLabels.Currency));
        canvas.Text(QrX, 76d, PaymentTextWidth, sizes.PaymentStyle.Value, bold: false, request.Currency);
        canvas.Text(85d, 71d, PaymentTextWidth, sizes.PaymentStyle.Heading, bold: true, canvas.Label(PrintQrBillLabels.Amount));
        if (request.Amount is { } amount)
        {
            canvas.Text(85d, 76d, PaymentTextWidth, sizes.PaymentStyle.Value, bold: false, SwissQrBillSvgRenderer.FormatAmount(amount));
        }
        else
        {
            CornerBox(canvas, 78d, 73d, 40d, 15d);
        }

        var y = 10d;
        y = Section(canvas, 118d, y, PaymentTextWidth, canvas.Label(PrintQrBillLabels.AccountPayableTo), AccountLines(request), sizes.PaymentStyle);
        if (!string.Equals(request.ReferenceType, "NON", StringComparison.Ordinal))
        {
            var reference = SwissQrBillSvgRenderer.FormatReference(request.ReferenceType, request.Reference);
            y = Section(canvas, 118d, y, PaymentTextWidth, canvas.Label(PrintQrBillLabels.Reference), [reference], sizes.PaymentStyle);
        }

        if (!string.IsNullOrWhiteSpace(request.UnstructuredMessage))
        {
            y = Section(canvas, 118d, y, PaymentTextWidth, canvas.Label(PrintQrBillLabels.AdditionalInformation), [request.UnstructuredMessage], sizes.PaymentStyle);
        }

        if (request.Debtor is { } debtor)
        {
            _ = Section(canvas, 118d, y, PaymentTextWidth, canvas.Label(PrintQrBillLabels.PayableBy), SwissQrBillSvgRenderer.AddressLines(debtor), sizes.PaymentStyle);
        }
        else
        {
            canvas.Text(118d, y, PaymentTextWidth, sizes.PaymentStyle.Heading, bold: true, canvas.Label(PrintQrBillLabels.PayableByNameAddress));
            CornerBox(canvas, 118d, y + 2d, 65d, 25d);
        }
    }

    private static List<string> AccountLines(SwissQrBillRequest request) =>
        [SwissQrBillSvgRenderer.FormatIban(request.Account), .. SwissQrBillSvgRenderer.AddressLines(request.Creditor)];

    private static double Section(Canvas canvas, double x, double y, double width, string heading, IEnumerable<string> values, SectionStyle style)
    {
        var (headingSize, valueSize, lineHeight) = (style.Heading, style.Value, style.LineHeight);
        canvas.Text(x, y, width, headingSize, bold: true, heading);
        var current = y + lineHeight;
        foreach (var value in values)
        {
            canvas.Text(x, current, width, valueSize, bold: false, value);
            current += lineHeight;
        }

        return current + (lineHeight / 2d);
    }

    private static void QrCode(Canvas canvas, string payload)
    {
        canvas.Add(new PrintPrimitive(PrintPrimitiveKind.Barcode, canvas.X + QrX, canvas.Y + QrY, QrSize, QrSize, payload, Symbology: "qr"));

        // The Swiss cross: a 7 x 7 mm square with a white border, a black field and a white cross, centred on the QR code.
        var left = canvas.X + QrX + ((QrSize - CrossSize) / 2d);
        var top = canvas.Y + QrY + ((QrSize - CrossSize) / 2d);
        canvas.Add(new PrintPrimitive(PrintPrimitiveKind.WhiteBox, left, top, CrossSize, CrossSize));
        canvas.Add(new PrintPrimitive(PrintPrimitiveKind.FilledBox, left + 0.5d, top + 0.5d, CrossSize - 1d, CrossSize - 1d));
        canvas.Add(new PrintPrimitive(PrintPrimitiveKind.WhiteBox, left + 2.92d, top + 1.55d, 1.16d, 3.9d));
        canvas.Add(new PrintPrimitive(PrintPrimitiveKind.WhiteBox, left + 1.55d, top + 2.92d, 3.9d, 1.16d));
    }

    private static void CornerBox(Canvas canvas, double x, double y, double width, double height)
    {
        var right = x + width;
        var bottom = y + height;
        foreach (var (cx, cy, dx, dy) in new (double, double, double, double)[] { (x, y, 1d, 1d), (right, y, -1d, 1d), (x, bottom, 1d, -1d), (right, bottom, -1d, -1d) })
        {
            canvas.Add(new PrintPrimitive(PrintPrimitiveKind.Line, canvas.X + Math.Min(cx, cx + (dx * CornerMm)), canvas.Y + cy, CornerMm, 0d));
            canvas.Add(new PrintPrimitive(PrintPrimitiveKind.Box, canvas.X + cx, canvas.Y + Math.Min(cy, cy + (dy * CornerMm)), 0d, CornerMm));
        }
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct SectionStyle(double Heading, double Value, double LineHeight);

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Sizes(double Title, SectionStyle ReceiptStyle, SectionStyle PaymentStyle);

    private sealed class Canvas(double x, double y, IReadOnlyDictionary<string, string> labels)
    {
        public double X { get; } = x;

        public double Y { get; } = y;

        public List<PrintPrimitive> Primitives { get; } = [];

        public void Add(PrintPrimitive primitive) => Primitives.Add(primitive with { InPaymentPart = true });

        public string Label(string key) => labels.TryGetValue(key, out var text) && text.Length > 0 ? text : PrintQrBillLabels.English(key);

        /// <summary>Adds a line of text whose baseline is some millimetres below the top of the payment part.</summary>
        /// <param name="left">The left edge.</param>
        /// <param name="baseline">The distance of the baseline from the top of the payment part.</param>
        /// <param name="width">The width of the line, for the alignment.</param>
        /// <param name="size">The font size in points.</param>
        /// <param name="bold">Whether the text is bold.</param>
        /// <param name="content">The text.</param>
        /// <param name="align">The alignment.</param>
        public void Text(double left, double baseline, double width, double size, bool bold, string content, string align = "left") =>
            Add(new PrintPrimitive(PrintPrimitiveKind.Text, X + left, Y + baseline - (size * AscentShare / PointsPerMm), width, size / PointsPerMm, content, size, bold, align));
    }
}

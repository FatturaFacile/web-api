// <copyright file="QrBillSlipPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Prints the receipt and the payment part at the bottom of an A4 page (210 x 105 mm).
/// </summary>
public static class QrBillSlipPdf
{
    private const double QrSide = 46d;
    private const double QrLeft = 67d;
    private const double QrTop = 17d;
    private const double ReceiptBottom = 72d;
    private const double PaymentBottom = 104d;

    /// <summary>
    /// Writes the slip.
    /// </summary>
    /// <param name="request">The slip.</param>
    /// <param name="billInformation">The billing information.</param>
    /// <param name="modules">The modules of the QR code.</param>
    /// <param name="language">The language.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(SwissQrBillRequest request, string? billInformation, QrCodeMatrix modules, string? language)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(modules);
        var canvas = new PdfCanvas();
        Draw(canvas, request, billInformation, modules, QrBillSlipLabels.For(language));
        return canvas.ToPdf();
    }

    /// <summary>
    /// Writes several slips into one file, one page each.
    /// </summary>
    /// <param name="slips">The slips with the modules of their QR codes; at least one.</param>
    /// <param name="language">The language.</param>
    /// <returns>The bytes of the PDF file.</returns>
    /// <exception cref="ArgumentException">There is no slip.</exception>
    public static byte[] WritePages(IReadOnlyList<(SwissQrBillRequest Request, QrCodeMatrix Modules)> slips, string? language)
    {
        ArgumentNullException.ThrowIfNull(slips);
        if (slips.Count == 0)
        {
            throw new ArgumentException("At least one slip is required.", nameof(slips));
        }

        var labels = QrBillSlipLabels.For(language);
        var canvas = new PdfCanvas();
        for (var index = 0; index < slips.Count; index++)
        {
            if (index > 0)
            {
                canvas.NewPage();
            }

            Draw(canvas, slips[index].Request, billInformation: null, slips[index].Modules, labels);
        }

        return canvas.ToPdf();
    }

    private static void Draw(PdfCanvas canvas, SwissQrBillRequest request, string? billInformation, QrCodeMatrix modules, QrBillSlipLabels labels)
    {
        canvas.Line(0, 0.2, 210, 0.2, dashed: true);
        canvas.Line(62, 0, 62, 105, dashed: true);
        canvas.Text(88, -1.5, 7, bold: false, labels.Separate);
        Receipt(canvas, request, labels);
        PaymentPart(canvas, request, billInformation, labels);
        Code(canvas, modules);
    }

    private static void Receipt(PdfCanvas canvas, SwissQrBillRequest request, QrBillSlipLabels labels)
    {
        const double top = 14;
        var column = new Column(canvas, 5, 6, 8, 32);
        canvas.Text(5, 8, 11, bold: true, labels.Receipt);
        var account = Account(request);
        var debtor = request.Debtor is null ? null : SwissQrBillSvgRenderer.AddressLines(request.Debtor);
        List<string> reference = request.Reference.Length > 0 ? [Reference(request)] : [];

        // Long names would reach the amount: the street is then left out of the receipt, as the style guide allows.
        if (top + column.Height(account) + column.Height(reference) + column.Height(debtor) > ReceiptBottom)
        {
            account = [account[0], account[1], account[^1]];
            debtor = debtor is null ? null : [debtor[0], debtor[^1]];
        }

        var y = column.Section(top, labels.Account, account);
        if (reference.Count > 0)
        {
            y = column.Section(y, labels.Reference, reference);
        }

        _ = debtor is null
            ? column.Blank(y, labels.PayableByBlank, 50, 15)
            : column.Section(y, labels.PayableBy, debtor);
        canvas.Text(5, 74, 6, bold: true, labels.Currency);
        canvas.Text(20, 74, 6, bold: true, labels.Amount);
        canvas.Text(5, 78, 8, bold: false, request.Currency);
        canvas.Text(20, 78, 8, bold: false, Amount(request));
        canvas.Text(34, 88, 6, bold: true, labels.Acceptance);
    }

    private static void PaymentPart(PdfCanvas canvas, SwissQrBillRequest request, string? billInformation, QrBillSlipLabels labels)
    {
        canvas.Text(QrLeft, 8, 11, bold: true, labels.Payment);
        canvas.Text(QrLeft, 72, 8, bold: true, labels.Currency);
        canvas.Text(QrLeft + 18, 72, 8, bold: true, labels.Amount);
        canvas.Text(QrLeft, 77, 10, bold: false, request.Currency);
        canvas.Text(QrLeft + 18, 77, 10, bold: false, Amount(request));

        const double top = 8;
        var account = Account(request);
        var debtor = request.Debtor is null ? null : SwissQrBillSvgRenderer.AddressLines(request.Debtor);
        List<string> reference = request.Reference.Length > 0 ? [Reference(request)] : [];
        var message = $"{request.UnstructuredMessage} {billInformation}".Trim();
        List<string> information = message.Length > 0 ? [message] : [];

        // Long names and messages take the smaller of the two type sizes the style guide allows.
        var column = new Column(canvas, 132, 8, 10, 38);
        if (top + column.Height(account) + column.Height(reference) + column.Height(information) + column.Height(debtor) > PaymentBottom)
        {
            column = new Column(canvas, 132, 6, 8, 47);
        }

        var y = column.Section(top, labels.Account, account);
        if (reference.Count > 0)
        {
            y = column.Section(y, labels.Reference, reference);
        }

        if (information.Count > 0)
        {
            y = column.Section(y, labels.Information, information);
        }

        _ = debtor is null
            ? column.Blank(y, labels.PayableByBlank, 65, 20)
            : column.Section(y, labels.PayableBy, debtor);
    }

    private static void Code(PdfCanvas canvas, QrCodeMatrix modules)
    {
        var module = modules.Size == 0 ? 0 : QrSide / modules.Size;
        for (var row = 0; row < modules.Size; row++)
        {
            for (var column = 0; column < modules.Size; column++)
            {
                if (modules.IsDark(row, column))
                {
                    canvas.Fill(QrLeft + (column * module), QrTop + (row * module), module, module);
                }
            }
        }

        // The Swiss cross, 7 x 7 mm in the centre of the code.
        const double left = QrLeft + ((QrSide - 7) / 2);
        const double top = QrTop + ((QrSide - 7) / 2);
        canvas.Fill(left, top, 7, 7, white: true);
        canvas.Fill(left + 0.5, top + 0.5, 6, 6);
        canvas.Fill(left + 2.92, top + 1.55, 1.16, 3.9, white: true);
        canvas.Fill(left + 1.55, top + 2.92, 3.9, 1.16, white: true);
    }

    private static List<string> Account(SwissQrBillRequest request) =>
        [SwissQrBillSvgRenderer.FormatIban(request.Account), .. SwissQrBillSvgRenderer.AddressLines(request.Creditor)];

    private static string Reference(SwissQrBillRequest request) =>
        SwissQrBillSvgRenderer.FormatReference(request.ReferenceType, request.Reference);

    private static string Amount(SwissQrBillRequest request) =>
        request.Amount is { } amount ? SwissQrBillSvgRenderer.FormatAmount(amount) : string.Empty;

    private sealed record Column(PdfCanvas Canvas, double Left, int HeadingSize, int TextSize, int Width)
    {
        private double Leading => TextSize * 0.45;

        public double Height(IReadOnlyList<string>? values) =>
            values is null || values.Count == 0 ? 0 : Leading * (values.Sum(value => Wrap(value, Width).Count()) + 1.4);

        public double Section(double top, string heading, IReadOnlyList<string> values)
        {
            Canvas.Text(Left, top, HeadingSize, bold: true, heading);
            var y = top;
            foreach (var line in values.SelectMany(value => Wrap(value, Width)))
            {
                y += Leading;
                Canvas.Text(Left, y, TextSize, bold: false, line);
            }

            return y + (Leading * 1.4);
        }

        public double Blank(double top, string heading, double width, double height)
        {
            Canvas.Text(Left, top, HeadingSize, bold: true, heading);
            var y = top + 1.5;
            Canvas.Line(Left, y, Left + width, y);
            Canvas.Line(Left, y + height, Left + width, y + height);
            Canvas.Line(Left, y, Left, y + height);
            Canvas.Line(Left + width, y, Left + width, y + height);
            return y + height;
        }

        private static IEnumerable<string> Wrap(string text, int width)
        {
            var rest = text.Trim();
            while (rest.Length > width)
            {
                var cut = rest.AsSpan(0, width + 1).LastIndexOf(' ');
                cut = cut > 0 ? cut : width;
                yield return rest[..cut].TrimEnd();
                rest = rest[cut..].TrimStart();
            }

            yield return rest;
        }
    }
}

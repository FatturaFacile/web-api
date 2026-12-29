// <copyright file="BillingPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Application.Tools.VcardQr;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>
/// Prints an invoice or quote on A4: letterhead, address window, lines, totals, notes and, for an unpaid invoice, the
/// payment part at the bottom of the last page.
/// </summary>
internal static class BillingPdf
{
    private const double WindowLeft = 118d;
    private const double RepeatedHeaderTop = 20d;
    private const double SlipHeight = 105d;
    private const double SlipClearance = 184d;
    private const double LineStep = 4.6d;
    private const double RowPadding = 2.6d;
    private const double TotalsStep = 4.8d;
    private const double NotesStep = 4.4d;
    private const double Divider = 0.87d;

    private static readonly NumberFormatInfo PriceFormat = new()
    {
        NumberDecimalSeparator = ".",
        NumberGroupSeparator = "'",
        NumberGroupSizes = [3],
    };

    /// <summary>Prints the document.</summary>
    /// <param name="input">What was entered; it has no issues.</param>
    /// <param name="build">The checked document.</param>
    /// <param name="labels">The words in the language of the document.</param>
    /// <param name="modules">The QR code of the payment part, when one is printed.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(BillingInput input, BillingBuild build, BillingLabels labels, QrCodeMatrix? modules)
    {
        var page = new ToolPageWriter();
        Heading(page, input, build, labels);
        var columns = input.VatEnabled ? new Columns(86, 124, 148, 163) : new Columns(98, 134, 160, VatRight: null);
        var y = Table(page, build.Print.Lines, labels, columns);
        y = Totals(page, y, input.Currency!, build.Result, labels);
        y = Notes(page, y, build.Print.Notes);
        if (build.Bill is not null && modules is not null)
        {
            if (y > SlipClearance)
            {
                page.Canvas.NewPage();
            }

            page.Canvas.UseArea(SlipHeight);
            QrBillSlipPdf.Draw(page.Canvas, build.Bill, build.BillInformation, modules, input.Language);
            page.Canvas.UseArea(height: null);
        }

        page.PageNumbers((number, count) => labels.Page
            .Replace(":pages", count.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace(":page", number.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal));
        return page.Canvas.ToPdf();
    }

    private static void Heading(ToolPageWriter page, BillingInput input, BillingBuild build, BillingLabels labels)
    {
        var print = build.Print;
        List<string> lines = [.. SwissQrBillSvgRenderer.AddressLines(print.Sender).Skip(1), print.Contact];
        if (print.VatNumber.Length > 0)
        {
            lines.Add($"{labels.VatNumber}: {print.VatNumber}");
        }

        var logo = VcardLogo.TryParse(input.Logo, out var found) ? found : null;
        page.Header(print.Sender.Name, lines, logo);
        page.Window(WindowLeft, print.Customer);
        page.Text(ToolPageWriter.Left, 92, 16, $"{labels.Title} {print.Number}", bold: true);
        if (input.ClosedOn is { } closed)
        {
            Stamp(page, labels.Stamp.Replace(":date", Day(closed), StringComparison.Ordinal));
        }

        var x = Pair(page, ToolPageWriter.Left, labels.Date, Day(input.Date!.Value));
        _ = Pair(page, x + 12, labels.DueDate, Day(build.Result.DueDate!.Value));
    }

    private static double Pair(ToolPageWriter page, double x, string label, string value)
    {
        page.Text(x, 101, 9, label, gray: ToolPageWriter.Gray);
        var at = x + HelveticaMetrics.Width(label, 9, bold: false) + 2;
        page.Text(at, 101, 9, value);
        return at + HelveticaMetrics.Width(value, 9, bold: false);
    }

    private static void Stamp(ToolPageWriter page, string text)
    {
        var value = text.ToUpperInvariant();
        const double top = 90;
        const double bottom = top + 9;
        var left = ToolPageWriter.Right - HelveticaMetrics.Width(value, 10, bold: true) - 8;
        page.Canvas.Line(left, top, ToolPageWriter.Right, top);
        page.Canvas.Line(left, bottom, ToolPageWriter.Right, bottom);
        page.Canvas.Line(left, top, left, bottom);
        page.Canvas.Line(ToolPageWriter.Right, top, ToolPageWriter.Right, bottom);
        page.Text(left + 4, top + 2.8, 10, value, bold: true);
    }

    private static double TableHeader(ToolPageWriter page, double top, BillingLabels labels, Columns columns)
    {
        page.Text(ToolPageWriter.Left, top, 8.5, labels.Description, bold: true, ToolPageWriter.Gray);
        page.TextRight(columns.QuantityRight, top, 8.5, labels.Quantity, bold: true, ToolPageWriter.Gray);
        page.TextRight(columns.PriceRight, top, 8.5, labels.Price, bold: true, ToolPageWriter.Gray);
        if (columns.VatRight is { } vat)
        {
            page.TextRight(vat, top, 8.5, labels.Vat, bold: true, ToolPageWriter.Gray);
        }

        page.TextRight(ToolPageWriter.Right, top, 8.5, labels.Amount, bold: true, ToolPageWriter.Gray);
        page.Canvas.Line(ToolPageWriter.Left, top + 5, ToolPageWriter.Right, top + 5, gray: ToolPageWriter.Gray);
        return top + 7.5;
    }

    private static double Table(ToolPageWriter page, IReadOnlyList<BillingPrintLine> lines, BillingLabels labels, Columns columns)
    {
        var y = TableHeader(page, 114, labels, columns);
        foreach (var line in lines)
        {
            var text = line.Description.SelectMany(part => ToolPageWriter.Wrap(part, columns.TextWidth, 9.5)).ToList();
            var height = (Math.Max(1, text.Count) * LineStep) + RowPadding;

            // A row is kept together unless it is taller than a page.
            var fits = RepeatedHeaderTop + 7.5 + height <= ToolPageWriter.Bottom;
            if (fits && y + height > ToolPageWriter.Bottom)
            {
                y = Break(page, labels, columns);
            }

            Figures(page, y, line, columns);
            y = Description(page, y, text, labels, columns) + RowPadding;
            page.Canvas.Line(ToolPageWriter.Left, y - 1.4, ToolPageWriter.Right, y - 1.4, gray: Divider);
        }

        return y;
    }

    private static double Description(ToolPageWriter page, double y, List<string> text, BillingLabels labels, Columns columns)
    {
        foreach (var part in text)
        {
            if (y + LineStep > ToolPageWriter.Bottom)
            {
                y = Break(page, labels, columns);
            }

            page.Text(ToolPageWriter.Left, y, 9.5, part);
            y += LineStep;
        }

        // A line without a description still takes the height of its figures.
        return text.Count == 0 ? y + LineStep : y;
    }

    private static double Break(ToolPageWriter page, BillingLabels labels, Columns columns)
    {
        page.Canvas.NewPage();
        return TableHeader(page, RepeatedHeaderTop, labels, columns);
    }

    private static void Figures(ToolPageWriter page, double y, BillingPrintLine line, Columns columns)
    {
        if (line.Quantity is { } quantity && line.Amount is not null)
        {
            page.TextRight(columns.QuantityRight, y, 9.5, quantity.ToString("0.####", CultureInfo.InvariantCulture));
        }

        if (line.Amount is not { } amount)
        {
            return;
        }

        page.TextRight(columns.PriceRight, y, 9.5, Price(line.UnitPrice!.Value));
        if (columns.VatRight is { } vat)
        {
            page.TextRight(vat, y, 9.5, Percent(line.VatRate));
        }

        page.TextRight(ToolPageWriter.Right, y, 9.5, ToolPdfText.Money(amount));
    }

    private static double Totals(ToolPageWriter page, double y, string currency, BillingDto result, BillingLabels labels)
    {
        List<(string Label, decimal Value)> rows = [];
        if (result.VatRows.Count > 0)
        {
            rows.Add((labels.NetTotal, result.NetTotal));
            rows.AddRange(result.VatRows.Select(row => (
                labels.VatOn
                    .Replace(":rate", Percent(row.Rate), StringComparison.Ordinal)
                    .Replace(":taxable", ToolPdfText.Money(row.Taxable), StringComparison.Ordinal),
                row.Tax)));
        }

        if (y + (rows.Count * TotalsStep) + 13 > ToolPageWriter.Bottom)
        {
            page.Canvas.NewPage();
            y = RepeatedHeaderTop;
        }

        y += 3;
        foreach (var (label, value) in rows)
        {
            page.Text(WindowLeft, y, 9.5, label, gray: ToolPageWriter.Gray);
            page.TextRight(ToolPageWriter.Right, y, 9.5, ToolPdfText.Money(value));
            y += TotalsStep;
        }

        page.Canvas.Line(WindowLeft, y, ToolPageWriter.Right, y);
        page.Text(WindowLeft, y + 2, 11, $"{labels.Total} {currency}", bold: true);
        page.TextRight(ToolPageWriter.Right, y + 2, 11, ToolPdfText.Money(result.Total), bold: true);
        return y + 9;
    }

    private static double Notes(ToolPageWriter page, double y, IReadOnlyList<string> paragraphs)
    {
        if (paragraphs.Count == 0)
        {
            return y;
        }

        y += 4;
        foreach (var line in paragraphs.SelectMany(note => ToolPageWriter.Wrap(note, ToolPageWriter.Right - ToolPageWriter.Left, 9)))
        {
            if (y + NotesStep > ToolPageWriter.Bottom)
            {
                page.Canvas.NewPage();
                y = RepeatedHeaderTop;
            }

            page.Text(ToolPageWriter.Left, y, 9, line);
            y += NotesStep;
        }

        return y;
    }

    private static string Day(DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    private static string Percent(decimal rate) => rate.ToString("0.##", CultureInfo.InvariantCulture) + " %";

    private static string Price(decimal value) => value.ToString("#,##0.00##", PriceFormat);

    private sealed record Columns(double TextWidth, double QuantityRight, double PriceRight, double? VatRight);
}

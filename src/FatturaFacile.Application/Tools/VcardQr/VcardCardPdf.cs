// <copyright file="VcardCardPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.SwissFiscal;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Prints business cards of 85 x 55 mm: one per page, or ten with crop marks on an A4 sheet.</summary>
internal static class VcardCardPdf
{
    private const double CardWidth = 85d;
    private const double CardHeight = 55d;
    private const double Margin = 5d;
    private const double SheetLeft = 20d;
    private const double SheetTop = 11d;
    private const int Columns = 2;
    private const int Rows = 5;
    private const double LogoWidth = 30d;
    private const double LogoHeight = 11d;
    private const double QrSide = 24d;
    private const double LineStep = 3.3d;
    private const double AscentPerPoint = 0.3528d * 0.78d;
    private const double Gray = 0.4d;

    /// <summary>Prints the card.</summary>
    /// <param name="input">The card; every character must be printable.</param>
    /// <param name="format">The format, see <see cref="VcardCardFormats"/>.</param>
    /// <param name="modules">The QR code, or <see langword="null"/> to leave it out.</param>
    /// <param name="logo">The logo, or <see langword="null"/>.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(VcardInput input, string format, QrCodeMatrix? modules, VcardLogo? logo)
    {
        var single = string.Equals(format, VcardCardFormats.Card, StringComparison.Ordinal);
        var canvas = single ? new PdfCanvas(CardWidth, CardHeight) : new PdfCanvas(210d, 297d);
        if (logo is not null)
        {
            canvas.SetPicture(logo.Content.Span, logo.Width, logo.Height, logo.Components);
        }

        if (single)
        {
            Card(canvas, 0d, 0d, input, modules, logo);
            return canvas.ToPdf();
        }

        for (var index = 0; index < Columns * Rows; index++)
        {
            var column = index % Columns;
            var row = index / Columns;
            Card(canvas, SheetLeft + (column * CardWidth), SheetTop + (row * CardHeight), input, modules, logo);
        }

        CropMarks(canvas);
        return canvas.ToPdf();
    }

    private static void Card(PdfCanvas canvas, double left, double top, VcardInput input, QrCodeMatrix? modules, VcardLogo? logo)
    {
        var person = Printable(VcardBuilder.FullName(input));
        var company = Printable(input.Company);
        var headWidth = logo is null ? CardWidth - (2 * Margin) : 42d;
        Text(canvas, (left + Margin, top + Margin, headWidth), person.Length > 0 ? person : company, (11d, 8d, true, 0d));
        Text(canvas, (left + Margin, top + Margin + 5.2d, headWidth), Printable(input.JobTitle), (7.5d, 6d, false, Gray));
        if (logo is not null)
        {
            // Contained in its box, against the upper right corner.
            var scale = Math.Min(LogoWidth / logo.Width, LogoHeight / logo.Height);
            var width = logo.Width * scale;
            canvas.Picture(left + CardWidth - Margin - width, top + Margin, width, logo.Height * scale);
        }

        Contacts(canvas, left, top, input, person.Length > 0, modules is null ? CardWidth - (2 * Margin) : 48d);
        if (modules is not null)
        {
            Code(canvas, left + CardWidth - Margin - QrSide, top + CardHeight - Margin - QrSide, modules);
        }
    }

    private static void Contacts(PdfCanvas canvas, double left, double top, VcardInput input, bool hasPerson, double width)
    {
        var town = $"{Printable(input.PostalCode)} {Printable(input.City)}".Trim();
        var country = Printable(input.Country).ToUpperInvariant();
        if (town.Length > 0 && country.Length > 0 && !string.Equals(country, "CH", StringComparison.Ordinal))
        {
            town = $"{country}-{town}";
        }

        var website = Printable(input.Website);
        var scheme = website.IndexOf("://", StringComparison.Ordinal);
        website = (scheme < 0 ? website : website[(scheme + 3)..]).TrimEnd('/');
        var phone = Printable(input.Phone);
        var mobile = Printable(input.Mobile);
        var lines = new (string Value, bool Bold)[]
        {
            (hasPerson ? Printable(input.Company) : string.Empty, true),
            (Printable(input.Street), false),
            (town, false),
            (phone.Length > 0 ? "T " + phone : string.Empty, false),
            (mobile.Length > 0 ? "M " + mobile : string.Empty, false),
            (Printable(input.Email), false),
            (website, false),
        }.Where(line => line.Value.Length > 0).ToList();
        // Anchored to the bottom margin, so that few lines do not float in the middle of the card.
        var y = top + CardHeight - Margin - (lines.Count * LineStep) + 0.6d;
        foreach (var (value, bold) in lines)
        {
            Text(canvas, (left + Margin, y, width), value, (6.8d, 5.5d, bold, 0d));
            y += LineStep;
        }
    }

    private static void Text(PdfCanvas canvas, (double X, double Y, double Width) box, string value, (double Size, double Smallest, bool Bold, double Gray) style)
    {
        var (x, y, width) = box;
        var (size, smallest, bold, gray) = style;
        if (value.Length == 0)
        {
            return;
        }

        // A text shrinks into its width; at the smallest size it is cut.
        while (size > smallest && HelveticaMetrics.Width(value, size, bold) > width)
        {
            size = Math.Max(smallest, size - 0.25d);
        }

        var text = value;
        var length = value.Length;
        while (length > 1 && HelveticaMetrics.Width(text, size, bold) > width)
        {
            text = value[..--length].TrimEnd() + "...";
        }

        canvas.Text(x, y + (size * AscentPerPoint), size, bold, text, gray);
    }

    private static void Code(PdfCanvas canvas, double left, double top, QrCodeMatrix modules)
    {
        var module = QrSide / modules.Size;
        for (var row = 0; row < modules.Size; row++)
        {
            for (var column = 0; column < modules.Size; column++)
            {
                if (modules.IsDark(row, column))
                {
                    canvas.Fill(left + (column * module), top + (row * module), module, module);
                }
            }
        }
    }

    private static void CropMarks(PdfCanvas canvas)
    {
        const double bottom = SheetTop + (Rows * CardHeight);
        const double right = SheetLeft + (Columns * CardWidth);
        for (var column = 0; column <= Columns; column++)
        {
            var x = SheetLeft + (column * CardWidth);
            canvas.Line(x, SheetTop - 6d, x, SheetTop - 1.5d);
            canvas.Line(x, bottom + 1.5d, x, bottom + 6d);
        }

        for (var row = 0; row <= Rows; row++)
        {
            var y = SheetTop + (row * CardHeight);
            canvas.Line(SheetLeft - 6d, y, SheetLeft - 1.5d, y);
            canvas.Line(right + 1.5d, y, right + 6d, y);
        }
    }

    private static string Printable(string? value) => ToolLatinText.Transliterate(value) ?? string.Empty;
}

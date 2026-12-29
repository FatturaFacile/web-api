// <copyright file="ToolPageWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Application.Tools.VcardQr;

namespace FatturaFacile.Application.Tools.Documents;

/// <summary>
/// Lays out the A4 pages of a printed document in millimetres from the top left corner. Positions of texts are the top of
/// their line, not the baseline.
/// </summary>
internal sealed class ToolPageWriter
{
    /// <summary>The left margin.</summary>
    public const double Left = 20d;

    /// <summary>The right edge of the text.</summary>
    public const double Right = 190d;

    /// <summary>The lowest position of the content.</summary>
    public const double Bottom = 277d;

    /// <summary>The shade of secondary texts.</summary>
    public const double Gray = 0.43d;

    private const double PageWidth = 210d;
    private const double PageHeight = 297d;
    private const double AscentPerPoint = 0.3528d * 0.78d;
    private const double LogoWidth = 40d;
    private const double LogoHeight = 20d;
    private const double HeaderTop = 15d;
    private const double WindowTop = 50d;
    private const double WindowStep = 4.8d;

    /// <summary>Gets the drawing surface.</summary>
    public PdfCanvas Canvas { get; } = new(PageWidth, PageHeight);

    /// <summary>Splits a paragraph into lines that fit a width; a word wider than the line is cut.</summary>
    /// <param name="text">The paragraph.</param>
    /// <param name="width">The width.</param>
    /// <param name="size">The size in points.</param>
    /// <param name="bold">Whether it is bold.</param>
    /// <returns>The lines, one empty line for an empty paragraph.</returns>
    public static IReadOnlyList<string> Wrap(string text, double width, double size, bool bold = false)
    {
        List<string> lines = [];
        var line = string.Empty;
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = line.Length == 0 ? word : line + " " + word;
            if (HelveticaMetrics.Width(candidate, size, bold) <= width)
            {
                line = candidate;
                continue;
            }

            if (line.Length > 0)
            {
                lines.Add(line);
            }

            line = Cut(lines, word, width, size, bold);
        }

        lines.Add(line);
        return lines;
    }

    /// <summary>Writes a text from the left.</summary>
    /// <param name="x">The left position.</param>
    /// <param name="top">The top of the line.</param>
    /// <param name="size">The size in points.</param>
    /// <param name="value">The text.</param>
    /// <param name="bold">Whether it is bold.</param>
    /// <param name="gray">The shade, 0 for black.</param>
    public void Text(double x, double top, double size, string value, bool bold = false, double gray = 0)
    {
        if (value.Length > 0)
        {
            Canvas.Text(x, top + (size * AscentPerPoint), size, bold, value, gray);
        }
    }

    /// <summary>Writes a text that ends at a position.</summary>
    /// <param name="right">The right position.</param>
    /// <param name="top">The top of the line.</param>
    /// <param name="size">The size in points.</param>
    /// <param name="value">The text.</param>
    /// <param name="bold">Whether it is bold.</param>
    /// <param name="gray">The shade, 0 for black.</param>
    public void TextRight(double right, double top, double size, string value, bool bold = false, double gray = 0) =>
        Text(right - HelveticaMetrics.Width(value, size, bold), top, size, value, bold, gray);

    /// <summary>Writes the sender in the upper left corner and the logo in the upper right one.</summary>
    /// <param name="name">The name of the sender.</param>
    /// <param name="lines">The address and contact lines.</param>
    /// <param name="logo">The logo, or <see langword="null"/>.</param>
    public void Header(string name, IEnumerable<string> lines, VcardLogo? logo)
    {
        if (logo is not null)
        {
            var scale = Math.Min(LogoWidth / logo.Width, LogoHeight / logo.Height);
            var width = logo.Width * scale;
            Canvas.SetPicture(logo.Content.Span, logo.Width, logo.Height, logo.Components);
            Canvas.Picture(Right - width, HeaderTop, width, logo.Height * scale);
        }

        // With a logo the text stops short of it.
        var room = logo is null ? Right - Left : Right - Left - LogoWidth - 5;
        Text(Left, HeaderTop, 11, Wrap(name, room, 11, bold: true)[0], bold: true);
        var y = HeaderTop + 5.5;
        foreach (var line in lines.Where(line => line.Length > 0).SelectMany(line => Wrap(line, room, 9)))
        {
            Text(Left, y, 9, line, gray: Gray);
            y += 4.2;
        }
    }

    /// <summary>Writes the address shown in the window of the envelope.</summary>
    /// <param name="x">The left position of the window.</param>
    /// <param name="address">The recipient.</param>
    public void Window(double x, SwissQrBillAddress address)
    {
        var lines = SwissQrBillSvgRenderer.AddressLines(address);
        var y = WindowTop;
        for (var index = 0; index < lines.Count; index++)
        {
            Text(x, y, 10, lines[index], bold: index == 0);
            y += WindowStep;
        }
    }

    /// <summary>Numbers the pages in the upper right corner when there are two or more.</summary>
    /// <param name="label">Builds the text of a page from its number and the number of pages.</param>
    public void PageNumbers(Func<int, int, string> label)
    {
        var count = Canvas.PageCount;
        for (var index = 0; count > 1 && index < count; index++)
        {
            Canvas.SelectPage(index);
            TextRight(Right, 8, 8, label(index + 1, count), gray: Gray);
        }
    }

    private static string Cut(List<string> lines, string word, double width, double size, bool bold)
    {
        var rest = word;
        while (rest.Length > 1 && HelveticaMetrics.Width(rest, size, bold) > width)
        {
            var length = rest.Length - 1;
            while (length > 1 && HelveticaMetrics.Width(rest[..length], size, bold) > width)
            {
                length--;
            }

            lines.Add(rest[..length]);
            rest = rest[length..];
        }

        return rest;
    }
}

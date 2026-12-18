// <copyright file="AttPdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Writes a report table as a printable PDF (landscape A4, the built-in Helvetica font) without any library. Long cells are cut to the width
/// of their column and characters outside Latin-1 are replaced: the CSV, Excel and JSON files carry the complete values.
/// </summary>
public static class AttPdfWriter
{
    private const double PageWidth = 842;
    private const double PageHeight = 595;
    private const double Margin = 28;
    private const double FontSize = 6.5;
    private const double CharWidth = FontSize * 0.5;
    private const double RowHeight = 10;
    private const double TitleSize = 13;
    private const double InfoSize = 8;
    private const int MinimumChars = 4;
    private const int MaximumChars = 28;

    /// <summary>Writes the table.</summary>
    /// <param name="title">The title.</param>
    /// <param name="info">The lines under the title.</param>
    /// <param name="headings">The headings, in the order of the columns.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The document.</returns>
    public static byte[] Write(string title, IReadOnlyList<string> info, IReadOnlyList<string> headings, IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(info);
        ArgumentNullException.ThrowIfNull(headings);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        var cells = rows.Select(r => columns.Select(c => Clean(AttCsvWriter.Cell(r.GetValueOrDefault(c)))).ToList()).ToList();
        var widths = Widths(headings.Select(Clean).ToList(), cells);
        var pages = Paginate(title, info, headings.Select(Clean).ToList(), cells, widths);
        return Assemble(pages);
    }

    private static string Clean(string value)
    {
        var text = value.Replace("Σ", "Sum", StringComparison.Ordinal).Replace('\r', ' ').Replace('\n', ' ');
        return new string([.. text.Select(c => c is (>= ' ' and <= '\u00FF') or '\t' ? c : '?')]);
    }

    private static double[] Widths(IReadOnlyList<string> headings, IReadOnlyList<List<string>> cells)
    {
        var chars = new double[headings.Count];
        for (var c = 0; c < headings.Count; c++)
        {
            var longest = Math.Max(headings[c].Length, cells.Count == 0 ? 0 : cells.Max(r => r[c].Length));
            chars[c] = Math.Clamp(longest, MinimumChars, MaximumChars);
        }

        var scale = (PageWidth - (2 * Margin)) / Math.Max(1, chars.Sum());
        return [.. chars.Select(x => x * scale)];
    }

    private static string Fit(string text, double width)
    {
        var room = Math.Max(1, (int)((width - 3) / CharWidth));
        return text.Length <= room ? text : Cut(text, room);
    }

    private static string Cut(string text, int room) =>
        room > 2 ? text[..(room - 2)] + ".." : text[..room];

    private static string Escape(string text) => text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("(", "\\(", StringComparison.Ordinal).Replace(")", "\\)", StringComparison.Ordinal);

    private static string Num(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);

    private static void Line(StringBuilder page, double x, double y, double size, string text) =>
        page.Append("BT /F1 ").Append(Num(size)).Append(" Tf ").Append(Num(x)).Append(' ').Append(Num(y)).Append(" Td (").Append(Escape(text)).Append(") Tj ET\n");

    private static void Header(StringBuilder page, double y, IReadOnlyList<string> headings, double[] widths)
    {
        _ = page.Append("0.9 g ").Append(Num(Margin)).Append(' ').Append(Num(y - 2)).Append(' ').Append(Num(PageWidth - (2 * Margin))).Append(' ').Append(Num(RowHeight)).Append(" re f 0 g\n");
        Row(page, y, headings, widths);
    }

    private static void Row(StringBuilder page, double y, IReadOnlyList<string> values, double[] widths)
    {
        var x = Margin;
        for (var c = 0; c < values.Count; c++)
        {
            Line(page, x + 1.5, y, FontSize, Fit(values[c], widths[c]));
            x += widths[c];
        }
    }

    private static List<string> Paginate(string title, IReadOnlyList<string> info, IReadOnlyList<string> headings, IReadOnlyList<List<string>> cells, double[] widths)
    {
        var pages = new List<string>();
        var index = 0;
        var first = true;
        do
        {
            var page = new StringBuilder();
            var y = PageHeight - Margin;
            if (first)
            {
                Line(page, Margin, y - TitleSize, TitleSize, Clean(title));
                y -= TitleSize + 8;
                foreach (var line in info)
                {
                    y -= InfoSize + 3;
                    Line(page, Margin, y, InfoSize, Clean(line));
                }

                y -= 12;
            }

            Header(page, y, headings, widths);
            y -= RowHeight + 2;
            while (index < cells.Count && y > Margin)
            {
                Row(page, y, cells[index], widths);
                y -= RowHeight;
                index++;
            }

            pages.Add(page.ToString());
            first = false;
        }
        while (index < cells.Count);
        return pages;
    }

    private static byte[] Assemble(IReadOnlyList<string> pages)
    {
        var latin1 = Encoding.Latin1;
        using var stream = new MemoryStream();
        var offsets = new List<long>();

        void Emit(string text) => stream.Write(latin1.GetBytes(text));

        void Begin(int number)
        {
            offsets.Add(stream.Position);
            Emit(string.Create(CultureInfo.InvariantCulture, $"{number} 0 obj\n"));
        }

        Emit("%PDF-1.4\n");
        Begin(1);
        Emit("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
        Begin(2);
        var kids = string.Join(' ', pages.Select((_, i) => string.Create(CultureInfo.InvariantCulture, $"{4 + (2 * i)} 0 R")));
        Emit(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{kids}] /Count {pages.Count} >>\nendobj\n"));
        Begin(3);
        Emit("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n");
        for (var i = 0; i < pages.Count; i++)
        {
            var content = latin1.GetBytes(pages[i]);
            Begin(4 + (2 * i));
            Emit(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {Num(PageWidth)} {Num(PageHeight)}] /Resources << /Font << /F1 3 0 R >> >> /Contents {5 + (2 * i)} 0 R >>\nendobj\n"));
            Begin(5 + (2 * i));
            Emit(string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n"));
            stream.Write(content);
            Emit("\nendstream\nendobj\n");
        }

        var xref = stream.Position;
        Emit(string.Create(CultureInfo.InvariantCulture, $"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n"));
        foreach (var offset in offsets)
        {
            Emit(string.Create(CultureInfo.InvariantCulture, $"{offset:0000000000} 00000 n \n"));
        }

        Emit(string.Create(CultureInfo.InvariantCulture, $"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n"));
        return stream.ToArray();
    }
}

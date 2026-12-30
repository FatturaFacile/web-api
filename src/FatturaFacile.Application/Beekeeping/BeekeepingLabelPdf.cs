// <copyright file="BeekeepingLabelPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.PrintDesigner;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Writes the printable labels: the A4 sheet of hive QR labels and the A5 jar label. QR codes are drawn as vector squares.
/// </summary>
public static class BeekeepingLabelPdf
{
    /// <summary>The number of hive labels on a page.</summary>
    public const int LabelsPerPage = 20;

    private const int Columns = 4;
    private const double A4Width = 595;
    private const double A4Height = 842;
    private const double A5Width = 420;
    private const double A5Height = 595;
    private const double Margin = 28;
    private const double CellWidth = 134;
    private const double CellHeight = 150;
    private const double CellQr = 100;
    private const double JarQr = 90;
    private const int MaxCaption = 28;

    /// <summary>Writes the sheet of hive labels.</summary>
    /// <param name="title">The title printed on every page.</param>
    /// <param name="labels">The labels.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] QrSheet(string title, IReadOnlyList<HiveLabel> labels)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(labels);
        var pages = labels.Chunk(LabelsPerPage).Select(page =>
        {
            var content = new StringBuilder();
            Text(content, 14, Margin, A4Height - Margin, title);
            for (var index = 0; index < page.Length; index++)
            {
                var column = index % Columns;
                var line = index / Columns;
                var x = Margin + (column * CellWidth);
                var top = A4Height - Margin - 20 - (line * CellHeight);
                Qr(content, page[index].Qr, x, top - CellQr, CellQr);
                Text(content, 13, x, top - CellQr - 16, Shorten(page[index].Code));
                Text(content, 8, x, top - CellQr - 28, Shorten(page[index].Apiary));
            }

            return content.ToString();
        }).ToList();

        if (pages.Count == 0)
        {
            var empty = new StringBuilder();
            Text(empty, 14, Margin, A4Height - Margin, title);
            pages.Add(empty.ToString());
        }

        return Write(A4Width, A4Height, pages);
    }

    /// <summary>Writes the jar label.</summary>
    /// <param name="lines">The text lines; the first one is the company, the second the product.</param>
    /// <param name="qr">The QR code of the jar lot.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] JarLabel(IReadOnlyList<string> lines, QrCodeMatrix qr)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(qr);
        var content = new StringBuilder();
        var y = A5Height - 50;
        for (var index = 0; index < lines.Count; index++)
        {
            var size = index == 1 ? 20 : 12;
            Text(content, size, Margin, y, lines[index]);
            y -= size + 12;
        }

        Qr(content, qr, Margin, y - JarQr, JarQr);
        return Write(A5Width, A5Height, [content.ToString()]);
    }

    private static string Shorten(string value) => value.Length <= MaxCaption ? value : value[..MaxCaption];

    private static void Text(StringBuilder content, int size, double x, double y, string value)
    {
        _ = content.Append(CultureInfo.InvariantCulture, $"BT /F1 {size} Tf {x:0.###} {y:0.###} Td (");
        foreach (var character in value)
        {
            if (character is '(' or ')' or '\\')
            {
                _ = content.Append('\\');
            }

            _ = content.Append(character is >= ' ' and <= (char)255 ? character : '?');
        }

        _ = content.Append(") Tj ET\n");
    }

    private static void Qr(StringBuilder content, QrCodeMatrix matrix, double x, double y, double side)
    {
        var module = side / matrix.Size;
        for (var row = 0; row < matrix.Size; row++)
        {
            for (var column = 0; column < matrix.Size; column++)
            {
                if (matrix.IsDark(row, column))
                {
                    _ = content.Append(CultureInfo.InvariantCulture, $"{x + (column * module):0.###} {y + ((matrix.Size - 1 - row) * module):0.###} {module:0.###} {module:0.###} re f\n");
                }
            }
        }
    }

    private static byte[] Write(double width, double height, IReadOnlyList<string> pages)
    {
        var document = new PrintPdfDocument();
        var catalog = document.Reserve();
        var tree = document.Reserve();
        var font = document.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
        var kids = new List<int>(pages.Count);
        foreach (var page in pages)
        {
            var stream = document.AddStream(string.Empty, Encoding.Latin1.GetBytes(page));
            kids.Add(document.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent {tree} 0 R /MediaBox [0 0 {width} {height}] /Resources << /Font << /F1 {font} 0 R >> >> /Contents {stream} 0 R >>")));
        }

        document.Set(catalog, string.Create(CultureInfo.InvariantCulture, $"<< /Type /Catalog /Pages {tree} 0 R >>"));
        document.Set(tree, string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{string.Join(' ', kids.Select(k => string.Create(CultureInfo.InvariantCulture, $"{k} 0 R")))}] /Count {kids.Count} >>"));
        return document.Build(catalog);
    }
}

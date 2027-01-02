// <copyright file="LabelPdfDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// A minimal one page 100 x 150 mm PDF for warehouse labels.
/// </summary>
public static class LabelPdfDocument
{
    /// <summary>The page width in points.</summary>
    public const double PageWidth = 283.46;

    /// <summary>The page height in points.</summary>
    public const double PageHeight = 425.2;

    /// <summary>The left and right margin in points.</summary>
    public const double Margin = 17;

    /// <summary>Writes the document around a page content stream.</summary>
    /// <param name="content">The content stream.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] Write(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return WritePages([content]);
    }

    /// <summary>
    /// Writes one label page per content stream.
    /// </summary>
    /// <param name="pages">The content streams; at least one.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] WritePages(IReadOnlyList<string> pages)
    {
        ArgumentNullException.ThrowIfNull(pages);
        // Objects 1 to 3 are the catalog, the page tree and the font; every page adds the page and its content stream.
        var kids = string.Join(' ', Enumerable.Range(0, pages.Count).Select(i => string.Create(CultureInfo.InvariantCulture, $"{4 + (2 * i)} 0 R")));
        List<string> objects =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{kids}] /Count {pages.Count} >>"),
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
        ];
        for (var page = 0; page < pages.Count; page++)
        {
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageWidth} {PageHeight}] /Resources << /Font << /F1 3 0 R >> >> /Contents {5 + (2 * page)} 0 R >>"));
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Length {pages[page].Length} >>\nstream\n{pages[page]}\nendstream"));
        }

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

    /// <summary>Appends a line of text at the left margin.</summary>
    /// <param name="content">The content stream.</param>
    /// <param name="size">The font size.</param>
    /// <param name="y">The baseline.</param>
    /// <param name="value">The text.</param>
    public static void Text(StringBuilder content, int size, double y, string value)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(value);
        _ = content.Append(CultureInfo.InvariantCulture, $"BT /F1 {size} Tf {Margin:0.###} {y:0.###} Td (");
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

    /// <summary>Appends a Code 128 barcode over the printable width.</summary>
    /// <param name="content">The content stream.</param>
    /// <param name="digits">The encoded digits.</param>
    /// <param name="top">The top edge.</param>
    /// <param name="height">The bar height.</param>
    public static void Barcode(StringBuilder content, string digits, double top, double height)
    {
        ArgumentNullException.ThrowIfNull(content);
        var modules = LoadUnitLabelRenderer.Modules(digits);
        var width = (PageWidth - (2 * Margin)) / Math.Max(1, modules.Count);
        for (var index = 0; index < modules.Count; index++)
        {
            if (modules[index])
            {
                _ = content.Append(CultureInfo.InvariantCulture, $"{Margin + (index * width):0.###} {top - height:0.###} {width:0.###} {height:0.###} re f\n");
            }
        }
    }
}

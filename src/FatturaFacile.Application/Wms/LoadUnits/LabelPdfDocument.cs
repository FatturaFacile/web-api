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
        string[] objects =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [4 0 R] /Count 1 >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
            string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageWidth} {PageHeight}] /Resources << /Font << /F1 3 0 R >> >> /Contents 5 0 R >>"),
            string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n{content}\nendstream"),
        ];
        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int>(objects.Length);
        for (var index = 0; index < objects.Length; index++)
        {
            offsets.Add(pdf.Length);
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{index + 1} 0 obj\n{objects[index]}\nendobj\n");
        }

        var xref = pdf.Length;
        _ = pdf.Append(CultureInfo.InvariantCulture, $"xref\n0 {objects.Length + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{offset:0000000000} 00000 n \n");
        }

        _ = pdf.Append(CultureInfo.InvariantCulture, $"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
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

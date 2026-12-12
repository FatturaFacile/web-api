// <copyright file="LoadUnitLabelPdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Writes the load unit label as a one page 100 x 150 mm PDF: the captions as text and the SSCC barcode as bars.
/// </summary>
public static class LoadUnitLabelPdfWriter
{
    private const double PageWidth = 283.46;
    private const double PageHeight = 425.2;
    private const double Margin = 17;
    private const double BarHeight = 70;
    private const double BarTop = 110;

    /// <summary>Writes the document.</summary>
    /// <param name="label">The data.</param>
    /// <param name="texts">The captions.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] Write(LoadUnitLabelPayload label, LoadUnitLabelTexts texts)
    {
        ArgumentNullException.ThrowIfNull(label);
        ArgumentNullException.ThrowIfNull(texts);
        var content = Content(label, texts);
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

    private static string Content(LoadUnitLabelPayload label, LoadUnitLabelTexts texts)
    {
        var content = new StringBuilder();
        Text(content, 24, PageHeight - 40, label.Lpn);
        var y = PageHeight - 70;
        List<string> lines =
        [
            texts.Container + ": " + label.ContainerType,
            texts.Location + ": " + label.Bin,
            texts.GrossWeight + ": " + LoadUnitLabelRenderer.Weight(label.GrossWeightKg) + " kg",
            .. label.Items,
        ];
        if (label.Seal.Length > 0)
        {
            lines.Add(texts.Seal + ": " + label.Seal);
        }

        foreach (var line in lines)
        {
            Text(content, 11, y, line);
            y -= 15;
        }

        var modules = LoadUnitLabelRenderer.Modules(label.Sscc);
        var width = (PageWidth - (2 * Margin)) / Math.Max(1, modules.Count);
        for (var index = 0; index < modules.Count; index++)
        {
            if (modules[index])
            {
                _ = content.Append(CultureInfo.InvariantCulture, $"{Margin + (index * width):0.###} {BarTop - BarHeight:0.###} {width:0.###} {BarHeight:0.###} re f\n");
            }
        }

        Text(content, 14, BarTop - BarHeight - 18, "(00) " + label.Sscc);
        return content.ToString();
    }

    private static void Text(StringBuilder content, int size, double y, string value)
    {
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
}

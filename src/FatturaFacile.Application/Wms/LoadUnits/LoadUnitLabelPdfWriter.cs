// <copyright file="LoadUnitLabelPdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Writes the load unit label as a one page 100 x 150 mm PDF: the captions as text and the SSCC barcode as bars.
/// </summary>
public static class LoadUnitLabelPdfWriter
{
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
        return LabelPdfDocument.Write(Content(label, texts));
    }

    private static string Content(LoadUnitLabelPayload label, LoadUnitLabelTexts texts)
    {
        var content = new StringBuilder();
        LabelPdfDocument.Text(content, 24, LabelPdfDocument.PageHeight - 40, label.Lpn);
        var y = LabelPdfDocument.PageHeight - 70;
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
            LabelPdfDocument.Text(content, 11, y, line);
            y -= 15;
        }

        LabelPdfDocument.Barcode(content, label.Sscc, BarTop, BarHeight);
        LabelPdfDocument.Text(content, 14, BarTop - BarHeight - 18, "(00) " + label.Sscc);
        return content.ToString();
    }
}

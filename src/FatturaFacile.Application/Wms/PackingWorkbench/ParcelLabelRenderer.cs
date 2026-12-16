// <copyright file="ParcelLabelRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Draws the carrier label of a parcel: raw ZPL for thermal printers, or a 100 x 150 mm PDF (Laravel "labelZpl" and "labelHtml").
/// </summary>
public static class ParcelLabelRenderer
{
    private const int AddressRows = 5;
    private const double BarTop = 130;
    private const double BarHeight = 70;

    /// <summary>Renders the thermal printer label.</summary>
    /// <param name="label">The data.</param>
    /// <param name="texts">The captions.</param>
    /// <returns>The ZPL program.</returns>
    public static string Zpl(ParcelLabelData label, PackingPrintTexts texts)
    {
        ArgumentNullException.ThrowIfNull(label);
        ArgumentNullException.ThrowIfNull(texts);
        var address = string.Join("\\&", label.AddressLines.Take(AddressRows).Select(Clean));
        var parcel = string.Create(CultureInfo.InvariantCulture, $"{texts.Parcel} {label.ParcelNumber} / {label.ParcelCount}");
        List<string> lines =
        [
            "^XA",
            "^CI28",
            "^PW812",
            "^LL1218",
            "^FO40,30^A0N,30,30^FD" + Clean(label.Sender) + "^FS",
            "^FO40,100^A0N,48,48^FD" + Clean(label.Recipient) + "^FS",
            "^FO40,170^A0N,34,34^FB730,5,6,L,0^FD" + address + "^FS",
            "^FO40,400^GB730,3,3^FS",
            "^FO40,430^A0N,38,38^FD" + Clean(texts.Order + " " + label.OrderNumber) + "^FS",
            "^FO40,480^A0N,32,32^FD" + Clean(texts.Wave + " " + (label.WaveNumber ?? "-")) + "^FS",
            "^FO40,540^A0N,80,80^FD" + Clean(parcel) + "^FS",
            "^FO40,650^A0N,40,40^FD" + Clean(texts.Weight + " " + Weight(label.WeightKg) + " kg") + "^FS",
            "^FO40,720^GB730,3,3^FS",
            "^BY3,3,220",
            "^FO70,760^BCN,220,N,N,N,N^FD>;>800" + label.Sscc + "^FS",
            "^FO70,1000^A0N,40,40^FD(00) " + label.Sscc + "^FS",
        ];
        if (label.Tracking is { Length: > 0 } tracking)
        {
            lines.Add("^FO70,1060^A0N,34,34^FD" + Clean(texts.Tracking + ": " + tracking) + "^FS");
        }

        lines.Add("^XZ");
        return string.Join('\n', lines);
    }

    /// <summary>Renders the PDF label.</summary>
    /// <param name="label">The data.</param>
    /// <param name="texts">The captions.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] Pdf(ParcelLabelData label, PackingPrintTexts texts)
    {
        ArgumentNullException.ThrowIfNull(label);
        ArgumentNullException.ThrowIfNull(texts);
        var content = new StringBuilder();
        var y = LabelPdfDocument.PageHeight - 32;
        LabelPdfDocument.Text(content, 10, y, label.Sender);
        y -= 24;
        LabelPdfDocument.Text(content, 16, y, label.Recipient);
        y -= 20;
        foreach (var line in label.AddressLines.Take(AddressRows))
        {
            LabelPdfDocument.Text(content, 11, y, line);
            y -= 13;
        }

        y -= 14;
        LabelPdfDocument.Text(content, 12, y, texts.Order + " " + label.OrderNumber);
        y -= 15;
        LabelPdfDocument.Text(content, 10, y, texts.Wave + " " + (label.WaveNumber ?? "-"));
        y -= 26;
        LabelPdfDocument.Text(content, 20, y, string.Create(CultureInfo.InvariantCulture, $"{texts.Parcel} {label.ParcelNumber} / {label.ParcelCount}"));
        y -= 18;
        LabelPdfDocument.Text(content, 11, y, texts.Weight + " " + Weight(label.WeightKg) + " kg");
        LabelPdfDocument.Barcode(content, label.Sscc, BarTop, BarHeight);
        LabelPdfDocument.Text(content, 12, BarTop - BarHeight - 16, "(00) " + label.Sscc);
        if (label.Tracking is { Length: > 0 } tracking)
        {
            LabelPdfDocument.Text(content, 10, BarTop - BarHeight - 32, texts.Tracking + ": " + tracking);
        }

        return LabelPdfDocument.Write(content.ToString());
    }

    private static string Weight(decimal value) => value.ToString("0.000", CultureInfo.InvariantCulture);

    private static string Clean(string value) => value.Replace('^', ' ').Replace('~', ' ').Replace('\n', ' ').Replace('\r', ' ');
}

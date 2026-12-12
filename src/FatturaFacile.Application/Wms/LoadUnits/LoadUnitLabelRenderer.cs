// <copyright file="LoadUnitLabelRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using FatturaFacile.Application.Inventory.Barcodes;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Renders the pallet label of a load unit (Laravel "LoadUnitLabelRenderer"): a GS1-128 barcode of the SSCC (application identifier
/// 00) with the license plate, container, location and weight, as ZPL and as printable HTML.
/// </summary>
public static class LoadUnitLabelRenderer
{
    /// <summary>Renders the ZPL program.</summary>
    /// <param name="label">The data.</param>
    /// <param name="texts">The captions.</param>
    /// <returns>The program.</returns>
    public static string Zpl(LoadUnitLabelPayload label, LoadUnitLabelTexts texts)
    {
        ArgumentNullException.ThrowIfNull(label);
        ArgumentNullException.ThrowIfNull(texts);
        List<string> lines =
        [
            "^XA",
            "^CI28",
            "^PW812",
            "^LL1218",
            "^FO40,30^A0N,60,60^FD" + Field(label.Lpn) + "^FS",
            "^FO40,110^A0N,36,36^FD" + Field(texts.Container + ": " + label.ContainerType) + "^FS",
            "^FO40,160^A0N,36,36^FD" + Field(texts.Location + ": " + label.Bin) + "^FS",
            "^FO40,210^A0N,36,36^FD" + Field(texts.GrossWeight + ": " + Weight(label.GrossWeightKg) + " kg") + "^FS",
        ];
        var y = 270;
        foreach (var line in label.Items)
        {
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"^FO40,{y}^A0N,30,30^FD{Field(line)}^FS"));
            y += 40;
        }

        if (label.Seal.Length > 0)
        {
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"^FO40,{y}^A0N,30,30^FD{Field(texts.Seal + ": " + label.Seal)}^FS"));
        }

        lines.AddRange(
        [
            "^FO40,720^GB730,3,3^FS",
            "^BY3,3,220",
            "^FO70,760^BCN,220,N,N,N,N^FD>;>800" + label.Sscc + "^FS",
            "^FO70,1000^A0N,40,40^FD(00) " + label.Sscc + "^FS",
            "^XZ",
        ]);
        return string.Join('\n', lines);
    }

    /// <summary>Renders the printable page.</summary>
    /// <param name="label">The data.</param>
    /// <param name="texts">The captions.</param>
    /// <returns>The HTML.</returns>
    public static string Html(LoadUnitLabelPayload label, LoadUnitLabelTexts texts)
    {
        ArgumentNullException.ThrowIfNull(label);
        ArgumentNullException.ThrowIfNull(texts);
        var barcode = "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(Svg(label.Sscc)));
        var page = new StringBuilder("<html><head><meta charset=\"utf-8\"><style>@page{margin:6mm}body{font-family:Helvetica,Arial,sans-serif;font-size:11px}h1{font-size:24px;margin:6px 0}hr{border:0;border-top:2px solid #000}</style></head><body>");
        _ = page.Append("<h1>").Append(Encode(label.Lpn)).Append("</h1>")
            .Append("<div>").Append(Encode(texts.Container + ": " + label.ContainerType)).Append("</div>")
            .Append("<div>").Append(Encode(texts.Location + ": " + label.Bin)).Append("</div>")
            .Append("<div>").Append(Encode(texts.GrossWeight + ": " + Weight(label.GrossWeightKg) + " kg")).Append("</div>")
            .Append("<div>").AppendJoin("<br />", label.Items.Select(Encode)).Append("</div>");
        if (label.Seal.Length > 0)
        {
            _ = page.Append(CultureInfo.InvariantCulture, $"<div>{Encode(texts.Seal + ": " + label.Seal)}</div>");
        }

        return page.Append("<hr><img src=\"").Append(barcode).Append("\" style=\"width:100%;height:70px\" alt=\"SSCC\"><div style=\"text-align:center;font-size:14px\">(00) ")
            .Append(Encode(label.Sscc))
            .Append("</div></body></html>")
            .ToString();
    }

    /// <summary>Gets the barcode modules of an SSCC with its application identifier.</summary>
    /// <param name="sscc">The SSCC.</param>
    /// <returns>The modules, true is a bar.</returns>
    public static IReadOnlyList<bool> Modules(string sscc) => Code128Symbology.Encode("00" + sscc);

    /// <summary>Formats a weight with three decimals.</summary>
    /// <param name="value">The weight.</param>
    /// <returns>The text.</returns>
    public static string Weight(decimal value) => value.ToString("0.000", CultureInfo.InvariantCulture);

    private static string Encode(string value) => WebUtility.HtmlEncode(value);

    private static string Field(string value) => value.Replace('^', ' ').Replace('~', ' ').Replace('\n', ' ');

    private static string Svg(string sscc)
    {
        var modules = Modules(sscc);
        var svg = new StringBuilder();
        _ = svg.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{modules.Count * 2}\" height=\"110\">");
        for (var index = 0; index < modules.Count; index++)
        {
            if (modules[index])
            {
                _ = svg.Append(CultureInfo.InvariantCulture, $"<rect x=\"{index * 2}\" y=\"0\" width=\"2\" height=\"110\"/>");
            }
        }

        return svg.Append("</svg>").ToString();
    }
}

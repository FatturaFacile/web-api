// <copyright file="QrBillSvg.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Common.Models;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Draws the Swiss QR code alone, with the Swiss cross in its centre (the cross is 7/46 of the side).
/// </summary>
public static class QrBillSvg
{
    private const int Side = 460;

    /// <summary>
    /// Draws the code.
    /// </summary>
    /// <param name="modules">The modules of the code.</param>
    /// <returns>The SVG document.</returns>
    public static string Render(QrCodeMatrix modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        var svg = new StringBuilder();
        _ = svg.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{Side}\" height=\"{Side}\" viewBox=\"0 0 {Side} {Side}\">");
        _ = svg.Append(CultureInfo.InvariantCulture, $"<rect width=\"{Side}\" height=\"{Side}\" fill=\"#fff\"/><path fill=\"#000\" d=\"");
        var module = modules.Size == 0 ? 0m : (decimal)Side / modules.Size;
        for (var row = 0; row < modules.Size; row++)
        {
            for (var column = 0; column < modules.Size; column++)
            {
                if (modules.IsDark(row, column))
                {
                    _ = svg.Append(CultureInfo.InvariantCulture, $"M{column * module:0.###} {row * module:0.###}h{module:0.###}v{module:0.###}h-{module:0.###}z");
                }
            }
        }

        _ = svg.Append("\"/><g><rect x=\"191\" y=\"191\" width=\"78\" height=\"78\" fill=\"#fff\"/>")
            .Append("<rect x=\"195\" y=\"195\" width=\"70\" height=\"70\" fill=\"#000\"/>")
            .Append("<rect x=\"208.5\" y=\"223\" width=\"43\" height=\"14\" fill=\"#fff\"/>")
            .Append("<rect x=\"223\" y=\"208.5\" width=\"14\" height=\"43\" fill=\"#fff\"/></g></svg>");
        return svg.ToString();
    }
}

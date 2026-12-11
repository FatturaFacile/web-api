// <copyright file="LocationLabelZplWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Writes bin location labels as ZPL (the legacy "LocationTopologyService@zpl"): the location path in text, the bin barcode as
/// Code 128 and as a QR code.
/// </summary>
public static class LocationLabelZplWriter
{
    private const int DotsPerMillimetre = 8;

    /// <summary>
    /// Writes the labels.
    /// </summary>
    /// <param name="labels">The location path and the barcode of each bin.</param>
    /// <param name="widthMm">The width of a label in millimetres.</param>
    /// <param name="heightMm">The height of a label in millimetres.</param>
    /// <returns>The ZPL text, one label after the other.</returns>
    public static string Write(IReadOnlyList<(string Path, string Barcode)> labels, int widthMm, int heightMm)
    {
        ArgumentNullException.ThrowIfNull(labels);
        var width = widthMm * DotsPerMillimetre;
        var height = heightMm * DotsPerMillimetre;
        var builder = new StringBuilder();
        foreach (var (path, barcode) in labels)
        {
            var text = Clean(path.Replace("-", " > ", StringComparison.Ordinal));
            var code = Clean(barcode);
            _ = builder
                .Append("^XA\n")
                .Append("^PW").Append(width.ToString(CultureInfo.InvariantCulture)).Append('\n')
                .Append("^LL").Append(height.ToString(CultureInfo.InvariantCulture)).Append('\n')
                .Append("^CI28\n")
                .Append("^FO20,20^A0N,").Append(Math.Max(24, height / 6).ToString(CultureInfo.InvariantCulture)).Append(",0^FD").Append(text).Append("^FS\n")
                .Append("^FO20,").Append(((int)(height * 0.30)).ToString(CultureInfo.InvariantCulture)).Append("^BY2^BCN,").Append(((int)(height * 0.30)).ToString(CultureInfo.InvariantCulture)).Append(",Y,N,N^FD").Append(code).Append("^FS\n")
                .Append("^FO").Append((width - (int)(height * 0.45) - 20).ToString(CultureInfo.InvariantCulture)).Append(',').Append(((int)(height * 0.10)).ToString(CultureInfo.InvariantCulture))
                .Append("^BQN,2,").Append(Math.Max(3, height / 90).ToString(CultureInfo.InvariantCulture)).Append("^FDQA,").Append(code).Append("^FS\n")
                .Append("^XZ\n");
        }

        return builder.ToString();
    }

    private static string Clean(string value) =>
        value.Replace("^", string.Empty, StringComparison.Ordinal).Replace("~", string.Empty, StringComparison.Ordinal).Replace("\\", string.Empty, StringComparison.Ordinal);
}

// <copyright file="PackingWorkbenchRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The constants and the small rules of the packing workbench.
/// </summary>
public static class PackingWorkbenchRules
{
    /// <summary>The most units one cartonization proposal spreads (Laravel "wms_logistics.cartonization.max_units").</summary>
    public const int MaxCartonizedUnits = 3000;

    /// <summary>The share of the inner volume of a carton that goods can really fill, in percent.</summary>
    public const decimal FillFactorPercent = 85m;

    /// <summary>The most content lines of one parcel.</summary>
    public const int MaxParcelItems = 500;

    /// <summary>The most carton codes a proposal is restricted to.</summary>
    public const int MaxCartonCodes = 50;

    /// <summary>The greatest outer dimension of a parcel, in centimeters.</summary>
    public const decimal MaxDimension = 9999m;

    /// <summary>The greatest weight of a parcel, in kilograms.</summary>
    public const decimal MaxWeight = 99999m;

    /// <summary>The greatest quantity of a parcel line.</summary>
    public const decimal MaxQuantity = 999_999_999m;

    /// <summary>The longest barcode of a scan.</summary>
    public const int MaxBarcodeLength = 255;

    /// <summary>The GS1 extension digit of the SSCC of a parcel.</summary>
    public const int SsccExtensionDigit = 0;

    /// <summary>Gets the order statuses of a wave that can be packed.</summary>
    public static IReadOnlyList<string> PackableOrders { get; } =
    [
        WmsPickingWaveOrderStatuses.Picked,
        WmsPickingWaveOrderStatuses.Staged,
        WmsPickingWaveOrderStatuses.ShortPicked,
    ];

    /// <summary>Gets the formats of the document the packing list is asked in.</summary>
    public static IReadOnlyList<string> ListFormats { get; } = ["json", "html", "pdf"];

    /// <summary>Gets the formats of a parcel label asked at the label route.</summary>
    public static IReadOnlyList<string> LabelFormats { get; } = ["zpl", "pdf"];

    /// <summary>Gets the formats of a label asked at a closure.</summary>
    public static IReadOnlyList<string> ClosureFormats { get; } = ["ZPL", "PDF", "zpl", "pdf"];

    /// <summary>Normalizes the format of a label asked at a closure.</summary>
    /// <param name="format">The format asked, null for the default.</param>
    /// <returns>"PDF" or "ZPL".</returns>
    public static string NormalizeLabelFormat(string? format) =>
        string.Equals(format, "pdf", StringComparison.OrdinalIgnoreCase) ? "PDF" : "ZPL";

    /// <summary>Reads the lines of a shipping address: a JSON object of values, or free text with one line per row.</summary>
    /// <param name="address">The address as stored on the order.</param>
    /// <returns>The non-empty lines.</returns>
    [SuppressMessage("Reliability", "IDISP004:Don't ignore created IDisposable", Justification = "The foreach statement disposes the enumerator.")]
    public static IReadOnlyList<string> AddressLines(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return [];
        }

        var lines = new List<string>();
        try
        {
            using var document = JsonDocument.Parse(address);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in root.EnumerateObject())
                {
                    lines.Add(Scalar(property.Value));
                }
            }
            else if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in root.EnumerateArray())
                {
                    lines.Add(Scalar(element));
                }
            }
            else
            {
                lines.AddRange(Text(address));
            }
        }
        catch (JsonException)
        {
            lines.AddRange(Text(address));
        }

        return [.. lines.Select(l => l.Trim()).Where(l => l.Length > 0)];
    }

    /// <summary>Formats a quantity or a weight for a document.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value without trailing zeros.</returns>
    public static string Number(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    private static string[] Text(string address) => address.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);

    private static string Scalar(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString() ?? string.Empty,
        JsonValueKind.Number => value.GetRawText(),
        JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array => string.Empty,
        JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null => string.Empty,
        _ => string.Empty,
    };
}

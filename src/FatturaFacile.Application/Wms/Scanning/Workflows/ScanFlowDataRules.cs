// <copyright file="ScanFlowDataRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// The format rules of the data of a step.
/// </summary>
public static class ScanFlowDataRules
{
    /// <summary>Collects the failures of the data.</summary>
    /// <param name="data">The data.</param>
    /// <returns>Field and message pairs.</returns>
    public static IEnumerable<(string Field, string Message)> Check(ScanFlowData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return CheckCore(data);
    }

    private static IEnumerable<(string Field, string Message)> CheckCore(ScanFlowData data)
    {
        (string Field, string? Value, int Max)[] texts =
        [
            ("scan", data.Scan, 1000), ("step", data.Step, 30), ("device_uid", data.DeviceUid, 80), ("bin_code", data.BinCode, 120),
            ("source_bin_code", data.SourceBinCode, 120), ("destination_bin_code", data.DestinationBinCode, 120), ("seal_number", data.SealNumber, 60),
            ("lot_number", data.LotNumber, 60), ("serial_number", data.SerialNumber, 60), ("delivery_note_ref", data.DeliveryNoteRef, 80),
        ];
        foreach (var (field, value, max) in texts)
        {
            if (value?.Length > max)
            {
                yield return (field, $"The {field} field must not be greater than {max.ToString(System.Globalization.CultureInfo.InvariantCulture)} characters.");
            }
        }

        (string Field, decimal? Value)[] numbers = [("quantity", data.Quantity), ("scanned_quantity", data.ScannedQuantity), ("damaged_qty", data.DamagedQty)];
        foreach (var (field, value) in numbers)
        {
            if (value < 0m)
            {
                yield return (field, $"The {field} field must be at least 0.");
            }
        }

        if (data.GrossWeightKg <= 0m)
        {
            yield return ("gross_weight_kg", "The gross_weight_kg field must be greater than 0.");
        }

        (string Field, string? Value, IReadOnlyList<string> Allowed)[] choices =
        [
            ("container_type", data.ContainerType, WmsContainerTypes.All), ("action", data.Action, ["open", "pack", "seal"]),
            ("short_reason", data.ShortReason, ["out_of_stock", "damaged", "missing_location", "other"]), ("mode", data.Mode, ["add", "set"]),
            ("leg", data.Leg, ["move", "ship", "receive"]),
        ];
        foreach (var (field, value, allowed) in choices)
        {
            if (value is not null && !allowed.Contains(value, StringComparer.Ordinal))
            {
                yield return (field, $"The selected {field} is invalid.");
            }
        }

        if (data.Scans is { } scans && (scans.Count == 0 || scans.Count > 2000 || scans.Any(s => string.IsNullOrWhiteSpace(s.Scan) || s.Scan.Length > 1000 || s.Quantity < 0m)))
        {
            yield return ("scans", "The scans field must list between 1 and 2000 scans of up to 1000 characters with non negative quantities.");
        }

        if (data.Lines is { } lines && (lines.Count > 500 || lines.Any(l => l.StockItemId is null || l.Quantity < 0m || l.DamagedQty < 0m)))
        {
            yield return ("lines", "The lines field must list up to 500 lines with an item and non negative quantities.");
        }
    }
}

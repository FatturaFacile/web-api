// <copyright file="InventoryCountLineMap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Maps a count line to its JSON object (the legacy "InventoryCountLineResource"). A blind line never carries the system quantity,
/// the unit cost or the variance; the first count of a recounted line is shown only when the policy reveals it.
/// </summary>
public static class InventoryCountLineMap
{
    /// <summary>
    /// Maps a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="reveal">Whether the theoretical figures (system quantity, cost, variance) are shown.</param>
    /// <param name="revealFirstCount">Whether the first count of a recounted line is shown.</param>
    /// <returns>The JSON object, with the keys in the order of the legacy resource.</returns>
    public static IReadOnlyDictionary<string, object?> From(InventoryCountLine line, bool reveal, bool revealFirstCount)
    {
        ArgumentNullException.ThrowIfNull(line);
        var counted = line.CountedQuantity is not null;
        var data = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["id"] = line.Id,
            ["inventory_count_session_id"] = line.InventoryCountSessionId,
            ["warehouse_bin_id"] = line.WarehouseBinId,
            ["stock_item_id"] = line.StockItemId,
            ["lot_id"] = line.LotId,
            ["counted_quantity"] = Four(line.CountedQuantity),
            ["is_counted"] = counted,
            ["recount_required"] = line.RecountRequired,
            ["recount_round"] = line.RecountCount,
            ["recount_reason"] = line.RecountReason,
            ["notes"] = line.CountNotes,
            ["counted_by_user_id"] = line.CountedByUserId,
            ["counted_at"] = line.CountedAt,
        };
        if (revealFirstCount)
        {
            data["first_counted_quantity"] = Four(line.FirstCountedQuantity);
        }

        if (!reveal)
        {
            return data;
        }

        data["system_quantity"] = Four(line.SystemQuantity);
        data["unit_cost"] = line.UnitCost.ToString("0.000000", CultureInfo.InvariantCulture);
        data["system_value"] = Two(line.SystemValue);
        data["first_counted_quantity"] = Four(line.FirstCountedQuantity);
        data["final_quantity"] = Four(line.CountedQuantity);
        data["variance_quantity"] = counted ? Four(line.DiscrepancyQuantity) : null;
        data["variance_value"] = counted ? Two(line.DiscrepancyValuation) : null;
        data["variance_percentage"] = line.VariancePercentage is { } percentage ? Two(percentage) : null;
        data["variance_percentage_undefined"] = counted && line.VariancePercentage is null && line.SystemQuantity == 0m;
        return data;
    }

    private static string? Four(decimal? value) => value?.ToString("0.0000", CultureInfo.InvariantCulture);

    private static string Four(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}

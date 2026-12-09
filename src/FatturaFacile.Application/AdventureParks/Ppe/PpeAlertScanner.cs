// <copyright file="PpeAlertScanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Finds the lifespan and inspection deadlines of the register that have passed or are near on a day. Decommissioned items raise
/// no alert.
/// </summary>
public static class PpeAlertScanner
{
    /// <summary>Scans the register.</summary>
    /// <param name="assets">The items.</param>
    /// <param name="today">The day the deadlines are measured from.</param>
    /// <returns>The alerts by serial code and their totals.</returns>
    public static (IReadOnlyList<PpeAlertDto> Items, PpeAlertCountsDto Counts) Scan(IEnumerable<PpeAsset> assets, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(assets);
        var items = new List<PpeAlertDto>();
        foreach (var asset in assets.Where(a => !string.Equals(a.Status, PpeStatuses.Decommissioned, StringComparison.Ordinal)).OrderBy(a => a.SerialCode, StringComparer.Ordinal))
        {
            Add(items, asset, asset.ManufacturerMaxLifespanDate, today, PpeAlertTypes.LifespanExpired, PpeAlertTypes.LifespanExpiring);
            if (asset.NextInspectionDueDate is { } due)
            {
                Add(items, asset, due, today, PpeAlertTypes.InspectionOverdue, PpeAlertTypes.InspectionDueSoon);
            }
        }

        var counts = new PpeAlertCountsDto(
            Count(items, PpeAlertTypes.LifespanExpiring),
            Count(items, PpeAlertTypes.LifespanExpired),
            Count(items, PpeAlertTypes.InspectionDueSoon),
            Count(items, PpeAlertTypes.InspectionOverdue));
        return (items, counts);
    }

    private static int Count(List<PpeAlertDto> items, string type) => items.Count(i => string.Equals(i.Type, type, StringComparison.Ordinal));

    private static void Add(List<PpeAlertDto> items, PpeAsset asset, DateOnly deadline, DateOnly today, string passed, string near)
    {
        var days = deadline.DayNumber - today.DayNumber;
        if (days <= AdventureParksDefaults.AlertDays)
        {
            items.Add(new PpeAlertDto(days < 0 ? passed : near, asset.Id, asset.SerialCode, asset.Category, deadline, days));
        }
    }
}

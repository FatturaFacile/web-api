// <copyright file="LoadUnitPlacementGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Whether a bin can take a load unit (Laravel "LoadUnitPlacementGuard"): same warehouse, not locked, hazmat permission, number of
/// handling units, weight and footprint.
/// </summary>
/// <param name="directory">The bin directory.</param>
/// <param name="units">The units.</param>
public sealed class LoadUnitPlacementGuard(WmsBinDirectory directory, IRepository<LoadUnit> units)
{
    /// <summary>Gives the first reason a bin cannot take a unit, null when it can.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="grossWeightKg">The gross weight of the unit.</param>
    /// <param name="bin">The bin.</param>
    /// <param name="storedWeightKg">The weight the bin already holds.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reason key, or null.</returns>
    public Task<string?> RejectionAsync(LoadUnit unit, decimal grossWeightKg, WarehouseBin bin, decimal storedWeightKg, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(bin);
        return RejectionCoreAsync(unit, grossWeightKg, bin, storedWeightKg, cancellationToken);
    }

    private static bool TooLarge(LoadUnit unit, WarehouseBin bin) =>
        bin is { LengthCm: { } binLength, WidthCm: { } binWidth }
        && unit is { LengthCm: { } length, WidthCm: { } width }
        && (Math.Min(length, width) > Math.Min(binLength, binWidth) || Math.Max(length, width) > Math.Max(binLength, binWidth));

    private static string? Footprint(LoadUnit unit, WarehouseBin bin)
    {
        var tooHigh = bin.HeightCm is { } binHeight && unit.HeightCm is { } height && height > binHeight;
        var vertical = tooHigh ? "bin_height_exceeded" : null;
        return TooLarge(unit, bin) ? "bin_footprint_exceeded" : vertical;
    }

    private async Task<string?> RejectionCoreAsync(LoadUnit unit, decimal grossWeightKg, WarehouseBin bin, decimal storedWeightKg, CancellationToken cancellationToken)
    {
        var placement = await directory.FindAsync(bin.Id, cancellationToken).ConfigureAwait(false);
        if (placement is null || placement.WarehouseId != unit.WarehouseId)
        {
            return "bin_other_warehouse";
        }

        if (bin.IsLocked)
        {
            return "bin_locked";
        }

        if (unit.IsHazmat && !bin.IsHazmatAllowed)
        {
            return "bin_hazmat_forbidden";
        }

        if (bin.MaxHandlingUnits is { } max)
        {
            var binId = bin.Id;
            var unitId = unit.Id;
            var terminal = WmsLoadUnitStatuses.Terminal.ToArray();
            var present = await units.CountAsync(u => u.BinId == binId && u.ParentLoadUnitId == null && u.Id != unitId && !terminal.Contains(u.Status), cancellationToken).ConfigureAwait(false);
            if (present + 1 > max)
            {
                return "bin_units_full";
            }
        }

        return bin.MaxWeightKg is { } limit && storedWeightKg + grossWeightKg > limit ? "bin_weight_exceeded" : Footprint(unit, bin);
    }
}

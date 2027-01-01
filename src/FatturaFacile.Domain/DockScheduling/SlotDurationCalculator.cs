// <copyright file="SlotDurationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>Computes the length of a slot from the cargo and the rules of the dock.</summary>
public static class SlotDurationCalculator
{
    /// <summary>Calculate.</summary>
    /// <param name="pallets">The pallets.</param>
    /// <param name="parcels">The parcels.</param>
    /// <param name="rules">The rules.</param>
    /// <param name="hourlyCapacityPallets">The hourly capacity pallets.</param>
    /// <returns>The result.</returns>
    public static SlotEstimate Calculate(int pallets, int parcels, DockSlotRules? rules, int? hourlyCapacityPallets)
    {
        var effective = (rules ?? DockSlotRules.Default).WithDefaults();
        var basis = effective.BaseMinutes!.Value;
        var palletMinutes = Math.Max(0, pallets) * effective.MinutesPerPallet!.Value;
        var parcelMinutes = Math.Max(0, parcels) * effective.MinutesPerParcel!.Value;
        var grid = Math.Max(1, effective.GridMinutes!.Value);
        var floor = hourlyCapacityPallets is > 0 ? (int)Math.Ceiling(Math.Max(0, pallets) * 60m / hourlyCapacityPallets.Value) : 0;
        var minimum = (decimal)effective.MinSlotMinutes!.Value;
        var raw = Math.Max(Math.Max(basis + palletMinutes + parcelMinutes, floor), minimum);
        raw = Math.Min(raw, Math.Max(effective.MaxSlotMinutes!.Value, minimum));
        var rounded = (int)(Math.Ceiling(raw / grid) * grid);
        return new SlotEstimate(rounded, basis, palletMinutes, parcelMinutes, floor, rounded != raw, grid);
    }
}

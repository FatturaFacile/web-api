// <copyright file="DockUnit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A WMS dock door together with its scheduling attributes.</summary>
/// <param name="Door">The door.</param>
/// <param name="Profile">The profile.</param>
public sealed record DockUnit(DockDoor Door, DockSchedulingDock? Profile)
{
    /// <summary>Gets the name.</summary>
    public string Name => Door.Name ?? Door.Code;

    /// <summary>Gets the dock type.</summary>
    public string DockType => Profile?.DockType ?? DockStatuses.HydraulicRamp;

    /// <summary>Gets the equipment.</summary>
    public IReadOnlyList<string> Equipment => DockTime.ReadList(Profile?.RequiredEquipment);

    /// <summary>Gets the hours.</summary>
    public DockOperatingHours Hours => DockTime.Read<DockOperatingHours>(Profile?.OperatingHours) ?? DockOperatingHours.Default;

    /// <summary>Gets the rules.</summary>
    public DockSlotRules Rules => (DockTime.Read<DockSlotRules>(Profile?.SlotRules) ?? DockSlotRules.Default).WithDefaults();

    /// <summary>Gets the buffer minutes.</summary>
    public int BufferMinutes => Math.Max(0, Hours.BufferMinutes ?? DockOperatingHours.Default.BufferMinutes ?? 0);

    /// <summary>Estimates the slot duration of a cargo at this dock.</summary>
    /// <param name="pallets">The pallets.</param>
    /// <param name="parcels">The parcels.</param>
    /// <returns>The result.</returns>
    public SlotEstimate Estimate(int pallets, int parcels) => SlotDurationCalculator.Calculate(pallets, parcels, Rules, Profile?.HourlyCapacityPallets);

    /// <summary>Tells whether the dock can take a cargo with these needs.</summary>
    /// <param name="coldChain">The cold chain.</param>
    /// <param name="equipment">The equipment.</param>
    /// <returns>The result.</returns>
    public bool Takes(bool coldChain, IReadOnlyList<string> equipment) =>
        Door.IsActive
        && (!coldChain || string.Equals(DockType, DockStatuses.ColdStorage, StringComparison.Ordinal))
        && !equipment.Except(Equipment, StringComparer.Ordinal).Any();
}

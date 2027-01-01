// <copyright file="DockSlotRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The rules that turn a cargo into a slot length.</summary>
public sealed record DockSlotRules
{
    /// <summary>Gets the default.</summary>
    public static DockSlotRules Default { get; } = new() { BaseMinutes = 15, MinutesPerPallet = 2, MinutesPerParcel = 0.5m, MinSlotMinutes = 15, MaxSlotMinutes = 240, GridMinutes = 15 };

    /// <summary>Gets the base minutes.</summary>
    public decimal? BaseMinutes { get; init; }

    /// <summary>Gets the minutes per pallet.</summary>
    public decimal? MinutesPerPallet { get; init; }

    /// <summary>Gets the minutes per parcel.</summary>
    public decimal? MinutesPerParcel { get; init; }

    /// <summary>Gets the min slot minutes.</summary>
    public int? MinSlotMinutes { get; init; }

    /// <summary>Gets the max slot minutes.</summary>
    public int? MaxSlotMinutes { get; init; }

    /// <summary>Gets the grid minutes.</summary>
    public int? GridMinutes { get; init; }

    /// <summary>With defaults.</summary>
    /// <returns>The result.</returns>
    public DockSlotRules WithDefaults() => new()
    {
        BaseMinutes = BaseMinutes ?? Default.BaseMinutes,
        MinutesPerPallet = MinutesPerPallet ?? Default.MinutesPerPallet,
        MinutesPerParcel = MinutesPerParcel ?? Default.MinutesPerParcel,
        MinSlotMinutes = MinSlotMinutes ?? Default.MinSlotMinutes,
        MaxSlotMinutes = MaxSlotMinutes ?? Default.MaxSlotMinutes,
        GridMinutes = GridMinutes ?? Default.GridMinutes,
    };
}

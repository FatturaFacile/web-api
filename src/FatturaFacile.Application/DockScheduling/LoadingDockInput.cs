// <copyright file="LoadingDockInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The fields of a loading dock.</summary>
public sealed record LoadingDockInput
{
    /// <summary>Gets the warehouse id.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the dock type.</summary>
    public string? DockType { get; init; }

    /// <summary>Gets the hourly capacity pallets.</summary>
    public int? HourlyCapacityPallets { get; init; }

    /// <summary>Gets the max vehicle length m.</summary>
    public decimal? MaxVehicleLengthM { get; init; }

    /// <summary>Gets the required equipment.</summary>
    public IReadOnlyList<string>? RequiredEquipment { get; init; }

    /// <summary>Gets the operating hours.</summary>
    public DockOperatingHours? OperatingHours { get; init; }

    /// <summary>Gets the slot calculation rules.</summary>
    public DockSlotRules? SlotCalculationRules { get; init; }

    /// <summary>Gets a value indicating whether is active.</summary>
    public bool? IsActive { get; init; }
}

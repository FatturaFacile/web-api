// <copyright file="LoadingDockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A loading dock.</summary>
/// <param name="Id">The id.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="WarehouseName">The warehouse name.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DockType">The dock type.</param>
/// <param name="HourlyCapacityPallets">The hourly capacity pallets.</param>
/// <param name="MaxVehicleLengthM">The max vehicle length m.</param>
/// <param name="RequiredEquipment">The required equipment.</param>
/// <param name="OperatingHours">The operating hours.</param>
/// <param name="SlotCalculationRules">The slot calculation rules.</param>
/// <param name="IsActive">The is active.</param>
public sealed record LoadingDockDto(
    Guid Id,
    Guid WarehouseId,
    string? WarehouseName,
    string Code,
    string Name,
    string DockType,
    int? HourlyCapacityPallets,
    decimal? MaxVehicleLengthM,
    IReadOnlyList<string> RequiredEquipment,
    DockOperatingHours OperatingHours,
    DockSlotRules SlotCalculationRules,
    bool IsActive);

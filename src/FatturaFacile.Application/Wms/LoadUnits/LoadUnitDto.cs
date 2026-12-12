// <copyright file="LoadUnitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// A pallet, carton or other container with its rolled-up weights (Laravel "LoadUnitResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="BinId">The bin the unit stands in.</param>
/// <param name="ParentLoadUnitId">The unit this one is nested in.</param>
/// <param name="Lpn">The license plate number.</param>
/// <param name="Sscc">The SSCC-18.</param>
/// <param name="ContainerType">The container type.</param>
/// <param name="Status">The status.</param>
/// <param name="TareWeightKg">The weight of the empty container.</param>
/// <param name="MaxWeightKg">The most the loaded unit may weigh.</param>
/// <param name="LengthCm">The length.</param>
/// <param name="WidthCm">The width.</param>
/// <param name="HeightCm">The height.</param>
/// <param name="SealNumber">The seal number.</param>
/// <param name="IsHazmat">Whether the unit holds hazardous goods.</param>
/// <param name="Notes">The notes.</param>
/// <param name="SealedAt">When the unit was sealed.</param>
/// <param name="ShippedAt">When the unit was shipped.</param>
/// <param name="Bin">The bin summary.</param>
/// <param name="Warehouse">The warehouse summary.</param>
/// <param name="Metrics">The weights and volume of the unit with the units nested in it.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
public sealed record LoadUnitDto(
    Guid Id,
    Guid WarehouseId,
    Guid? BinId,
    Guid? ParentLoadUnitId,
    string Lpn,
    string? Sscc,
    string ContainerType,
    string Status,
    decimal TareWeightKg,
    decimal? MaxWeightKg,
    decimal? LengthCm,
    decimal? WidthCm,
    decimal? HeightCm,
    string? SealNumber,
    bool IsHazmat,
    string? Notes,
    DateTime? SealedAt,
    DateTime? ShippedAt,
    LoadUnitBinDto? Bin,
    WmsRefDto? Warehouse,
    LoadUnitMetricsDto Metrics,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

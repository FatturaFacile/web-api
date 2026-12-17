// <copyright file="PlantAssetHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.AssetManagement.Meters;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>The maintenance history of an asset.</summary>
public sealed record PlantAssetHistoryDto
{
    /// <summary>Gets the asset.</summary>
    public PlantAssetDto Asset { get; init; } = new();

    /// <summary>Gets the plans.</summary>
    public IReadOnlyList<QmcMaintenancePlanDto> Plans { get; init; } = [];

    /// <summary>Gets the latest work orders.</summary>
    public IReadOnlyList<QmcWorkOrderDto> WorkOrders { get; init; } = [];

    /// <summary>Gets the latest meter readings.</summary>
    public IReadOnlyList<AssetMeterReadingDto> MeterReadings { get; init; } = [];

    /// <summary>Gets the latest condition readings.</summary>
    public IReadOnlyList<ConditionReadingDto> ConditionReadings { get; init; } = [];

    /// <summary>Gets the reliability summary.</summary>
    public MaintenanceSummaryDto? Summary { get; init; }
}

// <copyright file="EnterpriseOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Dashboard;

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// The command center overview of a warehouse (Laravel "EnterpriseOverviewService::summary").
/// </summary>
/// <param name="Warehouse">The warehouse; null when the company has none.</param>
/// <param name="Space">The use of the space; null without a warehouse.</param>
/// <param name="LoadUnits">The load units per status.</param>
/// <param name="OpenTasks">The open WMS tasks per type.</param>
/// <param name="Shipments">The WMS shipments per status.</param>
/// <param name="StagedUnits">The top level load units staged for loading.</param>
/// <param name="Cutoffs">The cutoffs of the carrier services.</param>
/// <param name="DispatchTrend">The shipments dispatched per day, oldest first.</param>
public sealed record EnterpriseOverviewDto(
    WmsRefDto? Warehouse,
    OverviewSpaceDto? Space,
    LoadUnitCountsDto LoadUnits,
    TaskCountsDto OpenTasks,
    ShipmentCountsDto Shipments,
    int StagedUnits,
    IReadOnlyList<OverviewCutoffDto> Cutoffs,
    IReadOnlyList<OverviewTrendDto> DispatchTrend);

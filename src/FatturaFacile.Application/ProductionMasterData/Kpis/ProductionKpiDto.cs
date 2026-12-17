// <copyright file="ProductionKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>The production KPIs of a window.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Orders">The orders.</param>
/// <param name="Quality">The quantities.</param>
/// <param name="WorkCenters">The work centers.</param>
/// <param name="Variances">The variances.</param>
public sealed record ProductionKpiDto(
    DateOnly From,
    DateOnly To,
    KpiOrdersDto Orders,
    KpiQualityDto Quality,
    IReadOnlyList<KpiWorkCenterDto> WorkCenters,
    KpiVariancesDto Variances);

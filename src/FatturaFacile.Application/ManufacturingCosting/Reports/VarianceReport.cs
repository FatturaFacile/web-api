// <copyright file="VarianceReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The production variance analysis.</summary>
/// <param name="Filters">The filters applied.</param>
/// <param name="Kpis">The key figures.</param>
/// <param name="Pareto">The rankings.</param>
/// <param name="Waterfall">The waterfall.</param>
/// <param name="Orders">The orders.</param>
/// <param name="WipSchedule">The WIP schedule.</param>
public sealed record VarianceReport(
    CostingReportFilter Filters,
    CostingKpis Kpis,
    VarianceParetos Pareto,
    IReadOnlyList<Orders.WaterfallStep> Waterfall,
    IReadOnlyList<VarianceOrderRow> Orders,
    WipSchedule WipSchedule);

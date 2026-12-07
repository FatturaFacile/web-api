// <copyright file="DimensionReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The income statement by analysis dimension (Laravel "LedgerReportService::dimensionAnalysis").
/// </summary>
/// <param name="Dimension">The dimension: cost_center, profit_center or project.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Rows">One row per value of the dimension that has postings, by revenue (highest first).</param>
/// <param name="Totals">The totals.</param>
public sealed record DimensionReportDto(string Dimension, string Currency, string From, string To, IReadOnlyList<DimensionReportRowDto> Rows, DimensionReportTotalsDto Totals);

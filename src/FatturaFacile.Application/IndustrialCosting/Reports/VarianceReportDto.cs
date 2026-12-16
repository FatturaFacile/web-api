// <copyright file="VarianceReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>The standard versus actual dashboard of a run.</summary>
/// <param name="RunId">The run.</param>
/// <param name="PeriodYear">The year.</param>
/// <param name="PeriodMonth">The month.</param>
/// <param name="AccountingStandard">The standard.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Centers">The production centers.</param>
public sealed record VarianceReportDto(
    Guid RunId, int PeriodYear, int PeriodMonth, string AccountingStandard, VarianceTotalsDto Totals, IReadOnlyList<CenterVarianceDto> Centers);

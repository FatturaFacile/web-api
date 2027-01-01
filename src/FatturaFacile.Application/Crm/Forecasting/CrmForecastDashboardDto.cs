// <copyright file="CrmForecastDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>The forecast of a year, quarter or month.</summary>
/// <param name="Granularity">"month" or "quarter".</param>
/// <param name="Year">The year.</param>
/// <param name="Period">The days covered.</param>
/// <param name="Buckets">The figures per period.</param>
/// <param name="Totals">The figures of the whole range.</param>
/// <param name="Reps">The figures per representative.</param>
public sealed record CrmForecastDashboardDto(
    string Granularity,
    int Year,
    CrmForecastPeriodDto Period,
    IReadOnlyList<CrmForecastFiguresDto> Buckets,
    CrmForecastTotalsDto Totals,
    IReadOnlyList<CrmForecastRepDto> Reps);

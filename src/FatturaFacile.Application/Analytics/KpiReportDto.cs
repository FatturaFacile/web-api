// <copyright file="KpiReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>Indicators of a period.</summary>
/// <param name="Period">The period.</param>
/// <param name="ComparisonPeriod">The period compared with.</param>
/// <param name="Kpis">The indicators.</param>
public sealed record KpiReportDto(PeriodDto Period, PeriodDto? ComparisonPeriod, IReadOnlyList<KpiEntryDto> Kpis);

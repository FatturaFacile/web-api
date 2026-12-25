// <copyright file="RevenueComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>Monthly net revenue against the year before.</summary>
/// <param name="Year">The year.</param>
/// <param name="PreviousYear">The year before.</param>
/// <param name="Months">The twelve months.</param>
/// <param name="Totals">The sums.</param>
public sealed record RevenueComparisonDto(int Year, int PreviousYear, IReadOnlyList<RevenueMonthDto> Months, RevenueTotalsDto Totals);

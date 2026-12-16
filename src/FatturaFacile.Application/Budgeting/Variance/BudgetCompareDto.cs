// <copyright file="BudgetCompareDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The comparison of two versions.</summary>
/// <param name="BaseVersionId">The base.</param>
/// <param name="ScenarioVersionId">The other version.</param>
/// <param name="ThroughPeriod">The last period summed.</param>
/// <param name="GroupBy">The grouping.</param>
/// <param name="Rows">The rows.</param>
/// <param name="Totals">The totals.</param>
public sealed record BudgetCompareDto(
    Guid BaseVersionId,
    Guid ScenarioVersionId,
    int ThroughPeriod,
    string GroupBy,
    IReadOnlyList<BudgetCompareRowDto> Rows,
    BudgetCompareTotalsDto Totals);

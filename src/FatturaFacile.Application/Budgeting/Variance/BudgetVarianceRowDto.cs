// <copyright file="BudgetVarianceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Budget against actual of one group.</summary>
/// <param name="Key">The account, cost center, project or period.</param>
/// <param name="Code">The code of the group.</param>
/// <param name="Label">The name of the group.</param>
/// <param name="Budget">The budget.</param>
/// <param name="Actual">The actual.</param>
/// <param name="Variance">Actual minus budget.</param>
/// <param name="VariancePercent">The variance on the budget; null when the budget is zero.</param>
/// <param name="IsFavorable">Whether the variance is favourable.</param>
/// <param name="TrafficLight">"green", "amber" or "red".</param>
/// <param name="Status">"over", "under" or "on_budget".</param>
public sealed record BudgetVarianceRowDto(
    string Key,
    string? Code,
    string Label,
    string Budget,
    string Actual,
    string Variance,
    string? VariancePercent,
    bool IsFavorable,
    string TrafficLight,
    string Status);

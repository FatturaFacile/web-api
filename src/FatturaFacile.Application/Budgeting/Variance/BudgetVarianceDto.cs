// <copyright file="BudgetVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Budget versus actual of a version.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="ThroughPeriod">The last period summed.</param>
/// <param name="GroupBy">The grouping.</param>
/// <param name="Thresholds">The thresholds.</param>
/// <param name="Rows">The rows.</param>
/// <param name="Totals">The totals.</param>
public sealed record BudgetVarianceDto(
    Guid VersionId,
    int ThroughPeriod,
    string GroupBy,
    BudgetThresholdsDto Thresholds,
    IReadOnlyList<BudgetVarianceRowDto> Rows,
    BudgetVarianceTotalsDto Totals);

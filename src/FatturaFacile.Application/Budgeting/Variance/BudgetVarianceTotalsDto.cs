// <copyright file="BudgetVarianceTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The totals of a variance report; adverse and favorable are summed only by account.</summary>
/// <param name="Budget">The budget.</param>
/// <param name="Actual">The actual.</param>
/// <param name="Variance">Actual minus budget.</param>
/// <param name="VariancePercent">The variance on the budget.</param>
/// <param name="Adverse">The sum of the adverse variances.</param>
/// <param name="Favorable">The sum of the favourable variances.</param>
public sealed record BudgetVarianceTotalsDto(string Budget, string Actual, string Variance, string? VariancePercent, string Adverse, string Favorable);

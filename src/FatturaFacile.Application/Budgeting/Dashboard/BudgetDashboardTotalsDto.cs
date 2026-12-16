// <copyright file="BudgetDashboardTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>Budget against actual so far.</summary>
/// <param name="AnnualBudget">The budget of the whole year.</param>
/// <param name="Budget">The budget to date.</param>
/// <param name="Actual">The actual to date.</param>
/// <param name="Variance">Actual minus budget.</param>
/// <param name="VariancePercent">The variance on the budget.</param>
/// <param name="ConsumptionPercent">The actual on the annual budget.</param>
public sealed record BudgetDashboardTotalsDto(string AnnualBudget, string Budget, string Actual, string Variance, string? VariancePercent, string ConsumptionPercent);

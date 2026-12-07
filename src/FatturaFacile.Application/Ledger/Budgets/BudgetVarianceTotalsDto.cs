// <copyright file="BudgetVarianceTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The totals of a variance report.
/// </summary>
/// <param name="Budget">The budgeted amount with four decimals.</param>
/// <param name="Actual">The posted amount with four decimals.</param>
/// <param name="Variance">The actual less the budget, with four decimals.</param>
public sealed record BudgetVarianceTotalsDto(string Budget, string Actual, string Variance);

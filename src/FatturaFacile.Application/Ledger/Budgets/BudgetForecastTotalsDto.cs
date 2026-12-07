// <copyright file="BudgetForecastTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The totals of a rolling forecast.
/// </summary>
/// <param name="ActualToDate">The posted amount of the periods that are over, with four decimals.</param>
/// <param name="ForecastRemaining">The forecast of the periods to come, with four decimals.</param>
/// <param name="FullYearForecast">The actual to date plus the forecast, with four decimals.</param>
/// <param name="AnnualBudget">The budget of the whole year, with four decimals.</param>
/// <param name="Variance">The full-year forecast less the annual budget, with four decimals.</param>
public sealed record BudgetForecastTotalsDto(string ActualToDate, string ForecastRemaining, string FullYearForecast, string AnnualBudget, string Variance);

// <copyright file="BudgetForecastRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The rolling forecast of one account.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="ActualToDate">The posted amount of the periods that are over, with four decimals.</param>
/// <param name="ForecastRemaining">The forecast of the periods to come, with four decimals.</param>
/// <param name="FullYearForecast">The actual to date plus the forecast, with four decimals.</param>
/// <param name="AnnualBudget">The budget of the whole year, with four decimals.</param>
/// <param name="Variance">The full-year forecast less the annual budget, with four decimals.</param>
/// <param name="Periods">The twelve periods.</param>
public sealed record BudgetForecastRowDto(
    Guid AccountId,
    string AccountCode,
    string AccountName,
    string AccountType,
    string ActualToDate,
    string ForecastRemaining,
    string FullYearForecast,
    string AnnualBudget,
    string Variance,
    IReadOnlyList<BudgetForecastPeriodDto> Periods);

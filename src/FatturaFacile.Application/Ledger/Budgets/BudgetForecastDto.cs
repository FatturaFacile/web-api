// <copyright file="BudgetForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The rolling forecast of a budget (Laravel "LedgerBudgetService::rollingForecast"): the actual postings of the periods that are over
/// and a forecast of the periods to come.
/// </summary>
/// <param name="BudgetId">The budget.</param>
/// <param name="Name">The name of the budget.</param>
/// <param name="Version">The version of the budget.</param>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="Method">The forecast method: budget or run_rate.</param>
/// <param name="AsOfPeriod">The last period that is over, from 0 to 12.</param>
/// <param name="Rows">One row per account, by account code.</param>
/// <param name="Totals">The totals.</param>
public sealed record BudgetForecastDto(
    Guid BudgetId,
    string Name,
    int Version,
    Guid FiscalYearId,
    string Method,
    int AsOfPeriod,
    IReadOnlyList<BudgetForecastRowDto> Rows,
    BudgetForecastTotalsDto Totals);

// <copyright file="GetLedgerBudgetRollingForecastQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Forecasts the year of a budget from the periods that are over (Laravel "LedgerBudgetController@rollingForecast"). The "as of" period
/// is clamped between 0 and 12.
/// </summary>
/// <param name="Id">The budget.</param>
/// <param name="AsOfPeriod">The last period that is over; the current month when missing.</param>
/// <param name="Method">The forecast method, see <see cref="BudgetForecastMethods"/>.</param>
public sealed record GetLedgerBudgetRollingForecastQuery(Guid Id, int? AsOfPeriod, string? Method) : IQuery<BudgetForecastDto>;

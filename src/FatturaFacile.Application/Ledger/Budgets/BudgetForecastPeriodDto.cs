// <copyright file="BudgetForecastPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// One period of the rolling forecast of an account.
/// </summary>
/// <param name="PeriodNumber">The period, from 1 to 12.</param>
/// <param name="Amount">The amount with four decimals.</param>
/// <param name="Basis">"actual" for a period that is over, "forecast" for one to come.</param>
public sealed record BudgetForecastPeriodDto(int PeriodNumber, string Amount, string Basis);

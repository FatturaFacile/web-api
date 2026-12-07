// <copyright file="CashFlowScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// What a cash flow statement covers: the days of one fiscal period or of one fiscal year.
/// </summary>
/// <param name="FiscalPeriodId">The fiscal period, when the statement is of a period.</param>
/// <param name="FiscalYearId">The fiscal year, when the statement is of a year.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record CashFlowScope(Guid? FiscalPeriodId, Guid? FiscalYearId, DateOnly From, DateOnly To);

// <copyright file="GetLedgerBudgetVarianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Compares a budget with the actual postings (Laravel "LedgerBudgetController@variance"). The first period is at least 1 and the
/// last at most 12.
/// </summary>
/// <param name="Id">The budget.</param>
/// <param name="PeriodFrom">The first period; 1 when missing.</param>
/// <param name="PeriodTo">The last period; 12 when missing.</param>
/// <param name="CostCenterId">The cost center to limit the report to.</param>
public sealed record GetLedgerBudgetVarianceQuery(Guid Id, int? PeriodFrom, int? PeriodTo, Guid? CostCenterId) : IQuery<BudgetVarianceDto>;

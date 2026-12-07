// <copyright file="ListLedgerBudgetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Lists the budgets, optionally of one fiscal year (Laravel "LedgerBudgetController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="FiscalYearId">The fiscal year filter.</param>
public sealed record ListLedgerBudgetsQuery(GridRequest Grid, Guid? FiscalYearId) : IQuery<GridResult<LedgerBudgetDto>>;

// <copyright file="GetLedgerBudgetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Reads one budget with its lines (Laravel "LedgerBudgetController@show").
/// </summary>
/// <param name="Id">The budget.</param>
public sealed record GetLedgerBudgetQuery(Guid Id) : IQuery<LedgerBudgetDto>;

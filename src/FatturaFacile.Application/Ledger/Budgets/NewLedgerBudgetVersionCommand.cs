// <copyright file="NewLedgerBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Copies a budget into a new draft with the next version number (Laravel "LedgerBudgetController@newVersion").
/// </summary>
/// <param name="Id">The budget to copy.</param>
public sealed record NewLedgerBudgetVersionCommand(Guid Id) : ICommand<LedgerBudgetDto>, ITransactionalRequest;

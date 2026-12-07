// <copyright file="ApproveLedgerBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Approves a budget and so locks it (Laravel "LedgerBudgetController@approve"). Approving an approved budget changes nothing.
/// </summary>
/// <param name="Id">The budget.</param>
public sealed record ApproveLedgerBudgetCommand(Guid Id) : ICommand<LedgerBudgetDto>, ITransactionalRequest;

// <copyright file="DeleteBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Removes a budget (Laravel "BudgetController@destroy"); the consumption ledger keeps its rows.
/// </summary>
/// <param name="Id">The budget.</param>
public sealed record DeleteBudgetCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

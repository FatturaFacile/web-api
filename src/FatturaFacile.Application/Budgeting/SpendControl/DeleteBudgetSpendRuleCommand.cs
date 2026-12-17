// <copyright file="DeleteBudgetSpendRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Deletes a spend rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteBudgetSpendRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

// <copyright file="ReconcileCardTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Matches, splits, unmatches, ignores or disputes a corporate card statement line.</summary>
/// <param name="Id">The statement line.</param>
/// <param name="Action">The action: match, unmatch, ignore or dispute.</param>
/// <param name="Matches">The expense lines to match, for the match action.</param>
public sealed record ReconcileCardTransactionCommand(Guid Id, string? Action, IReadOnlyList<ExpenseCardMatchInput>? Matches)
    : ICommand<ExpenseCardTransactionDto>, ITransactionalRequest;

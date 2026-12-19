// <copyright file="ImportCardTransactionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Imports the lines of a corporate card statement.</summary>
/// <param name="CardAccountId">The card.</param>
/// <param name="Transactions">The statement lines.</param>
public sealed record ImportCardTransactionsCommand(Guid? CardAccountId, IReadOnlyList<ExpenseCardTransactionInput>? Transactions)
    : ICommand<IReadOnlyList<ExpenseCardTransactionDto>>, ITransactionalRequest;

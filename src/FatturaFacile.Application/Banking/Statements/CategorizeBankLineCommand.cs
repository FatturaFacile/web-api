// <copyright file="CategorizeBankLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Files a statement line that pays no invoice under a category ("POST /api/v1/banking/statements/lines/{lineId}/categorize",
/// Laravel "CategorizeLineRequest").
/// </summary>
/// <param name="LineId">The line.</param>
public sealed record CategorizeBankLineCommand(Guid LineId) : ICommand<BankStatementLineDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the category (required, one of the non-invoice categories).
    /// </summary>
    public Optional<string?> Category { get; init; }

    /// <summary>
    /// Gets the code of the ledger account the line is booked to (letters, digits, dots and dashes, up to 20; must exist).
    /// </summary>
    public Optional<string?> LedgerAccountCode { get; init; }

    /// <summary>
    /// Gets the notes (at most 1000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}

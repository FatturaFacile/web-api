// <copyright file="ImportStatementLinesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Imports a bank statement sent as JSON lines into the active tenant (Laravel "POST /treasury/statements/import"). The same statement
/// cannot be imported twice.
/// </summary>
public sealed record ImportStatementLinesCommand : ICommand<TreasuryStatementDto>, ITransactionalRequest
{
    /// <summary>The longest statement number.</summary>
    public const int NumberMaxLength = 50;

    /// <summary>Gets the bank account the statement is filed under.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the number of the statement (accepted for compatibility, the statements are not numbered).</summary>
    public Optional<string?> StatementNumber { get; init; }

    /// <summary>Gets the date of the statement, today when left out.</summary>
    public Optional<DateOnly?> StatementDate { get; init; }

    /// <summary>Gets the format the statement came in: CAMT_053, CAMT_052, MT940, MT942 or CSV (CAMT_053 when left out).</summary>
    public Optional<string?> Format { get; init; }

    /// <summary>Gets the opening balance, the balance of the bank account when left out.</summary>
    public Optional<decimal?> OpeningBalance { get; init; }

    /// <summary>Gets the closing balance, the opening one plus the movements when left out.</summary>
    public Optional<decimal?> ClosingBalance { get; init; }

    /// <summary>Gets the movements, at least one.</summary>
    public Optional<IReadOnlyList<StatementLineInput>?> Lines { get; init; }
}

// <copyright file="ReverseJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Reverses a posted journal at a date (Laravel "JournalEntryController@reverse"): the storno entry has the same lines with debit and
/// credit swapped, in the open fiscal period of that date.
/// </summary>
/// <param name="Id">The journal.</param>
public sealed record ReverseJournalCommand(Guid Id) : ICommand<JournalDto>, ITransactionalRequest, IPostsToLedger
{
    /// <summary>
    /// Gets the date of the reversal.
    /// </summary>
    public DateOnly? ReversalDate { get; init; }

    /// <summary>
    /// Gets the reason of the reversal.
    /// </summary>
    public string? Reason { get; init; }

    /// <inheritdoc/>
    public DateOnly? PostingDate => ReversalDate;

    /// <inheritdoc/>
    public string? LedgerType => null;
}

// <copyright file="PostEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Posts a manual adjustment to the analytical ledger (Laravel "EntryRequest"); the statutory general ledger is never written.</summary>
public sealed record PostEntryCommand : ICommand<EntryDto>, ITransactionalRequest
{
    /// <summary>Gets the posting date.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }

    /// <summary>Gets the description (up to 255 characters).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the currency, three characters; EUR when it is not sent.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the general ledger journal entry the adjustment is correlated with.</summary>
    public Optional<Guid?> GlJournalEntryId { get; init; }

    /// <summary>Gets the invoice the adjustment is correlated with.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the lines, at least one.</summary>
    public Optional<IReadOnlyList<EntryLineInput>?> Lines { get; init; }
}

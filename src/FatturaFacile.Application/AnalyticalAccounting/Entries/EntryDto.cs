// <copyright file="EntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>An analytical ledger entry with its lines (Laravel "EntryResource").</summary>
public sealed record EntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the entry type.</summary>
    public string EntryType { get; init; } = string.Empty;

    /// <summary>Gets the posting date.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets the month of the posting date, as "yyyy-MM".</summary>
    public string PeriodKey { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of document the entry comes from.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the document the entry comes from.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the general ledger journal entry the entry is correlated with.</summary>
    public Guid? GlJournalEntryId { get; init; }

    /// <summary>Gets the invoice the entry is correlated with.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the apportionment run that wrote the entry.</summary>
    public Guid? ApportionmentRunId { get; init; }

    /// <summary>Gets a value indicating whether a reversal entry cancels this one.</summary>
    public bool IsReversed { get; init; }

    /// <summary>Gets the reversal entry.</summary>
    public Guid? ReversedByEntryId { get; init; }

    /// <summary>Gets the lines, by line number.</summary>
    public IReadOnlyList<EntryLineDto> Lines { get; init; } = [];
}

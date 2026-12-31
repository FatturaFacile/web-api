// <copyright file="GroupJournalLineDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A line of a journal to be booked: positive is a debit.</summary>
public sealed record GroupJournalLineDraft
{
    /// <summary>Gets the group account.</summary>
    public required string AccountCode { get; init; }

    /// <summary>Gets the entity.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the signed amount.</summary>
    public required decimal Amount { get; init; }

    /// <summary>Gets the counterparty.</summary>
    public Guid? CounterpartyNodeId { get; init; }

    /// <summary>Gets the rate applied.</summary>
    public decimal? FxRate { get; init; }

    /// <summary>Gets the calculation.</summary>
    public string? Formula { get; init; }

    /// <summary>Gets the source.</summary>
    public string? SourceRef { get; init; }

    /// <summary>Gets a value indicating whether it books an unresolved difference.</summary>
    public bool IsVariance { get; init; }
}

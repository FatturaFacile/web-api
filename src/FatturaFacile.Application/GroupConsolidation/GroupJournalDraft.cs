// <copyright file="GroupJournalDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A journal to be booked.</summary>
public sealed record GroupJournalDraft
{
    /// <summary>Gets the phase.</summary>
    public required string Phase { get; init; }

    /// <summary>Gets the suffix of the description key.</summary>
    public required string DescriptionKey { get; init; }

    /// <summary>Gets the description parameters.</summary>
    public required IReadOnlyDictionary<string, string> Parameters { get; init; }

    /// <summary>Gets the main entity.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the lines.</summary>
    public required IReadOnlyList<GroupJournalLineDraft> Lines { get; init; }

    /// <summary>Gets a value indicating whether every line is zero.</summary>
    public bool IsEmpty => Lines.All(l => l.Amount == 0m);
}

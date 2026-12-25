// <copyright file="GroupWorksheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The stored results of a run, pivoted by group account. Balances are debit minus credit in the presentation currency.</summary>
public sealed record GroupWorksheet
{
    /// <summary>Gets the perimeter.</summary>
    public required GroupPerimeter Perimeter { get; init; }

    /// <summary>Gets the entities, ordered by code.</summary>
    public required IReadOnlyList<GroupNodeInfo> Nodes { get; init; }

    /// <summary>Gets the translations by entity.</summary>
    public required IReadOnlyDictionary<Guid, CurrencyTranslationRun> Runs { get; init; }

    /// <summary>Gets the translated rows by entity.</summary>
    public required IReadOnlyDictionary<Guid, IReadOnlyList<GroupStoredLine>> Lines { get; init; }

    /// <summary>Gets the journals, the automatic ones first.</summary>
    public required IReadOnlyList<EliminationJournal> Journals { get; init; }

    /// <summary>Gets the journal lines by journal.</summary>
    public required ILookup<Guid, EliminationJournalLine> JournalLines { get; init; }

    /// <summary>Gets the amounts by column key and group account.</summary>
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal>> Cells { get; init; }

    /// <summary>Gets the column keys, in the order shown.</summary>
    public required IReadOnlyList<string> Columns { get; init; }

    /// <summary>Gets the group accounts that appear, in code order.</summary>
    public required IReadOnlyList<string> Codes { get; init; }

    /// <summary>Gets the opening balances of the balance sheet accounts.</summary>
    public required IReadOnlyDictionary<string, decimal> Opening { get; init; }

    /// <summary>Gets the nature the packages give to each account.</summary>
    public required IReadOnlyDictionary<string, string> Natures { get; init; }
}

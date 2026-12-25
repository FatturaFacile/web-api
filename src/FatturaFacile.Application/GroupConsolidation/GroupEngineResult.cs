// <copyright file="GroupEngineResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The outcome of a consolidation run.</summary>
public sealed record GroupEngineResult
{
    /// <summary>Gets the translations.</summary>
    public required IReadOnlyList<GroupTranslation> Translations { get; init; }

    /// <summary>Gets the journals.</summary>
    public required IReadOnlyList<GroupJournalDraft> Journals { get; init; }

    /// <summary>Gets the reconciliation.</summary>
    public required IReadOnlyList<GroupReconciliationPair> Pairs { get; init; }

    /// <summary>Gets the goodwill schedules.</summary>
    public required IReadOnlyDictionary<Guid, GroupGoodwillPlan> Schedules { get; init; }

    /// <summary>Gets the lots.</summary>
    public required IReadOnlyList<GroupLotResult> Lots { get; init; }

    /// <summary>Gets the totals.</summary>
    public required ExecutionTotalsDto Totals { get; init; }

    /// <summary>Gets the warnings.</summary>
    public required IReadOnlyList<ExecutionWarningDto> Warnings { get; init; }
}

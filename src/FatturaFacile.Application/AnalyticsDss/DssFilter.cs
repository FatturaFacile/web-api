// <copyright file="DssFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The resolved global filter.</summary>
/// <param name="Currency">The reporting currency.</param>
/// <param name="PeriodPreset">The period preset.</param>
/// <param name="Baseline">The comparison baseline.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="LegalEntityIds">The legal entities; empty for all.</param>
/// <param name="CostCenterIds">The cost centers; empty for all.</param>
public sealed record DssFilter(
    string Currency,
    string PeriodPreset,
    string Baseline,
    DateOnly From,
    DateOnly To,
    IReadOnlyList<Guid> LegalEntityIds,
    IReadOnlyList<Guid> CostCenterIds)
{
    /// <summary>Gets the number of days of the period.</summary>
    public int Days => To.DayNumber - From.DayNumber + 1;

    /// <summary>Gets the range of the comparison baseline; a budget is read for the current range.</summary>
    public (DateOnly From, DateOnly To) Comparison => Baseline switch
    {
        DssVocabulary.PriorYear => (From.AddYears(-1), To.AddYears(-1)),
        DssVocabulary.PriorPeriod => (From.AddDays(-Days), From.AddDays(-1)),
        _ => (From, To),
    };

    /// <summary>Gets a value indicating whether the baseline is the budget.</summary>
    public bool IsBudget => string.Equals(Baseline, DssVocabulary.Budget, StringComparison.Ordinal);

    /// <summary>Tells whether an entity belongs to the selected legal entities.</summary>
    /// <param name="legalEntityId">The entity.</param>
    /// <returns><see langword="true"/> when selected.</returns>
    public bool IncludesEntity(Guid legalEntityId) => LegalEntityIds.Count == 0 || LegalEntityIds.Contains(legalEntityId);
}

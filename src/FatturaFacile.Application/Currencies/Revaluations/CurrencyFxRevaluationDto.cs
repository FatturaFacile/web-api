// <copyright file="CurrencyFxRevaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Currencies.Positions;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>A period-end revaluation (Laravel "FxRevaluationResource"); the amounts are decimal strings.</summary>
/// <param name="Id">The revaluation.</param>
/// <param name="Status">The status.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="PeriodType">The period type.</param>
/// <param name="FunctionalCurrency">The currency of the books.</param>
/// <param name="Currencies">The currencies it was limited to, or <see langword="null"/> for every one.</param>
/// <param name="TotalGain">The gains.</param>
/// <param name="TotalLoss">The losses.</param>
/// <param name="NetResult">The net result.</param>
/// <param name="DeferredGain">The gains kept out of the income statement.</param>
/// <param name="ReserveAmount">The non-distributable reserve.</param>
/// <param name="JournalEntryId">The entry of the revaluation.</param>
/// <param name="ReversalJournalEntryId">The entry that reversed it.</param>
/// <param name="ReverseOn">The day it is reversed.</param>
/// <param name="PostedAt">When it was posted.</param>
/// <param name="ReversedAt">When it was reversed.</param>
/// <param name="CreatedAt">When it was simulated.</param>
/// <param name="Lines">The lines, only when the revaluation is shown.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record CurrencyFxRevaluationDto(
    Guid Id,
    string Status,
    DateOnly PeriodEnd,
    string PeriodType,
    string FunctionalCurrency,
    IReadOnlyList<string>? Currencies,
    string TotalGain,
    string TotalLoss,
    string NetResult,
    string DeferredGain,
    string ReserveAmount,
    Guid? JournalEntryId,
    Guid? ReversalJournalEntryId,
    DateOnly? ReverseOn,
    DateTime? PostedAt,
    DateTime? ReversedAt,
    DateTime? CreatedAt,
    IReadOnlyList<CurrencyFxRevaluationLineDto>? Lines)
{
    /// <summary>Presents a revaluation.</summary>
    /// <param name="revaluation">The revaluation.</param>
    /// <param name="lines">The lines, or <see langword="null"/> to leave them out.</param>
    /// <returns>The resource.</returns>
    public static CurrencyFxRevaluationDto From(CurrencyFxRevaluation revaluation, IEnumerable<CurrencyFxRevaluationLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(revaluation);
        return new CurrencyFxRevaluationDto(
            revaluation.Id,
            revaluation.Status,
            revaluation.PeriodEnd,
            revaluation.PeriodType,
            revaluation.FunctionalCurrency,
            revaluation.Currencies.Count == 0 ? null : revaluation.Currencies,
            CurrencyAmounts.Money(revaluation.TotalGain),
            CurrencyAmounts.Money(revaluation.TotalLoss),
            CurrencyAmounts.Money(revaluation.NetResult),
            CurrencyAmounts.Money(revaluation.DeferredGain),
            CurrencyAmounts.Money(revaluation.ReserveAmount),
            revaluation.JournalEntryId,
            revaluation.ReversalJournalEntryId,
            revaluation.ReverseOn,
            revaluation.PostedAt,
            revaluation.ReversedAt,
            revaluation.CreatedAt,
            lines is null ? null : [.. lines.OrderBy(l => l.LineType, StringComparer.Ordinal).ThenBy(l => l.Currency, StringComparer.Ordinal).ThenBy(l => l.Reference, StringComparer.Ordinal).Select(CurrencyFxRevaluationLineDto.From)]);
    }
}

// <copyright file="IndexationSheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The recalculation sheet of an indexation (Italian "prospetto di ricalcolo"): the indices compared, the percentages, the recurring
/// amounts before and after, and the lines.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="SubscriptionNumber">The number of the subscription.</param>
/// <param name="IndexType">The index.</param>
/// <param name="BaseMonth">The first day of the month the variation is measured from.</param>
/// <param name="ReferenceMonth">The first day of the month of the index applied.</param>
/// <param name="BaseIndex">The index of the base month.</param>
/// <param name="NewIndex">The index applied.</param>
/// <param name="VariationPct">The variation of the index, in percent.</param>
/// <param name="RatioPct">The share of the variation applied, in percent.</param>
/// <param name="CapPct">The maximum increase, in percent.</param>
/// <param name="CapApplied">Whether the cap lowered the percentage applied.</param>
/// <param name="AppliedPct">The percentage applied to the price.</param>
/// <param name="EffectiveDate">The day the adjustment takes effect.</param>
/// <param name="OldRecurringAmount">The recurring amount of one period before.</param>
/// <param name="NewRecurringAmount">The recurring amount of one period after.</param>
/// <param name="OldMrr">The monthly recurring revenue before.</param>
/// <param name="NewMrr">The monthly recurring revenue after.</param>
/// <param name="Items">The lines.</param>
public sealed record IndexationSheetDto(
    Guid SubscriptionId,
    string SubscriptionNumber,
    string IndexType,
    DateOnly BaseMonth,
    DateOnly ReferenceMonth,
    decimal BaseIndex,
    decimal NewIndex,
    decimal VariationPct,
    decimal RatioPct,
    decimal? CapPct,
    bool CapApplied,
    decimal AppliedPct,
    DateOnly EffectiveDate,
    decimal OldRecurringAmount,
    decimal NewRecurringAmount,
    decimal OldMrr,
    decimal NewMrr,
    IReadOnlyList<IndexationLineDto> Items);

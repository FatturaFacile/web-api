// <copyright file="ProductionSettlementResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>What the manufacturing module posted.</summary>
/// <param name="CoProductJournalEntryIds">The journal entry of each co-product.</param>
/// <param name="VarianceJournalEntryId">The variance entry: the standard cost close, or the share of the units already issued.</param>
/// <param name="Capitalized">The residual capitalised into the finished goods under actual cost.</param>
/// <param name="CapitalizationJournalEntryId">The capitalisation entry.</param>
/// <param name="Remainder">The residual of the units already issued under actual cost.</param>
public sealed record ProductionSettlementResult(
    IReadOnlyDictionary<Guid, Guid?> CoProductJournalEntryIds,
    Guid? VarianceJournalEntryId,
    decimal Capitalized,
    Guid? CapitalizationJournalEntryId,
    decimal Remainder);

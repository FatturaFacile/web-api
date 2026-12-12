// <copyright file="ValuationRevaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The revaluation of the stock on hand that followed a change of the valuation of an item.
/// </summary>
/// <param name="Id">The revaluation.</param>
/// <param name="SourceType">What caused it, "method_change".</param>
/// <param name="TotalInventoryDelta">The change of the stock value.</param>
/// <param name="TotalCogsDelta">The change of the cost of goods sold.</param>
/// <param name="JournalEntryId">The ledger entry, if the value changed.</param>
/// <param name="PostingDate">The date of the entry.</param>
public sealed record ValuationRevaluationDto(Guid Id, string SourceType, decimal TotalInventoryDelta, decimal TotalCogsDelta, Guid? JournalEntryId, DateOnly PostingDate);

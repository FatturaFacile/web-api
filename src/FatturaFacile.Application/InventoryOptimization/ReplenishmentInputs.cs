// <copyright file="ReplenishmentInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The replenishment inputs.</summary>
/// <param name="LeadTimes">The lead times.</param>
/// <param name="RuleLeadTimes">The rule lead times.</param>
/// <param name="Catalogue">The catalogue.</param>
/// <param name="Approved">The approved.</param>
public sealed record ReplenishmentInputs(
    ILookup<Guid, LeadTimeSampleDto> LeadTimes,
    IReadOnlyDictionary<(Guid Item, Guid Warehouse), int> RuleLeadTimes,
    IReadOnlyDictionary<string, (double? LeadTimeDays, double MinimumQuantity)> Catalogue,
    IReadOnlyList<TransferSuggestion> Approved);

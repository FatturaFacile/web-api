// <copyright file="ReorderCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// A stock item whose available quantity is at or below its reorder point.
/// </summary>
/// <param name="StockItemId">The identifier of the item.</param>
/// <param name="Sku">The stock keeping unit.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="Available">The quantity on hand minus the reserved quantity.</param>
/// <param name="ReorderPoint">The reorder point.</param>
/// <param name="SuggestedQuantity">The economic order quantity.</param>
/// <param name="LeadTimeDays">The supplier lead time.</param>
public sealed record ReorderCandidate(string StockItemId, string Sku, string Name, decimal Available, decimal ReorderPoint, decimal SuggestedQuantity, int LeadTimeDays);

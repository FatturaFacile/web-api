// <copyright file="StatementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The statement line dto.</summary>
/// <param name="ItemSku">The item sku.</param>
/// <param name="ItemName">The item name.</param>
/// <param name="DemandQuantity">The demand quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="BaseAmount">The base amount.</param>
/// <param name="Amount">The amount.</param>
public sealed record StatementLineDto(string ItemSku, string ItemName, decimal DemandQuantity, decimal UnitPrice, decimal BaseAmount, decimal Amount);

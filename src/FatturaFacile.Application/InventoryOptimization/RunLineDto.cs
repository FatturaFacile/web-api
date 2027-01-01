// <copyright file="RunLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The run line dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="ItemSku">The item sku.</param>
/// <param name="ItemName">The item name.</param>
/// <param name="TotalQuantity">The total quantity.</param>
/// <param name="BaseUnitPrice">The base unit price.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="PriceBreakMinQuantity">The price break min quantity.</param>
/// <param name="BaseAmount">The base amount.</param>
/// <param name="TotalAmount">The total amount.</param>
public sealed record RunLineDto(
    Guid Id,
    string ItemSku,
    string ItemName,
    decimal TotalQuantity,
    decimal BaseUnitPrice,
    decimal UnitPrice,
    decimal? PriceBreakMinQuantity,
    decimal BaseAmount,
    decimal TotalAmount);

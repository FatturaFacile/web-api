// <copyright file="PriceBreakDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The price break dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="ItemSku">The item sku.</param>
/// <param name="MinQuantity">The min quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
public sealed record PriceBreakDto(Guid Id, string? ItemSku, decimal MinQuantity, decimal UnitPrice);

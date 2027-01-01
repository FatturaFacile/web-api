// <copyright file="PriceBreakInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The price break input.</summary>
/// <param name="ItemSku">The item sku.</param>
/// <param name="MinQuantity">The min quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
public sealed record PriceBreakInput(string? ItemSku, decimal? MinQuantity, decimal? UnitPrice);

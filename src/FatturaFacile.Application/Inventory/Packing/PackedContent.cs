// <copyright file="PackedContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// A quantity of an item and lot put in one package.
/// </summary>
/// <param name="Item">The stock item.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record PackedContent(StockItem Item, Guid? LotId, decimal Quantity);

// <copyright file="PickedGoods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// What a pick list picked of one item and lot.
/// </summary>
/// <param name="Item">The stock item.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="Quantity">The quantity picked.</param>
public sealed record PickedGoods(StockItem Item, Guid? LotId, decimal Quantity);

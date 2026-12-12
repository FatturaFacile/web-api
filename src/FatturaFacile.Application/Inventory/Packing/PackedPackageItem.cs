// <copyright file="PackedPackageItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// A validated quantity of an item and lot inside a package of a mixed packing.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record PackedPackageItem(Guid StockItemId, Guid? LotId, decimal Quantity);

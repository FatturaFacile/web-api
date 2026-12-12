// <copyright file="PackingPackageItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// A quantity of an item and lot inside a package of a mixed packing.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="LotId">The lot, if the stock is lot tracked.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record PackingPackageItemInput(Optional<Guid?> StockItemId, Optional<Guid?> LotId, Optional<decimal?> Quantity);

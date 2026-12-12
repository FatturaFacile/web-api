// <copyright file="FefoItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// An item and a quantity of the body of a first-expired-first-out allocation.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Quantity">The quantity (more than zero).</param>
public sealed record FefoItemInput(Optional<Guid?> StockItemId, Optional<decimal?> Quantity);

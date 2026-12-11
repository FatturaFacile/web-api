// <copyright file="InventoryPeriodFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The totals of the valuation of an inventory closing.
/// </summary>
/// <param name="ItemsCount">The number of valued items.</param>
/// <param name="TotalQuantity">The total quantity.</param>
/// <param name="TotalValuation">The total valuation.</param>
public sealed record InventoryPeriodFigures(int ItemsCount, decimal TotalQuantity, decimal TotalValuation);

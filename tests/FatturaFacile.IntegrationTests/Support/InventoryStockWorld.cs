// <copyright file="InventoryStockWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The warehouse structure and stock seeded for the inventory stock tests.
/// </summary>
/// <param name="Warehouse">The warehouse.</param>
/// <param name="Bin">The first bin (holds the stock).</param>
/// <param name="OtherBin">The second bin (empty).</param>
/// <param name="ItemA">The first item (500 on hand in <paramref name="Bin"/>).</param>
/// <param name="ItemB">The second item (no stock).</param>
/// <param name="Lot">The lot of the first item.</param>
/// <param name="AdminEmail">The e-mail of a second tenant administrator.</param>
public sealed record InventoryStockWorld(Guid Warehouse, Guid Bin, Guid OtherBin, Guid ItemA, Guid ItemB, Guid Lot, string AdminEmail);

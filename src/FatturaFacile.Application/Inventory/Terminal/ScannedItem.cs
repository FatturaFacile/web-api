// <copyright file="ScannedItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// The item a scanned code stands for, with the lot and expiry the code carried (a lot label, a serial label or a GS1 code).
/// </summary>
/// <param name="Item">The item.</param>
/// <param name="LotNumber">The lot number the code carried, if any.</param>
/// <param name="Expiry">The expiry date the code carried, if any.</param>
public sealed record ScannedItem(StockItem Item, string? LotNumber, DateOnly? Expiry);

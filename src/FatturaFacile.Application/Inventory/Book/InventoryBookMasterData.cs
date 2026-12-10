// <copyright file="InventoryBookMasterData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The master data an inventory book prints.
/// </summary>
/// <param name="Items">The items, by identifier.</param>
/// <param name="Methods">The valuation method of every category, by category.</param>
/// <param name="LotNumbers">The lot numbers, by lot.</param>
/// <param name="WarehouseCodes">The warehouse codes, by warehouse.</param>
public sealed record InventoryBookMasterData(
    IReadOnlyDictionary<Guid, StockItem> Items,
    IReadOnlyDictionary<Guid, string> Methods,
    IReadOnlyDictionary<Guid, string> LotNumbers,
    IReadOnlyDictionary<Guid, string> WarehouseCodes);

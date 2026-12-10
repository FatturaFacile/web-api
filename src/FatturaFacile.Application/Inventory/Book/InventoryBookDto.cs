// <copyright file="InventoryBookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The inventory book (the "libro inventari", art. 2217 c.c. / art. 958 CO): the quantities of every item, lot and warehouse at a
/// date, valued with the method of the item and reconciled with the ledger balance of the inventory accounts.
/// </summary>
/// <param name="Meta">The year, the date and the totals per valuation method.</param>
/// <param name="Rows">The rows, by SKU, warehouse and lot.</param>
/// <param name="Totals">The total quantity and value.</param>
/// <param name="Reconciliation">The ledger balance and the difference with the book value.</param>
public sealed record InventoryBookDto(
    InventoryBookMetaDto Meta,
    IReadOnlyList<InventoryBookRowDto> Rows,
    InventoryBookTotalsDto Totals,
    InventoryBookReconciliationDto Reconciliation);

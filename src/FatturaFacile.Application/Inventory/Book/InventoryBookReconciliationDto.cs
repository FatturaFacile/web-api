// <copyright file="InventoryBookReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The reconciliation of an inventory book with the general ledger.
/// </summary>
/// <param name="GlInventoryBalance">The balance of the inventory accounts at the valuation date, two decimals.</param>
/// <param name="Difference">The book value less the ledger balance, two decimals.</param>
public sealed record InventoryBookReconciliationDto(string GlInventoryBalance, string Difference);

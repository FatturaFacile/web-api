// <copyright file="InventoryBookFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The totals of an inventory book.
/// </summary>
/// <param name="RowsCount">The number of rows of the book.</param>
/// <param name="TotalQuantity">The total quantity.</param>
/// <param name="TotalValue">The total value.</param>
/// <param name="GlInventoryBalance">The balance of the inventory ledger accounts at the valuation date.</param>
/// <param name="Difference">The difference between the book value and the ledger balance.</param>
/// <param name="MethodBreakdown">The JSON of the totals per valuation method.</param>
public sealed record InventoryBookFigures(int RowsCount, decimal TotalQuantity, decimal TotalValue, decimal GlInventoryBalance, decimal Difference, string MethodBreakdown);

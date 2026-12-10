// <copyright file="InventoryBookTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The totals of an inventory book.
/// </summary>
/// <param name="Quantity">The total quantity, four decimals.</param>
/// <param name="TotalValue">The total value, two decimals.</param>
public sealed record InventoryBookTotalsDto(string Quantity, string TotalValue);

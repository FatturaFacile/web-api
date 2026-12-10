// <copyright file="InventoryBookMethodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The share of an inventory book valued with one valuation method.
/// </summary>
/// <param name="Rows">The number of rows.</param>
/// <param name="Quantity">The quantity, four decimals.</param>
/// <param name="TotalValue">The value, two decimals.</param>
public sealed record InventoryBookMethodDto(int Rows, string Quantity, string TotalValue);

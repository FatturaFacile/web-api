// <copyright file="LowStockRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// A product or variant that is tracked in the inventory and has a minimum stock.
/// </summary>
/// <param name="Id">The product.</param>
/// <param name="Sku">The stock keeping unit.</param>
/// <param name="Name">The name.</param>
/// <param name="IsVariant">Whether the row is a variant.</param>
/// <param name="ParentId">The product the variant belongs to.</param>
/// <param name="Stock">The quantity in stock.</param>
/// <param name="MinStock">The minimum quantity.</param>
public sealed record LowStockRow(Guid Id, string Sku, string Name, bool IsVariant, Guid? ParentId, decimal Stock, decimal MinStock);

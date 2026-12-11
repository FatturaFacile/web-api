// <copyright file="StockMovementItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// The item of a stock movement, in short.
/// </summary>
/// <param name="Id">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Uom">The unit of measure.</param>
public sealed record StockMovementItemDto(Guid Id, string Sku, string Name, string Uom);

// <copyright file="InventoryBookMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The header of an inventory book.
/// </summary>
/// <param name="Year">The fiscal year.</param>
/// <param name="AsOf">The valuation date ("yyyy-MM-dd").</param>
/// <param name="CompanyId">The company (the tenant).</param>
/// <param name="WarehouseId">The warehouse the book is limited to, if any.</param>
/// <param name="MethodBreakdown">The rows, quantity and value per valuation method.</param>
/// <param name="GeneratedAt">When the book was generated.</param>
public sealed record InventoryBookMetaDto(
    int Year,
    string AsOf,
    Guid? CompanyId,
    Guid? WarehouseId,
    IReadOnlyDictionary<string, InventoryBookMethodDto> MethodBreakdown,
    DateTime GeneratedAt);

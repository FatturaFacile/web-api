// <copyright file="StockItemCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// The category of a stock item.
/// </summary>
/// <param name="Id">The category.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record StockItemCategoryDto(Guid Id, string Code, string Name)
{
    /// <summary>
    /// Maps a category.
    /// </summary>
    /// <param name="category">The category.</param>
    /// <returns>The DTO.</returns>
    public static StockItemCategoryDto From(StockItemCategory category)
    {
        ArgumentNullException.ThrowIfNull(category);
        return new StockItemCategoryDto(category.Id, category.Code, category.Name);
    }
}

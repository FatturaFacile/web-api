// <copyright file="ProductVariantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// A product variant with its calculated stock (Laravel "ProductVariantResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ParentId">The parent product.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="Name">The name.</param>
/// <param name="Price">The sale price, net of tax.</param>
/// <param name="CostPrice">The cost price.</param>
/// <param name="TaxRate">The tax rate in percent.</param>
/// <param name="MinStock">The minimum stock level.</param>
/// <param name="Attributes">The option attributes (size, colour, ...).</param>
/// <param name="DiscontinueOnZeroStock">Whether the variant is switched off when its stock reaches zero.</param>
/// <param name="TrackInventory">Whether the stock is tracked.</param>
/// <param name="IsActive">Whether the variant can be used.</param>
/// <param name="Stock">The current stock over all warehouses.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
public sealed record ProductVariantDto(
    Guid Id,
    Guid? ParentId,
    string Sku,
    string? Barcode,
    string Name,
    decimal Price,
    decimal CostPrice,
    decimal TaxRate,
    decimal? MinStock,
    IReadOnlyDictionary<string, string> Attributes,
    bool DiscontinueOnZeroStock,
    bool TrackInventory,
    bool IsActive,
    decimal Stock,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Builds the DTO of a variant.
    /// </summary>
    /// <param name="variant">The variant.</param>
    /// <param name="stock">The current stock of the variant.</param>
    /// <returns>The DTO.</returns>
    public static ProductVariantDto From(CatalogProduct variant, decimal stock)
    {
        ArgumentNullException.ThrowIfNull(variant);
        return new ProductVariantDto(
            variant.Id,
            variant.ParentId,
            variant.Sku,
            variant.Barcode,
            variant.Name,
            variant.SalePrice,
            variant.CostPrice,
            variant.TaxRate,
            variant.MinStock,
            variant.OptionAttributes,
            variant.DiscontinueOnZeroStock,
            variant.TrackInventory,
            variant.IsActive,
            stock,
            variant.CreatedAt,
            variant.UpdatedAt);
    }
}

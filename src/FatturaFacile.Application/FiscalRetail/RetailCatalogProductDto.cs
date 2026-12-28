// <copyright file="RetailCatalogProductDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A product as every channel sees it.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="Name">The name.</param>
/// <param name="CategoryId">The category.</param>
/// <param name="UnitPrice">The net price of one unit.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="TracksStock">Whether stock is tracked.</param>
/// <param name="Available">What can still be sold; empty when stock is not tracked.</param>
/// <param name="Promotions">The promotions running now.</param>
/// <param name="UpdatedAt">When the product last changed.</param>
public sealed record RetailCatalogProductDto(
    Guid Id,
    string Sku,
    string? Barcode,
    string Name,
    Guid? CategoryId,
    decimal UnitPrice,
    decimal TaxRate,
    bool TracksStock,
    decimal? Available,
    IReadOnlyList<RetailCatalogPromotionDto> Promotions,
    DateTime? UpdatedAt);

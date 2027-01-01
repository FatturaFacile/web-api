// <copyright file="CatalogPromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The product of a promoted article.</summary>
/// <param name="ProductId">The product id.</param>
/// <param name="Sku">The sku.</param>
/// <param name="Name">The name.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="UnitMeasure">The unit measure.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="CostPrice">The cost price.</param>
/// <param name="SalePrice">The sale price.</param>
/// <param name="Created">The created.</param>
public sealed record CatalogPromotionDto(
    Guid ProductId,
    string Sku,
    string Name,
    string? Barcode,
    string UnitMeasure,
    decimal TaxRate,
    decimal CostPrice,
    decimal SalePrice,
    bool Created);

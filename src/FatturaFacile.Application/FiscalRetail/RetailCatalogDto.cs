// <copyright file="RetailCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The omnichannel catalogue.</summary>
/// <param name="Products">The products by name.</param>
/// <param name="Categories">The categories of these products.</param>
/// <param name="PriceListId">The price list used.</param>
/// <param name="WarehouseId">The warehouse used.</param>
/// <param name="GeneratedAt">When it was built.</param>
public sealed record RetailCatalogDto(
    IReadOnlyList<RetailCatalogProductDto> Products,
    IReadOnlyList<RetailCatalogCategoryDto> Categories,
    Guid? PriceListId,
    Guid? WarehouseId,
    DateTime GeneratedAt);

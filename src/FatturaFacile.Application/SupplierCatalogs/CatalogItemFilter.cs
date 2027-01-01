// <copyright file="CatalogItemFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Filters of the article search.</summary>
/// <param name="Search">The search.</param>
/// <param name="EanGtin">The ean gtin.</param>
/// <param name="ManufacturerCode">The manufacturer code.</param>
/// <param name="SupplierIds">The supplier ids.</param>
/// <param name="EtimClass">The etim class.</param>
/// <param name="MerchandiseGroup">The merchandise group.</param>
/// <param name="AvailabilityStatus">The availability status.</param>
/// <param name="Promoted">The promoted.</param>
/// <param name="PriceMin">The price min.</param>
/// <param name="PriceMax">The price max.</param>
public sealed record CatalogItemFilter(
    string? Search,
    string? EanGtin,
    string? ManufacturerCode,
    IReadOnlyList<Guid> SupplierIds,
    string? EtimClass,
    string? MerchandiseGroup,
    string? AvailabilityStatus,
    bool? Promoted,
    decimal? PriceMin,
    decimal? PriceMax);

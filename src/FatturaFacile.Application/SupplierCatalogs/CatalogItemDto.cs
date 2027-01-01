// <copyright file="CatalogItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>An article in the search results.</summary>
/// <param name="Id">The id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="SupplierSku">The supplier sku.</param>
/// <param name="ManufacturerCode">The manufacturer code.</param>
/// <param name="ManufacturerName">The manufacturer name.</param>
/// <param name="EanGtin">The ean gtin.</param>
/// <param name="EtimClassCode">The etim class code.</param>
/// <param name="MerchandiseGroupCode">The merchandise group code.</param>
/// <param name="ShortDescription">The short description.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="PriceUnitMultiplier">The price unit multiplier.</param>
/// <param name="ListPrice">The list price.</param>
/// <param name="UnitListPrice">The unit list price.</param>
/// <param name="NetPrice">The net price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Discounts">The discounts.</param>
/// <param name="DiscountFamilyCode">The discount family code.</param>
/// <param name="Moq">The moq.</param>
/// <param name="OrderMultiple">The order multiple.</param>
/// <param name="LeadTimeDays">The lead time days.</param>
/// <param name="AvailabilityStatus">The availability status.</param>
/// <param name="PromotedProductId">The promoted product id.</param>
/// <param name="IsPromoted">The is promoted.</param>
/// <param name="ValidUntil">The valid until.</param>
/// <param name="LastImportedAt">The last imported at.</param>
public sealed record CatalogItemDto(
    Guid Id,
    Guid SupplierId,
    string? SupplierName,
    string SupplierSku,
    string? ManufacturerCode,
    string? ManufacturerName,
    string? EanGtin,
    string? EtimClassCode,
    string? MerchandiseGroupCode,
    string? ShortDescription,
    string UnitOfMeasure,
    int PriceUnitMultiplier,
    decimal ListPrice,
    decimal UnitListPrice,
    decimal NetPrice,
    string Currency,
    IReadOnlyList<decimal> Discounts,
    string? DiscountFamilyCode,
    decimal Moq,
    decimal OrderMultiple,
    int? LeadTimeDays,
    string? AvailabilityStatus,
    Guid? PromotedProductId,
    bool IsPromoted,
    DateOnly? ValidUntil,
    DateTime? LastImportedAt);

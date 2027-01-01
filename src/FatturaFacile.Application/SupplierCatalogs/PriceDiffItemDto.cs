// <copyright file="PriceDiffItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The price change of one article.</summary>
/// <param name="Id">The id.</param>
/// <param name="ReportId">The report id.</param>
/// <param name="ExternalItemId">The external item id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SupplierSku">The supplier sku.</param>
/// <param name="ManufacturerCode">The manufacturer code.</param>
/// <param name="EanGtin">The ean gtin.</param>
/// <param name="Description">The description.</param>
/// <param name="Currency">The currency.</param>
/// <param name="OldListPrice">The old list price.</param>
/// <param name="NewListPrice">The new list price.</param>
/// <param name="OldNetPrice">The old net price.</param>
/// <param name="NewNetPrice">The new net price.</param>
/// <param name="DeltaPercent">The delta percent.</param>
/// <param name="ExceedsThreshold">The exceeds threshold.</param>
/// <param name="IsPromotedProduct">The is promoted product.</param>
/// <param name="PromotedProductId">The promoted product id.</param>
/// <param name="ProductCostPrice">The product cost price.</param>
/// <param name="ProductSalePrice">The product sale price.</param>
/// <param name="CurrentMarginPercent">The current margin percent.</param>
/// <param name="ProjectedMarginPercent">The projected margin percent.</param>
/// <param name="ImpactedQuotesCount">The impacted quotes count.</param>
/// <param name="ImpactedBomsCount">The impacted boms count.</param>
/// <param name="RecalculatedAt">The recalculated at.</param>
public sealed record PriceDiffItemDto(
    Guid Id,
    Guid ReportId,
    Guid ExternalItemId,
    Guid SupplierId,
    string SupplierSku,
    string? ManufacturerCode,
    string? EanGtin,
    string? Description,
    string Currency,
    decimal OldListPrice,
    decimal NewListPrice,
    decimal OldNetPrice,
    decimal NewNetPrice,
    decimal DeltaPercent,
    bool ExceedsThreshold,
    bool IsPromotedProduct,
    Guid? PromotedProductId,
    decimal? ProductCostPrice,
    decimal? ProductSalePrice,
    decimal? CurrentMarginPercent,
    decimal? ProjectedMarginPercent,
    int ImpactedQuotesCount,
    int ImpactedBomsCount,
    DateTime? RecalculatedAt);

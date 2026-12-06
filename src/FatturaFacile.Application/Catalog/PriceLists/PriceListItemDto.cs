// <copyright file="PriceListItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// A price list item as exposed by the API: the stored attributes without "deleted_at".
/// </summary>
/// <param name="Id">The item identifier.</param>
/// <param name="PriceListId">The owning price list.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Price">The unit price, serialized with four decimals.</param>
/// <param name="MinQuantity">The minimum quantity, serialized with four decimals.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="ValidFrom">The first day of validity (UTC midnight).</param>
/// <param name="ValidTo">The last day of validity (UTC midnight).</param>
/// <param name="TenantId">The tenant of the owning price list.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
/// <param name="MaxQuantity">The maximum quantity, serialized with four decimals.</param>
/// <param name="DiscountCascade">The discount cascade.</param>
/// <param name="DiscountMode">The discount mode.</param>
public sealed record PriceListItemDto(
    Guid Id,
    Guid PriceListId,
    Guid ProductId,
    [property: FixedScaleDecimal(4)] decimal Price,
    [property: FixedScaleDecimal(4)] decimal MinQuantity,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    DateTime? ValidFrom,
    DateTime? ValidTo,
    Guid? TenantId,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy,
    [property: FixedScaleDecimal(4)] decimal? MaxQuantity,
    string? DiscountCascade,
    string DiscountMode);

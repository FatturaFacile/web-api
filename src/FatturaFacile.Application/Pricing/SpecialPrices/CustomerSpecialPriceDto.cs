// <copyright file="CustomerSpecialPriceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// A customer special price as the API exposes it: the stored attributes without "deleted_at".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="ProductId">The product.</param>
/// <param name="FixedPrice">The fixed unit price, four decimals.</param>
/// <param name="DiscountCascade">The discount cascade.</param>
/// <param name="DiscountMode">The discount mode.</param>
/// <param name="Currency">The ISO currency code.</param>
/// <param name="ValidFrom">The first day of validity (UTC midnight).</param>
/// <param name="ValidTo">The last day of validity (UTC midnight).</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record CustomerSpecialPriceDto(
    Guid Id,
    Guid? TenantId,
    Guid CustomerId,
    Guid ProductId,
    [property: FixedScaleDecimal(4)] decimal? FixedPrice,
    string? DiscountCascade,
    string DiscountMode,
    string Currency,
    DateTime? ValidFrom,
    DateTime? ValidTo,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);

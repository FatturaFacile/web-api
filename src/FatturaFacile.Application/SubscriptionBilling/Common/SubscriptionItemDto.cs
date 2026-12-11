// <copyright file="SubscriptionItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A line of a subscription.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="ItemType">The kind of line.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="DiscountPercentage">The discount in percent.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="PriceFactor">The factor the renewals apply to the price.</param>
/// <param name="SubtotalRecurring">The recurring amount of one period.</param>
/// <param name="MetricId">The usage metric.</param>
public sealed record SubscriptionItemDto(
    Guid Id,
    string ItemType,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal DiscountPercentage,
    decimal? TaxRate,
    decimal PriceFactor,
    decimal SubtotalRecurring,
    Guid? MetricId);

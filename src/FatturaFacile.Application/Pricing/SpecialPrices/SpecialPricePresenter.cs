// <copyright file="SpecialPricePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Builds the view of a customer special price.
/// </summary>
public static class SpecialPricePresenter
{
    /// <summary>Builds the view.</summary>
    /// <param name="price">The special price.</param>
    /// <returns>The view.</returns>
    public static CustomerSpecialPriceDto Present(CustomerSpecialPrice price)
    {
        ArgumentNullException.ThrowIfNull(price);
        return new CustomerSpecialPriceDto(
            price.Id,
            price.TenantId,
            price.CustomerId,
            price.ProductId,
            price.FixedPrice,
            price.DiscountCascade,
            price.DiscountMode,
            price.Currency,
            Midnight(price.ValidFrom),
            Midnight(price.ValidTo),
            price.CreatedAt,
            price.UpdatedAt,
            price.CreatedBy,
            price.UpdatedBy,
            price.DeletedBy);
    }

    /// <summary>Gives a day as the UTC midnight the legacy API serializes.</summary>
    /// <param name="day">The day, or <see langword="null"/>.</param>
    /// <returns>The moment, or <see langword="null"/>.</returns>
    public static DateTime? Midnight(DateOnly? day) =>
        day?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}

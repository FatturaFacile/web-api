// <copyright file="PriceListItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The price of a product in a price list (table "price_list_items"), valid from a minimum quantity. The tenant is
/// copied from the parent list; items are not filtered by tenant themselves.
/// </summary>
/// <param name="priceListId">The owning price list.</param>
/// <param name="tenantId">The tenant of the owning price list.</param>
/// <param name="productId">The product.</param>
/// <param name="price">The unit price (not negative).</param>
public sealed class PriceListItem(Guid priceListId, Guid? tenantId, Guid productId, decimal price) : BaseEnterpriseEntity
{
    /// <summary>
    /// The code of an invalid quantity range or validity window.
    /// </summary>
    public const string InvalidRangeCode = "price_list_item_invalid_range";

    /// <summary>
    /// Gets the owning price list.
    /// </summary>
    public Guid PriceListId { get; } = priceListId;

    /// <summary>
    /// Gets the tenant of the owning price list.
    /// </summary>
    public Guid? TenantId { get; } = tenantId;

    /// <summary>
    /// Gets the product.
    /// </summary>
    public Guid ProductId { get; private set; } = productId;

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal Price { get; private set; } = price >= 0
        ? price
        : throw new ArgumentOutOfRangeException(nameof(price), price, "The price cannot be negative.");

    /// <summary>
    /// Gets the minimum quantity the price applies from.
    /// </summary>
    public decimal MinQuantity { get; private set; } = 1m;

    /// <summary>
    /// Gets the maximum quantity the price applies up to, when limited.
    /// </summary>
    public decimal? MaxQuantity { get; private set; }

    /// <summary>
    /// Gets the discount cascade ("10+5"), when any.
    /// </summary>
    public string? DiscountCascade { get; private set; }

    /// <summary>
    /// Gets the discount mode (see <see cref="DiscountModes"/>).
    /// </summary>
    public string DiscountMode { get; private set; } = DiscountModes.Multiplicative;

    /// <summary>
    /// Gets the first day of validity, when limited.
    /// </summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>
    /// Gets the last day of validity, when limited.
    /// </summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>
    /// Changes the product and the unit price of the item.
    /// </summary>
    /// <param name="product">The product.</param>
    /// <param name="newPrice">The unit price (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">The price is negative.</exception>
    public void Reprice(Guid product, decimal newPrice)
    {
        Price = newPrice >= 0
            ? newPrice
            : throw new ArgumentOutOfRangeException(nameof(newPrice), newPrice, "The price cannot be negative.");
        ProductId = product;
    }

    /// <summary>
    /// Sets the quantity range; a missing minimum restores 1.
    /// </summary>
    /// <param name="minQuantity">The minimum quantity (greater than 0), or <see langword="null"/>.</param>
    /// <param name="maxQuantity">The maximum quantity (greater than 0), or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">A quantity is not positive or the maximum is below the minimum.</exception>
    public void SetQuantityRange(decimal? minQuantity, decimal? maxQuantity)
    {
        var min = minQuantity ?? 1m;
        if (min <= 0 || maxQuantity is <= 0 || maxQuantity < min)
        {
            throw new BusinessRuleViolationException(InvalidRangeCode, "The quantity range of a price list item is invalid.");
        }

        MinQuantity = min;
        MaxQuantity = maxQuantity;
    }

    /// <summary>
    /// Sets the discount; a missing mode restores "MULTIPLICATIVE".
    /// </summary>
    /// <param name="cascade">The cascade, or <see langword="null"/>.</param>
    /// <param name="mode">The mode, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The cascade is malformed or the mode is not supported.</exception>
    public void SetDiscount(string? cascade, string? mode)
    {
        var value = mode ?? DiscountModes.Multiplicative;
        if (!DiscountModes.IsValid(value))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown discount mode.");
        }

        var normalized = CatalogText.Optional(cascade, DiscountModes.CascadeMaxLength, nameof(cascade));
        if (normalized is not null && !DiscountModes.IsValidCascade(normalized))
        {
            throw new ArgumentOutOfRangeException(nameof(cascade), cascade, "The discount cascade is malformed.");
        }

        DiscountCascade = normalized;
        DiscountMode = value;
    }

    /// <summary>
    /// Sets the validity window; the end cannot precede the start.
    /// </summary>
    /// <param name="validFrom">The first day, or <see langword="null"/>.</param>
    /// <param name="validTo">The last day, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The end precedes the start.</exception>
    public void SetValidity(DateOnly? validFrom, DateOnly? validTo)
    {
        if (validFrom is not null && validTo is not null && validTo < validFrom)
        {
            throw new BusinessRuleViolationException(InvalidRangeCode, "The validity of a price list item cannot end before it starts.");
        }

        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    /// <summary>
    /// Determines whether the item prices a quantity on a date.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> when the quantity is inside the range and the date inside the validity window.</returns>
    public bool Matches(decimal quantity, DateOnly date) => InQuantityRange(quantity) && ValidOn(date);

    private bool InQuantityRange(decimal quantity) => quantity >= MinQuantity && (MaxQuantity is null || quantity <= MaxQuantity);

    private bool ValidOn(DateOnly date) => (ValidFrom is null || ValidFrom <= date) && (ValidTo is null || ValidTo >= date);
}

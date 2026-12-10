// <copyright file="CustomerSpecialPrice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// A price agreed with one customer for one product (table "customer_special_prices"): a fixed price and/or a discount
/// cascade on the base price.
/// </summary>
/// <param name="customerId">The customer (a contact).</param>
/// <param name="productId">The product.</param>
/// <param name="currency">The ISO currency code of the price.</param>
public sealed class CustomerSpecialPrice(Guid customerId, Guid productId, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The code of an inconsistent validity window.
    /// </summary>
    public const string InvalidValidityCode = "special_price_invalid_validity";

    /// <summary>
    /// The highest fixed price a request may send.
    /// </summary>
    public const decimal MaxFixedPrice = 99_999_999_999m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; private set; } = customerId;

    /// <summary>
    /// Gets the product.
    /// </summary>
    public Guid ProductId { get; private set; } = productId;

    /// <summary>
    /// Gets the fixed unit price, when the agreement names one.
    /// </summary>
    public decimal? FixedPrice { get; private set; }

    /// <summary>
    /// Gets the discount cascade ("10+5"), when any.
    /// </summary>
    public string? DiscountCascade { get; private set; }

    /// <summary>
    /// Gets the discount mode (see <see cref="DiscountModes"/>).
    /// </summary>
    public string DiscountMode { get; private set; } = DiscountModes.Multiplicative;

    /// <summary>
    /// Gets the ISO currency code (upper case).
    /// </summary>
    public string Currency { get; private set; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets the first day of validity, when limited.
    /// </summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>
    /// Gets the last day of validity, when limited.
    /// </summary>
    public DateOnly? ValidTo { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the customer and the product the price applies to.
    /// </summary>
    /// <param name="customer">The customer.</param>
    /// <param name="product">The product.</param>
    public void Target(Guid customer, Guid product)
    {
        CustomerId = customer;
        ProductId = product;
    }

    /// <summary>
    /// Changes the currency.
    /// </summary>
    /// <param name="value">The three letter ISO code.</param>
    public void ChangeCurrency(string value) => Currency = NormalizeCurrency(value);

    /// <summary>
    /// Sets the fixed price.
    /// </summary>
    /// <param name="price">The price (not negative), or <see langword="null"/> for none.</param>
    /// <exception cref="ArgumentOutOfRangeException">The price is negative.</exception>
    public void SetFixedPrice(decimal? price)
    {
        FixedPrice = price is < 0m
            ? throw new ArgumentOutOfRangeException(nameof(price), price, "The price cannot be negative.")
            : price;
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
            throw new BusinessRuleViolationException(InvalidValidityCode, "The validity of a special price cannot end before it starts.");
        }

        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    private static string NormalizeCurrency(string value)
    {
        var code = CatalogText.Required(value, 3, nameof(value)).ToUpperInvariant();
        return code.Length == 3 ? code : throw new ArgumentOutOfRangeException(nameof(value), value, "The currency must have three letters.");
    }
}

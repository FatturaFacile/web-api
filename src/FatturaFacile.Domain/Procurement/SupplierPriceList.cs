// <copyright file="SupplierPriceList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A price of a catalogue entry (table "supplier_price_lists"): a unit price from a quantity break, in a currency, valid for a
/// period. The price that applies is the one of the highest quantity break not above the ordered quantity.
/// </summary>
public sealed class SupplierPriceList : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The length of an ISO 4217 currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The currency of a price registered without one.
    /// </summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>
    /// The number of decimals of a price and of a quantity break.
    /// </summary>
    public const int Scale = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierPriceList"/> class.
    /// </summary>
    /// <param name="supplierCatalogId">The catalogue entry.</param>
    /// <param name="currency">The ISO 4217 currency code.</param>
    /// <param name="minQuantity">The quantity from which the price applies (greater than zero).</param>
    /// <param name="unitPrice">The unit price (zero or more).</param>
    /// <param name="validFrom">The first day of validity.</param>
    /// <param name="validTo">The last day of validity, or <see langword="null"/> when open ended.</param>
    /// <exception cref="ArgumentOutOfRangeException">A figure or a date is out of range.</exception>
    public SupplierPriceList(Guid supplierCatalogId, string currency, decimal minQuantity, decimal unitPrice, DateOnly validFrom, DateOnly? validTo)
    {
        if (supplierCatalogId == Guid.Empty)
        {
            throw new ArgumentException("The catalogue entry is required.", nameof(supplierCatalogId));
        }

        var code = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();
        if (code.Length != CurrencyLength)
        {
            throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must be three characters.");
        }

        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(minQuantity, 0m);
        ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
        if (validTo is { } end && end < validFrom)
        {
            throw new ArgumentOutOfRangeException(nameof(validTo), validTo.Value.ToString("O", CultureInfo.InvariantCulture), "The validity cannot end before it starts.");
        }

        SupplierCatalogId = supplierCatalogId;
        Currency = code;
        MinQuantity = decimal.Round(minQuantity, Scale, MidpointRounding.AwayFromZero);
        UnitPrice = decimal.Round(unitPrice, Scale, MidpointRounding.AwayFromZero);
        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the catalogue entry.
    /// </summary>
    public Guid SupplierCatalogId { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the quantity from which the price applies.
    /// </summary>
    public decimal MinQuantity { get; }

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal UnitPrice { get; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public DateOnly ValidFrom { get; }

    /// <summary>
    /// Gets the last day of validity (null when open ended).
    /// </summary>
    public DateOnly? ValidTo { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Determines whether the price is valid on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the day is inside the validity.</returns>
    public bool IsValidOn(DateOnly day) => ValidFrom <= day && (ValidTo is null || ValidTo >= day);

    /// <summary>
    /// Determines whether the validity of the price intersects a period.
    /// </summary>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period, or <see langword="null"/> when open ended.</param>
    /// <returns><see langword="true"/> when the periods share a day.</returns>
    public bool OverlapsPeriod(DateOnly from, DateOnly? to) =>
        (ValidTo is null || ValidTo >= from) && (to is null || ValidFrom <= to);
}

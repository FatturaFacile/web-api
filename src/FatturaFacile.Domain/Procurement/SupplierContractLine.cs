// <copyright file="SupplierContractLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// An item of a framework agreement (table "supplier_contract_lines"): the agreed price with its validity and the committed
/// quantity that call-off orders release.
/// </summary>
public sealed class SupplierContractLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The maximum length of the unit of measure.
    /// </summary>
    public const int UomMaxLength = 20;

    /// <summary>
    /// The unit of measure of a line registered without one.
    /// </summary>
    public const string DefaultUom = "PCE";

    /// <summary>
    /// The tax rate of a line registered without one.
    /// </summary>
    public const decimal DefaultTaxRate = 22m;

    /// <summary>
    /// The number of decimals of a price and of a quantity.
    /// </summary>
    public const int Scale = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierContractLine"/> class.
    /// </summary>
    /// <param name="supplierContractId">The agreement.</param>
    /// <param name="description">The description of the item.</param>
    /// <param name="unitPrice">The agreed unit price (zero or more).</param>
    /// <param name="priceValidFrom">The first day the price applies.</param>
    public SupplierContractLine(Guid supplierContractId, string description, decimal unitPrice, DateOnly priceValidFrom)
    {
        if (supplierContractId == Guid.Empty)
        {
            throw new ArgumentException("The agreement is required.", nameof(supplierContractId));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
        SupplierContractId = supplierContractId;
        Description = CatalogText.Required(description, DescriptionMaxLength, nameof(description));
        UnitPrice = decimal.Round(unitPrice, Scale, MidpointRounding.AwayFromZero);
        PriceValidFrom = priceValidFrom;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the agreement.
    /// </summary>
    public Guid SupplierContractId { get; }

    /// <summary>
    /// Gets the catalogue entry of the item.
    /// </summary>
    public Guid? SupplierCatalogId { get; private set; }

    /// <summary>
    /// Gets the description of the item.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the agreed unit price.
    /// </summary>
    public decimal UnitPrice { get; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public decimal TaxRate { get; private set; } = DefaultTaxRate;

    /// <summary>
    /// Gets the committed quantity (null when the quantity is not limited).
    /// </summary>
    public decimal? CommittedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity released by the call-off orders.
    /// </summary>
    public decimal ReleasedQuantity { get; private set; }

    /// <summary>
    /// Gets the first day the price applies.
    /// </summary>
    public DateOnly PriceValidFrom { get; }

    /// <summary>
    /// Gets the last day the price applies (null when open ended).
    /// </summary>
    public DateOnly? PriceValidTo { get; private set; }

    /// <summary>
    /// Gets the quantity still available (null when the quantity is not limited).
    /// </summary>
    public decimal? RemainingQuantity => CommittedQuantity is { } committed ? committed - ReleasedQuantity : null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the line to a catalogue entry.
    /// </summary>
    /// <param name="supplierCatalogId">The entry, or <see langword="null"/>.</param>
    public void SetCatalog(Guid? supplierCatalogId) => SupplierCatalogId = supplierCatalogId;

    /// <summary>
    /// Sets the unit of measure.
    /// </summary>
    /// <param name="uom">The unit of measure.</param>
    public void SetUom(string uom) => Uom = CatalogText.Required(uom, UomMaxLength, nameof(uom));

    /// <summary>
    /// Sets the tax rate.
    /// </summary>
    /// <param name="taxRate">The rate in percent (0 to 100).</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is out of range.</exception>
    public void SetTaxRate(decimal taxRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(taxRate);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(taxRate, 100m);
        TaxRate = decimal.Round(taxRate, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Sets the committed quantity.
    /// </summary>
    /// <param name="quantity">The quantity (greater than zero), or <see langword="null"/> for no limit.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not positive.</exception>
    public void SetCommittedQuantity(decimal? quantity)
    {
        if (quantity is <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");
        }

        CommittedQuantity = quantity is { } committed ? decimal.Round(committed, Scale, MidpointRounding.AwayFromZero) : null;
    }

    /// <summary>
    /// Sets the last day the price applies.
    /// </summary>
    /// <param name="priceValidTo">The day (not before <see cref="PriceValidFrom"/>), or <see langword="null"/> when open ended.</param>
    /// <exception cref="ArgumentOutOfRangeException">The day precedes the first day of validity.</exception>
    public void SetPriceValidTo(DateOnly? priceValidTo)
    {
        if (priceValidTo is { } end && end < PriceValidFrom)
        {
            throw new ArgumentOutOfRangeException(nameof(priceValidTo), end.ToString("O", CultureInfo.InvariantCulture), "The validity cannot end before it starts.");
        }

        PriceValidTo = priceValidTo;
    }

    /// <summary>Corrects the released quantity when a call-off order changes.</summary>
    /// <param name="delta">The difference, negative to give quantity back.</param>
    public void AdjustRelease(decimal delta) =>
        ReleasedQuantity = Math.Max(0m, decimal.Round(ReleasedQuantity + delta, Scale, MidpointRounding.AwayFromZero));

    /// <summary>
    /// Releases a quantity to a call-off order.
    /// </summary>
    /// <param name="quantity">The quantity (greater than zero).</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not positive.</exception>
    public void Release(decimal quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(quantity, 0m);
        ReleasedQuantity = decimal.Round(ReleasedQuantity + quantity, Scale, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Gives back a quantity that a call-off order released (the order was cancelled or its lines were replaced); the
    /// released quantity never goes below zero.
    /// </summary>
    /// <param name="quantity">The quantity (greater than zero).</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not positive.</exception>
    public void Unrelease(decimal quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(quantity, 0m);
        ReleasedQuantity = Math.Max(0m, decimal.Round(ReleasedQuantity - quantity, Scale, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Determines whether the agreed price applies on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the day is inside the validity of the price.</returns>
    public bool IsPriceValidOn(DateOnly day) => PriceValidFrom <= day && (PriceValidTo is null || PriceValidTo >= day);
}

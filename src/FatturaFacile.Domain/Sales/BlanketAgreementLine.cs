// <copyright file="BlanketAgreementLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A line of a <see cref="BlanketAgreement"/> (table "blanket_agreement_lines"): the quantity committed for a product or a
/// service at the contract price, with the quantity called off and delivered so far. The tenant is copied from the agreement.
/// </summary>
/// <param name="blanketAgreementId">The owning agreement.</param>
/// <param name="lineNumber">The position of the line (one-based).</param>
/// <param name="description">The line description.</param>
/// <param name="targetQuantity">The committed quantity (not negative).</param>
/// <param name="unitPrice">The contract unit price before discount (not negative).</param>
/// <param name="taxRate">The VAT rate percentage (0 to 100).</param>
public sealed class BlanketAgreementLine(Guid blanketAgreementId, int lineNumber, string description, decimal targetQuantity, decimal unitPrice, decimal taxRate)
    : BaseEnterpriseEntity, ITenantEntity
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
    /// The unit of measure of a line created without one.
    /// </summary>
    public const string DefaultUom = "EA";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning agreement.
    /// </summary>
    public Guid BlanketAgreementId { get; } = blanketAgreementId;

    /// <summary>
    /// Gets the position of the line (one-based).
    /// </summary>
    public int LineNumber { get; } = lineNumber;

    /// <summary>
    /// Gets the linked product, when any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string UnitOfMeasure { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the committed quantity.
    /// </summary>
    public decimal TargetQuantity { get; } = targetQuantity >= 0m
        ? BlanketAgreementMath.Truncate(targetQuantity)
        : throw new ArgumentOutOfRangeException(nameof(targetQuantity), targetQuantity, "The quantity cannot be negative.");

    /// <summary>
    /// Gets the quantity called off so far.
    /// </summary>
    public decimal CalledOffQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity delivered so far (owned by the delivery slice).
    /// </summary>
    public decimal DeliveredQuantity { get; }

    /// <summary>
    /// Gets the contract unit price before discount.
    /// </summary>
    public decimal UnitPrice { get; } = unitPrice >= 0m
        ? BlanketAgreementMath.Truncate(unitPrice)
        : throw new ArgumentOutOfRangeException(nameof(unitPrice), unitPrice, "The unit price cannot be negative.");

    /// <summary>
    /// Gets the discount percentage (0 to 100).
    /// </summary>
    public decimal DiscountPercent { get; private set; }

    /// <summary>
    /// Gets the VAT rate percentage.
    /// </summary>
    public decimal TaxRate { get; } = taxRate is >= 0m and <= 100m
        ? BlanketAgreementMath.Truncate(taxRate)
        : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The tax rate must be between 0 and 100.");

    /// <summary>
    /// Gets the committed amount of the line.
    /// </summary>
    public decimal TargetAmount { get; private set; }

    /// <summary>
    /// Gets the amount called off so far.
    /// </summary>
    public decimal CalledOffAmount { get; private set; }

    /// <summary>
    /// Gets the delivery schedule, a JSON array as the request sent it.
    /// </summary>
    public string? DeliverySchedule { get; private set; }

    /// <summary>
    /// Gets the unit price after the discount.
    /// </summary>
    public decimal NetUnitPrice => BlanketAgreementMath.NetUnitPrice(UnitPrice, DiscountPercent);

    /// <summary>
    /// Gets the quantity not called off yet, never negative (an over-release within tolerance reads as zero).
    /// </summary>
    public decimal RemainingQuantity => BlanketAgreementMath.FloorZero(BlanketAgreementMath.Truncate(TargetQuantity - CalledOffQuantity));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the line to a product.
    /// </summary>
    /// <param name="productId">The product, or <see langword="null"/>.</param>
    public void SetProduct(Guid? productId) => ProductId = productId;

    /// <summary>
    /// Sets the unit of measure.
    /// </summary>
    /// <param name="uom">The unit, or <see langword="null"/> to restore the default.</param>
    public void SetUom(string? uom) => UnitOfMeasure = CatalogText.Optional(uom, UomMaxLength, nameof(uom)) ?? DefaultUom;

    /// <summary>
    /// Stores the discount and the committed amount of the line.
    /// </summary>
    /// <param name="discountPercent">The discount percentage (0 to 100).</param>
    /// <param name="targetAmount">The committed amount (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">A value is out of range.</exception>
    public void SetCommitment(decimal discountPercent, decimal targetAmount)
    {
        if (discountPercent is < 0m or > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(discountPercent), discountPercent, "The discount must be between 0 and 100.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(targetAmount);
        DiscountPercent = BlanketAgreementMath.Truncate(discountPercent);
        TargetAmount = BlanketAgreementMath.Truncate(targetAmount);
    }

    /// <summary>
    /// Sets the delivery schedule.
    /// </summary>
    /// <param name="deliverySchedule">The JSON array, or <see langword="null"/>.</param>
    public void SetDeliverySchedule(string? deliverySchedule) => DeliverySchedule = string.IsNullOrWhiteSpace(deliverySchedule) ? null : deliverySchedule;

    /// <summary>
    /// Adds a call-off to the line.
    /// </summary>
    /// <param name="quantity">The quantity called off (not negative).</param>
    /// <param name="amount">The amount called off (not negative).</param>
    public void AddCalledOff(decimal quantity, decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        CalledOffQuantity = BlanketAgreementMath.Truncate(CalledOffQuantity + quantity);
        CalledOffAmount = BlanketAgreementMath.Truncate(CalledOffAmount + amount);
    }

    /// <summary>
    /// Gives a quantity back to the line (a cancelled call-off); nothing goes below zero.
    /// </summary>
    /// <param name="quantity">The quantity to give back (not negative).</param>
    /// <param name="amount">The amount to give back (not negative).</param>
    public void RestoreCalledOff(decimal quantity, decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        CalledOffQuantity = BlanketAgreementMath.FloorZero(BlanketAgreementMath.Truncate(CalledOffQuantity - quantity));
        CalledOffAmount = BlanketAgreementMath.FloorZero(BlanketAgreementMath.Truncate(CalledOffAmount - amount));
    }
}

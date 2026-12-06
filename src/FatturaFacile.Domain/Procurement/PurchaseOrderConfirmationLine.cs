// <copyright file="PurchaseOrderConfirmationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// One line of a supplier order confirmation (table "purchase_order_confirmation_lines"): what the order line asked for
/// next to what the supplier confirmed.
/// </summary>
/// <param name="purchaseOrderConfirmationId">The confirmation.</param>
/// <param name="purchaseOrderLineId">The confirmed order line.</param>
/// <param name="orderedQuantity">The quantity of the order line.</param>
/// <param name="confirmedQuantity">The quantity the supplier confirmed.</param>
/// <param name="orderedUnitPrice">The unit price of the order line.</param>
/// <param name="confirmedUnitPrice">The unit price the supplier confirmed.</param>
public sealed class PurchaseOrderConfirmationLine(
    Guid purchaseOrderConfirmationId,
    Guid purchaseOrderLineId,
    decimal orderedQuantity,
    decimal confirmedQuantity,
    decimal orderedUnitPrice,
    decimal confirmedUnitPrice)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the variance reason.
    /// </summary>
    public const int ReasonMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the confirmation.
    /// </summary>
    public Guid PurchaseOrderConfirmationId { get; } = purchaseOrderConfirmationId;

    /// <summary>
    /// Gets the confirmed order line.
    /// </summary>
    public Guid PurchaseOrderLineId { get; } = purchaseOrderLineId;

    /// <summary>
    /// Gets the quantity of the order line.
    /// </summary>
    public decimal OrderedQuantity { get; } = orderedQuantity;

    /// <summary>
    /// Gets the quantity the supplier confirmed.
    /// </summary>
    public decimal ConfirmedQuantity { get; } = confirmedQuantity;

    /// <summary>
    /// Gets the unit price of the order line.
    /// </summary>
    public decimal OrderedUnitPrice { get; } = orderedUnitPrice;

    /// <summary>
    /// Gets the unit price the supplier confirmed.
    /// </summary>
    public decimal ConfirmedUnitPrice { get; } = confirmedUnitPrice;

    /// <summary>
    /// Gets the delivery day the order asked for.
    /// </summary>
    public DateOnly? RequestedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the delivery day the supplier confirmed.
    /// </summary>
    public DateOnly? ConfirmedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the confirmed less the ordered quantity.
    /// </summary>
    public decimal QuantityVariance { get; private set; }

    /// <summary>
    /// Gets the quantity variance in base units.
    /// </summary>
    public decimal QuantityVarianceBase { get; private set; }

    /// <summary>
    /// Gets the confirmed less the ordered unit price.
    /// </summary>
    public decimal PriceVariance { get; private set; }

    /// <summary>
    /// Gets the price variance in percent of the ordered price.
    /// </summary>
    public decimal PriceVariancePercent { get; private set; }

    /// <summary>
    /// Gets the price variance times the confirmed quantity.
    /// </summary>
    public decimal LineTotalVariance { get; private set; }

    /// <summary>
    /// Gets the days the confirmed delivery day is after the requested one.
    /// </summary>
    public int DeliveryDelayDays { get; private set; }

    /// <summary>
    /// Gets the reason the supplier gave for a variance.
    /// </summary>
    public string? VarianceReason { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the variances of the line.
    /// </summary>
    /// <param name="variance">The variances.</param>
    public void ApplyVariance(ConfirmationLineVariance variance)
    {
        ArgumentNullException.ThrowIfNull(variance);
        RequestedDeliveryDate = variance.RequestedDeliveryDate;
        ConfirmedDeliveryDate = variance.ConfirmedDeliveryDate;
        QuantityVariance = variance.QuantityVariance;
        QuantityVarianceBase = variance.QuantityVarianceBase;
        PriceVariance = variance.PriceVariance;
        PriceVariancePercent = variance.PriceVariancePercent;
        LineTotalVariance = variance.LineTotalVariance;
        DeliveryDelayDays = variance.DeliveryDelayDays;
        VarianceReason = CatalogText.Optional(variance.Reason, ReasonMaxLength, nameof(variance));
    }
}

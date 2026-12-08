// <copyright file="RfqLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// A line of an RFQ.
/// </summary>
public sealed class RfqLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RfqLine"/> class.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="lineNumber">The position, from 1.</param>
    /// <param name="description">The description.</param>
    /// <param name="quantity">The quantity.</param>
    public RfqLine(Guid rfqId, int lineNumber, string description, decimal quantity)
    {
        RfqId = rfqId;
        LineNumber = lineNumber;
        Description = CatalogText.Required(description, 255, nameof(description));
        Quantity = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");
    }

    private RfqLine()
    {
        Description = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the RFQ.
    /// </summary>
    public Guid RfqId { get; }

    /// <summary>
    /// Gets the position.
    /// </summary>
    public int LineNumber { get; }

    /// <summary>
    /// Gets the source requisition line.
    /// </summary>
    public Guid? PurchaseRequisitionLineId { get; private set; }

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid? ItemId { get; private set; }

    /// <summary>
    /// Gets the custom item code.
    /// </summary>
    public string? CustomItemCode { get; private set; }

    /// <summary>
    /// Gets the internal SKU.
    /// </summary>
    public string? InternalSku { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the technical specifications.
    /// </summary>
    public string? TechnicalSpecifications { get; private set; }

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    public decimal Quantity { get; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = "PCS";

    /// <summary>
    /// Gets the target unit price.
    /// </summary>
    public decimal? TargetUnitPrice { get; private set; }

    /// <summary>
    /// Gets the requested delivery date.
    /// </summary>
    public DateOnly? RequiredByDate { get; private set; }

    /// <summary>
    /// Gets the winning supplier.
    /// </summary>
    public Guid? AwardedSupplierId { get; private set; }

    /// <summary>
    /// Gets the winning bid line.
    /// </summary>
    public Guid? AwardedBidLineId { get; private set; }

    /// <summary>
    /// Gets the generated purchase order.
    /// </summary>
    public Guid? GeneratedPurchaseOrderId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the optional details.
    /// </summary>
    /// <param name="details">The details.</param>
    public void SetDetails(RfqLineDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        PurchaseRequisitionLineId = details.RequisitionLineId;
        ItemId = details.ItemId;
        CustomItemCode = CatalogText.Optional(details.CustomItemCode, 100, nameof(details));
        InternalSku = CatalogText.Optional(details.Sku, 100, nameof(details)) ?? CustomItemCode;
        TechnicalSpecifications = CatalogText.Optional(details.Specifications, 5000, nameof(details));
        Uom = CatalogText.Required(details.Uom, 20, nameof(details));
        TargetUnitPrice = details.TargetUnitPrice;
        RequiredByDate = details.RequiredBy;
    }

    /// <summary>
    /// Records the award of the line.
    /// </summary>
    /// <param name="supplierId">The winning supplier.</param>
    /// <param name="bidLineId">The winning bid line.</param>
    /// <param name="orderId">The generated order.</param>
    public void Award(Guid supplierId, Guid bidLineId, Guid orderId)
    {
        AwardedSupplierId = supplierId;
        AwardedBidLineId = bidLineId;
        GeneratedPurchaseOrderId = orderId;
    }
}

// <copyright file="PurchaseRequisitionLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// A line of a purchase requisition with its conversion and sourcing progress.
/// </summary>
public sealed class PurchaseRequisitionLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PurchaseRequisitionLine"/> class.
    /// </summary>
    /// <param name="requisitionId">The requisition.</param>
    /// <param name="lineNumber">The position, from 1.</param>
    /// <param name="description">The description.</param>
    /// <param name="quantity">The requested quantity.</param>
    public PurchaseRequisitionLine(Guid requisitionId, int lineNumber, string description, decimal quantity)
    {
        PurchaseRequisitionId = requisitionId;
        LineNumber = lineNumber;
        Description = CatalogText.Required(description, 1000, nameof(description));
        Quantity = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");
    }

    private PurchaseRequisitionLine()
    {
        Description = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the requisition.
    /// </summary>
    public Guid PurchaseRequisitionId { get; }

    /// <summary>
    /// Gets the position.
    /// </summary>
    public int LineNumber { get; }

    /// <summary>
    /// Gets the item type.
    /// </summary>
    public string ItemType { get; private set; } = RequisitionLineStatuses.FreeText;

    /// <summary>
    /// Gets the catalog item.
    /// </summary>
    public Guid? CatalogItemId { get; private set; }

    /// <summary>
    /// Gets the supplier catalog entry.
    /// </summary>
    public Guid? SupplierCatalogId { get; private set; }

    /// <summary>
    /// Gets the suggested supplier.
    /// </summary>
    public Guid? SuggestedSupplierId { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the requested quantity.
    /// </summary>
    public decimal Quantity { get; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string UnitOfMeasure { get; private set; } = "PCS";

    /// <summary>
    /// Gets the estimated unit price.
    /// </summary>
    public decimal EstimatedUnitPrice { get; private set; }

    /// <summary>
    /// Gets the estimated line total.
    /// </summary>
    public decimal EstimatedLineTotal { get; private set; }

    /// <summary>
    /// Gets the cost center of the line.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the project of the line.
    /// </summary>
    public Guid? ProjectId { get; private set; }

    /// <summary>
    /// Gets the converted quantity.
    /// </summary>
    public decimal ConvertedQuantity { get; private set; }

    /// <summary>
    /// Gets the conversion status.
    /// </summary>
    public string ConversionStatus { get; private set; } = RequisitionLineStatuses.Unconverted;

    /// <summary>
    /// Gets the quantity locked by RFQs.
    /// </summary>
    public decimal QuantityQuoted { get; private set; }

    /// <summary>
    /// Gets the ordered quantity.
    /// </summary>
    public decimal QuantityOrdered { get; private set; }

    /// <summary>
    /// Gets the sourcing status.
    /// </summary>
    public string SourcingStatus { get; private set; } = RequisitionLineStatuses.Open;

    /// <summary>
    /// Gets the quantity still convertible.
    /// </summary>
    public decimal RemainingConvertibleQuantity => Math.Max(0m, Math.Round(Quantity - ConvertedQuantity, 4, MidpointRounding.AwayFromZero));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the item and pricing details.
    /// </summary>
    /// <param name="details">The details.</param>
    public void SetDetails(RequisitionLineDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        ItemType = details.ItemType;
        CatalogItemId = details.CatalogItemId;
        SupplierCatalogId = details.SupplierCatalogId;
        SuggestedSupplierId = details.SuggestedSupplierId;
        UnitOfMeasure = CatalogText.Required(details.UnitOfMeasure, 32, nameof(details));
        EstimatedUnitPrice = details.UnitPrice;
        EstimatedLineTotal = details.LineTotal;
        CostCenterId = details.CostCenterId;
        ProjectId = details.ProjectId;
    }

    /// <summary>
    /// Adds a converted quantity and recomputes the conversion status.
    /// </summary>
    /// <param name="added">The converted quantity.</param>
    /// <param name="ordered">Whether the conversion is an order (then the ordered quantity and sourcing status follow).</param>
    public void AddConverted(decimal added, bool ordered)
    {
        ConvertedQuantity += added;
        ConversionStatus = RequisitionLineStatuses.Conversion(Quantity, ConvertedQuantity);
        if (ordered)
        {
            QuantityOrdered += added;
            SourcingStatus = StatusMatch.Is(ConversionStatus, RequisitionLineStatuses.FullyConverted) ? RequisitionLineStatuses.Ordered : RequisitionLineStatuses.PartiallyOrdered;
        }
    }

    /// <summary>
    /// Locks a quantity for an RFQ.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    public void LockForRfq(decimal quantity)
    {
        QuantityQuoted += quantity;
        SourcingStatus = RequisitionLineStatuses.InQuotation;
    }

    /// <summary>
    /// Releases a quantity locked by an RFQ.
    /// </summary>
    /// <param name="quantity">The quantity.</param>
    public void ReleaseFromRfq(decimal quantity)
    {
        QuantityQuoted = Math.Max(0m, QuantityQuoted - quantity);
        var pending = QuantityQuoted > 0m ? RequisitionLineStatuses.InQuotation : RequisitionLineStatuses.Open;
        SourcingStatus = QuantityOrdered >= Quantity ? RequisitionLineStatuses.Ordered : pending;
    }

    /// <summary>
    /// Marks the quoted quantity as ordered after an RFQ award.
    /// </summary>
    /// <param name="quantity">The awarded quantity.</param>
    public void MarkOrdered(decimal quantity)
    {
        QuantityOrdered = Math.Min(Quantity, QuantityOrdered + quantity);
        SourcingStatus = RequisitionLineStatuses.Ordered;
    }
}

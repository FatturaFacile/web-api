// <copyright file="PurchaseOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A line of a purchase order of the procurement module (table "purchase_order_lines"). The tenant is copied from the order.
/// </summary>
/// <param name="purchaseOrderId">The owning order.</param>
/// <param name="lineNumber">The position of the line, starting at one.</param>
/// <param name="description">The line description.</param>
/// <param name="quantityOrdered">The ordered quantity (greater than zero).</param>
public sealed class PurchaseOrderLine(Guid purchaseOrderId, int lineNumber, string description, decimal quantityOrdered) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The maximum length of a unit of measure.
    /// </summary>
    public const int UomMaxLength = 20;

    /// <summary>
    /// The unit of measure of a line that names none.
    /// </summary>
    public const string DefaultUom = "PCE";

    /// <summary>
    /// The tax rate of a line that names none.
    /// </summary>
    public const decimal DefaultTaxRate = 22m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the position of the line, starting at one.
    /// </summary>
    public int LineNumber { get; } = lineNumber > 0
        ? lineNumber
        : throw new ArgumentOutOfRangeException(nameof(lineNumber), lineNumber, "The line number must be greater than zero.");

    /// <summary>
    /// Gets the catalogue entry of the item.
    /// </summary>
    public Guid? SupplierCatalogId { get; private set; }

    /// <summary>
    /// Gets the agreement line the order line releases.
    /// </summary>
    public Guid? SupplierContractLineId { get; private set; }

    /// <summary>
    /// Gets the sales order line of a dropshipment.
    /// </summary>
    public Guid? SalesOrderLineId { get; private set; }

    /// <summary>
    /// Gets the line of the document the order line was generated from.
    /// </summary>
    public Guid? SourceLineId { get; private set; }

    /// <summary>
    /// Gets the line of the request for quotation the order line was awarded from.
    /// </summary>
    public Guid? RfqLineId { get; private set; }

    /// <summary>
    /// Gets the supplier bid line the order line was awarded from.
    /// </summary>
    public Guid? SupplierBidLineId { get; private set; }

    /// <summary>
    /// Gets the cost center of the line.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the project of the line.
    /// </summary>
    public Guid? ProjectId { get; private set; }

    /// <summary>
    /// Gets the line description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the ordered quantity.
    /// </summary>
    public decimal QuantityOrdered { get; private set; } = quantityOrdered > 0
        ? quantityOrdered
        : throw new ArgumentOutOfRangeException(nameof(quantityOrdered), quantityOrdered, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the quantity received.
    /// </summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>
    /// Gets the quantity invoiced.
    /// </summary>
    public decimal QuantityInvoiced { get; }

    /// <summary>
    /// Gets the quantity cancelled.
    /// </summary>
    public decimal QuantityCancelled { get; }

    /// <summary>
    /// Gets the quantity returned to the supplier.
    /// </summary>
    public decimal QuantityReturned { get; private set; }

    /// <summary>
    /// Gets the quantity received in base units.
    /// </summary>
    public decimal QuantityBaseReceived { get; private set; }

    /// <summary>
    /// Gets the quantity the supplier confirmed, when it did.
    /// </summary>
    public decimal? QuantityConfirmed { get; private set; }

    /// <summary>
    /// Gets the unit of measure the line is ordered in.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the base stock unit.
    /// </summary>
    public string? BaseUom { get; private set; }

    /// <summary>
    /// Gets the factor that turns one order unit into base units.
    /// </summary>
    public decimal UomConversionFactor { get; private set; } = 1m;

    /// <summary>
    /// Gets the ordered quantity in base units.
    /// </summary>
    public decimal QuantityBaseOrdered { get; private set; }

    /// <summary>
    /// Gets the cascading discounts as a JSON list of percentages.
    /// </summary>
    public string? DiscountCascade { get; private set; }

    /// <summary>
    /// Gets the single percentage equal to the discount cascade.
    /// </summary>
    public decimal DiscountPercentEffective { get; private set; }

    /// <summary>
    /// Gets the unit price after the discounts.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Gets the unit price before the discounts, when known.
    /// </summary>
    public decimal? ListUnitPrice { get; private set; }

    /// <summary>
    /// Gets the weight of one unit, when known.
    /// </summary>
    public decimal? UnitWeight { get; private set; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public decimal TaxRate { get; private set; } = DefaultTaxRate;

    /// <summary>
    /// Gets the net amount of the line.
    /// </summary>
    public decimal LineNetAmount { get; private set; }

    /// <summary>
    /// Gets the tax amount of the line.
    /// </summary>
    public decimal LineTaxAmount { get; private set; }

    /// <summary>
    /// Gets the total amount of the line.
    /// </summary>
    public decimal LineTotalAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether nothing more is expected on the line.
    /// </summary>
    public bool IsClosed { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line must be received before it is invoiced.
    /// </summary>
    public bool ReceiptRequired { get; } = true;

    /// <summary>
    /// Gets the day the line is expected to be delivered.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the day the supplier confirmed for the line.
    /// </summary>
    public DateOnly? ConfirmedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the day the supplier promised for the line.
    /// </summary>
    public DateOnly? PromisedDeliveryDate { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the line to the catalogue entry and the agreement line it was priced from.
    /// </summary>
    /// <param name="supplierCatalogId">The catalogue entry, or <see langword="null"/>.</param>
    /// <param name="supplierContractLineId">The agreement line, or <see langword="null"/>.</param>
    public void LinkSources(Guid? supplierCatalogId, Guid? supplierContractLineId)
    {
        SupplierCatalogId = supplierCatalogId;
        SupplierContractLineId = supplierContractLineId;
    }

    /// <summary>
    /// Sets the dimensions and the origin of the line.
    /// </summary>
    /// <param name="costCenterId">The cost center, or <see langword="null"/>.</param>
    /// <param name="projectId">The project, or <see langword="null"/>.</param>
    /// <param name="salesOrderLineId">The sales order line of a dropshipment, or <see langword="null"/>.</param>
    /// <param name="sourceLineId">The line of the source document, or <see langword="null"/>.</param>
    public void SetOrigin(Guid? costCenterId, Guid? projectId, Guid? salesOrderLineId, Guid? sourceLineId)
    {
        CostCenterId = costCenterId;
        ProjectId = projectId;
        SalesOrderLineId = salesOrderLineId;
        SourceLineId = sourceLineId;
    }

    /// <summary>
    /// Links the line to the request for quotation line and the bid line it was awarded from.
    /// </summary>
    /// <param name="rfqLineId">The request for quotation line.</param>
    /// <param name="supplierBidLineId">The supplier bid line.</param>
    public void LinkRfqLine(Guid rfqLineId, Guid supplierBidLineId)
    {
        RfqLineId = rfqLineId;
        SupplierBidLineId = supplierBidLineId;
    }

    /// <summary>
    /// Sets the day the line is expected to be delivered.
    /// </summary>
    /// <param name="day">The day, or <see langword="null"/>.</param>
    public void SetExpectedDelivery(DateOnly? day) => ExpectedDeliveryDate = day;

    /// <summary>
    /// Stores the priced terms of the line.
    /// </summary>
    /// <param name="terms">The terms.</param>
    public void ApplyTerms(PurchaseOrderLineTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Uom = CatalogText.Required(terms.Uom, UomMaxLength, nameof(terms));
        BaseUom = CatalogText.Required(terms.BaseUom, UomMaxLength, nameof(terms));
        UomConversionFactor = terms.UomConversionFactor;
        QuantityBaseOrdered = terms.QuantityBaseOrdered;
        DiscountCascade = terms.DiscountCascade;
        DiscountPercentEffective = terms.DiscountPercentEffective;
        UnitPrice = terms.UnitPrice;
        ListUnitPrice = terms.ListUnitPrice;
        UnitWeight = terms.UnitWeight;
        TaxRate = terms.TaxRate;
        LineNetAmount = terms.LineNetAmount;
        LineTaxAmount = terms.LineTaxAmount;
        LineTotalAmount = terms.LineTotalAmount;
    }

    /// <summary>
    /// Applies the confirmation of the supplier to the line: the confirmed quantity and the delivery day it promised.
    /// </summary>
    /// <param name="confirmedQuantity">The confirmed quantity.</param>
    /// <param name="day">The confirmed delivery day, or <see langword="null"/>.</param>
    public void ApplyConfirmation(decimal confirmedQuantity, DateOnly? day)
    {
        QuantityConfirmed = confirmedQuantity;
        ConfirmedDeliveryDate = day;
        PromisedDeliveryDate = day;
    }

    /// <summary>
    /// Replaces the price of the line by the confirmed one: it is the final net price, so the discount cascade no longer applies.
    /// </summary>
    /// <param name="price">The confirmed unit price.</param>
    /// <param name="net">The net amount of the line.</param>
    /// <param name="tax">The tax amount of the line.</param>
    public void Reprice(decimal price, decimal net, decimal tax)
    {
        UnitPrice = price;
        ListUnitPrice = price;
        DiscountCascade = null;
        DiscountPercentEffective = 0m;
        LineNetAmount = net;
        LineTaxAmount = tax;
        LineTotalAmount = net + tax;
    }

    /// <summary>Replaces the ordered quantity after the buyer accepted a change of the supplier.</summary>
    /// <param name="quantity">The new quantity, above zero.</param>
    /// <param name="quantityBase">The same quantity in the base unit.</param>
    /// <param name="closed">Whether nothing is left to receive.</param>
    public void Amend(decimal quantity, decimal quantityBase, bool closed)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        QuantityOrdered = quantity;
        QuantityBaseOrdered = quantityBase;
        IsClosed = closed;
    }

    /// <summary>Replaces the net price and the amounts of the line, keeping its discount cascade.</summary>
    /// <param name="price">The net unit price.</param>
    /// <param name="listPrice">The list price the net price derives from.</param>
    /// <param name="net">The net amount of the line.</param>
    /// <param name="tax">The tax amount of the line.</param>
    public void Revalue(decimal price, decimal? listPrice, decimal net, decimal tax)
    {
        UnitPrice = price;
        ListUnitPrice = listPrice;
        LineNetAmount = net;
        LineTaxAmount = tax;
        LineTotalAmount = net + tax;
    }

    /// <summary>
    /// Stores the quantity received so far.
    /// </summary>
    /// <param name="received">The total quantity received.</param>
    /// <param name="receivedBase">The total quantity received in base units.</param>
    /// <param name="closed">Whether nothing more is expected on the line.</param>
    public void RecordReceived(decimal received, decimal receivedBase, bool closed)
    {
        QuantityReceived = received;
        QuantityBaseReceived = receivedBase;
        IsClosed = closed;
    }

    /// <summary>
    /// Records goods sent back to the supplier: a credit return counts as returned, a replacement return reopens the quantity.
    /// </summary>
    /// <param name="quantity">The quantity returned.</param>
    /// <param name="credit"><see langword="true"/> for a credit return, <see langword="false"/> for a replacement.</param>
    public void RecordReturned(decimal quantity, bool credit)
    {
        if (credit)
        {
            QuantityReturned += quantity;
            return;
        }

        QuantityReceived -= quantity;
        IsClosed = false;
    }
}

// <copyright file="RmaAuthorizationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// A product line of an RMA authorisation (Laravel "RmaAuthorizationLine", table "rma_engine_authorization_lines"), tied to the line of
/// the original sale. The quantities are asked by the customer, approved by customer service and received by the warehouse.
/// </summary>
/// <param name="rmaId">The return.</param>
/// <param name="productId">The product.</param>
/// <param name="description">The description.</param>
/// <param name="requestedQty">The quantity the customer asks to return.</param>
/// <param name="unitPrice">The price per unit the customer paid, net of VAT.</param>
/// <param name="taxRate">The VAT rate.</param>
/// <param name="returnReasonCode">The reason the line comes back.</param>
public sealed class RmaAuthorizationLine(Guid rmaId, Guid productId, string description, decimal requestedQty, decimal unitPrice, decimal taxRate, string returnReasonCode) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the description.</summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>The maximum length of a lot or serial number.</summary>
    public const int IdentifierMaxLength = 80;

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return.</summary>
    public Guid RmaId { get; } = rmaId;

    /// <summary>Gets the invoice line of the original sale.</summary>
    public Guid? OriginalInvoiceLineId { get; private set; }

    /// <summary>Gets the sales order line of the original sale.</summary>
    public Guid? OriginalOrderLineId { get; private set; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; } = productId;

    /// <summary>Gets the description.</summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>Gets the supplier of the lot.</summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>Gets the stock lot or the serial number record the line refers to.</summary>
    public Guid? LotOrSerialId { get; private set; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the quantity the customer asks to return.</summary>
    public decimal RequestedQty { get; } = requestedQty > 0 ? requestedQty : throw new ArgumentOutOfRangeException(nameof(requestedQty), requestedQty, "The quantity must be greater than zero.");

    /// <summary>Gets the quantity customer service approved.</summary>
    public decimal ApprovedQty { get; private set; }

    /// <summary>Gets the quantity the warehouse received.</summary>
    public decimal ReceivedQty { get; private set; }

    /// <summary>Gets the price per unit the customer paid, net of VAT.</summary>
    public decimal UnitPrice { get; } = unitPrice >= 0 ? unitPrice : throw new ArgumentOutOfRangeException(nameof(unitPrice), unitPrice, "The unit price cannot be negative.");

    /// <summary>Gets the VAT rate.</summary>
    public decimal TaxRate { get; } = taxRate is >= 0 and <= 100 ? taxRate : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The tax rate must be between 0 and 100.");

    /// <summary>Gets why the line comes back.</summary>
    public string ReturnReasonCode { get; } = CatalogText.Required(returnReasonCode, 30, nameof(returnReasonCode));

    /// <summary>Gets the restocking fee, in percent of the refund.</summary>
    public decimal RestockingFeePercent { get; private set; }

    /// <summary>Gets the photos of the line, as JSON.</summary>
    public string? PhotoAttachments { get; private set; }

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the line of the original sale.
    /// </summary>
    /// <param name="invoiceLineId">The invoice line.</param>
    /// <param name="orderLineId">The sales order line.</param>
    public void SetSources(Guid? invoiceLineId, Guid? orderLineId)
    {
        OriginalInvoiceLineId = invoiceLineId;
        OriginalOrderLineId = orderLineId;
    }

    /// <summary>
    /// Sets the traceability of the returned goods.
    /// </summary>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="lotOrSerialId">The stock lot or serial record.</param>
    /// <param name="supplierId">The supplier of the lot.</param>
    public void SetTraceability(string? lotNumber, string? serialNumber, Guid? lotOrSerialId, Guid? supplierId)
    {
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        LotOrSerialId = lotOrSerialId;
        SupplierId = supplierId;
    }

    /// <summary>
    /// Sets the restocking fee and the photos of the line.
    /// </summary>
    /// <param name="feePercent">The restocking fee, in percent.</param>
    /// <param name="photos">The photos, as JSON.</param>
    /// <exception cref="ArgumentOutOfRangeException">The fee is not between 0 and 100.</exception>
    public void SetTerms(decimal feePercent, string? photos)
    {
        RestockingFeePercent = feePercent is >= 0 and <= 100 ? feePercent : throw new ArgumentOutOfRangeException(nameof(feePercent), feePercent, "The fee must be between 0 and 100.");
        PhotoAttachments = photos;
    }

    /// <summary>
    /// Approves a quantity of the line.
    /// </summary>
    /// <param name="quantity">The approved quantity, from zero to the requested one.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is negative or above the requested one.</exception>
    public void Approve(decimal quantity) =>
        ApprovedQty = quantity >= 0 && quantity <= RequestedQty
            ? quantity
            : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The approved quantity cannot be negative or above the requested one.");

    /// <summary>
    /// Records the quantity the warehouse received.
    /// </summary>
    /// <param name="quantity">The received quantity, from zero to the approved one.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is negative or above the approved one.</exception>
    public void RecordReceipt(decimal quantity) =>
        ReceivedQty = quantity >= 0 && quantity <= ApprovedQty
            ? quantity
            : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The received quantity cannot be negative or above the approved one.");
}

// <copyright file="CustomerReturnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A line of a customer return: the product, the quantity asked and the quantities received and inspected (table
/// "returns_customer_return_lines"; Laravel "CustomerReturnLine").
/// </summary>
/// <param name="customerReturnId">The return.</param>
/// <param name="productId">The product.</param>
/// <param name="description">The description.</param>
/// <param name="quantity">The quantity asked to return.</param>
/// <param name="unitPrice">The unit price of the sale, after discount.</param>
/// <param name="taxRate">The VAT rate of the sale.</param>
public sealed class CustomerReturnLine(Guid customerReturnId, Guid productId, string description, decimal quantity, decimal unitPrice, decimal taxRate)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the description.</summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>The maximum length of a serial or lot number.</summary>
    public const int IdentifierMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return.</summary>
    public Guid CustomerReturnId { get; } = customerReturnId;

    /// <summary>Gets the invoice line the goods were sold with.</summary>
    public Guid? InvoiceItemId { get; private set; }

    /// <summary>Gets the delivery note line the goods were delivered with.</summary>
    public Guid? DeliveryNoteItemId { get; private set; }

    /// <summary>Gets the sales order line of the goods.</summary>
    public Guid? SalesOrderItemId { get; private set; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; } = productId;

    /// <summary>Gets the description.</summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>Gets the quantity asked to return.</summary>
    public decimal Quantity { get; } = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>Gets the quantity that arrived.</summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>Gets the quantity that was inspected.</summary>
    public decimal QuantityInspected { get; private set; }

    /// <summary>Gets the unit price of the sale, after discount.</summary>
    public decimal UnitPrice { get; } = unitPrice >= 0 ? unitPrice : throw new ArgumentOutOfRangeException(nameof(unitPrice), unitPrice, "The unit price cannot be negative.");

    /// <summary>Gets the VAT rate of the sale.</summary>
    public decimal TaxRate { get; } = taxRate is >= 0 and <= 100 ? taxRate : throw new ArgumentOutOfRangeException(nameof(taxRate), taxRate, "The tax rate must be between 0 and 100.");

    /// <summary>Gets the serial number of the unit.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the lot number of the batch.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the reason code of the line.</summary>
    public string? ReasonCode { get; private set; }

    /// <summary>Gets the grade given at the inspection.</summary>
    public string? Grade { get; private set; }

    /// <summary>Gets what is done with the goods after the inspection.</summary>
    public string? Disposition { get; private set; }

    /// <summary>Gets the photos of the goods, as a JSON array of addresses.</summary>
    public string? PhotoUrlsJson { get; private set; }

    /// <summary>Gets the notes of the inspection.</summary>
    public string? InspectionNotes { get; private set; }

    /// <summary>Gets the stock movement that brought the goods back.</summary>
    public Guid? StockMovementId { get; private set; }

    /// <summary>Gets the addresses of the photos of the goods.</summary>
    public IReadOnlyList<string> PhotoUrls => ReturnPhotoUrls.Read(PhotoUrlsJson);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the lines of the source documents the line comes from.
    /// </summary>
    /// <param name="invoiceItemId">The invoice line.</param>
    /// <param name="deliveryNoteItemId">The delivery note line.</param>
    /// <param name="salesOrderItemId">The sales order line.</param>
    public void SetSources(Guid? invoiceItemId, Guid? deliveryNoteItemId, Guid? salesOrderItemId)
    {
        InvoiceItemId = invoiceItemId;
        DeliveryNoteItemId = deliveryNoteItemId;
        SalesOrderItemId = salesOrderItemId;
    }

    /// <summary>
    /// Sets the unit, the reason and the photos.
    /// </summary>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="reasonCode">The reason code.</param>
    /// <param name="photoUrls">The addresses of the photos.</param>
    public void SetDetails(string? serialNumber, string? lotNumber, string? reasonCode, IReadOnlyList<string>? photoUrls)
    {
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
        ReasonCode = CatalogText.Optional(reasonCode, ReturnReasonCode.CodeMaxLength, nameof(reasonCode));
        PhotoUrlsJson = ReturnPhotoUrls.Write(photoUrls);
    }

    /// <summary>
    /// Records the quantity that arrived.
    /// </summary>
    /// <param name="received">The quantity, from zero to the quantity asked.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is negative or above the quantity asked.</exception>
    public void RecordReceipt(decimal received)
    {
        QuantityReceived = received >= 0 && received <= Quantity
            ? received
            : throw new ArgumentOutOfRangeException(nameof(received), received, "The quantity received cannot be negative or above the quantity asked.");
    }

    /// <summary>
    /// Records the grading of the goods of the line at the returns bench.
    /// </summary>
    /// <param name="quantityInspected">The quantity inspected.</param>
    /// <param name="grade">The grade.</param>
    /// <param name="disposition">What is done with the goods.</param>
    /// <param name="stockMovementId">The stock movement of the goods.</param>
    /// <param name="inspectionNotes">The notes of the inspector.</param>
    public void RecordInspection(decimal quantityInspected, string grade, string disposition, Guid? stockMovementId, string? inspectionNotes)
    {
        QuantityInspected = quantityInspected;
        Grade = CatalogText.Required(grade, 32, nameof(grade));
        Disposition = CatalogText.Required(disposition, 32, nameof(disposition));
        StockMovementId = stockMovementId;
        InspectionNotes = CatalogText.Optional(inspectionNotes, CustomerReturn.NotesMaxLength, nameof(inspectionNotes));
    }
}

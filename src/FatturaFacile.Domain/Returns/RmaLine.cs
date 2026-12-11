// <copyright file="RmaLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A line of a return authorisation: the product, the quantity asked and the quantities received and inspected, with the
/// disposition decided at the inspection (table "returns_rma_lines"; Laravel "RmaLine").
/// </summary>
/// <param name="rmaId">The return.</param>
/// <param name="productId">The product.</param>
/// <param name="description">The description.</param>
/// <param name="quantity">The quantity asked to return.</param>
/// <param name="unitPrice">The unit price of the sale, after discount.</param>
public sealed class RmaLine(Guid rmaId, Guid productId, string description, decimal quantity, decimal unitPrice) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the description.</summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>The maximum length of a serial or lot number.</summary>
    public const int IdentifierMaxLength = 100;

    /// <summary>The maximum length of the notes of the inspection.</summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return.</summary>
    public Guid RmaId { get; } = rmaId;

    /// <summary>Gets the invoice line the goods were sold with.</summary>
    public Guid? InvoiceItemId { get; private set; }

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

    /// <summary>Gets the serial number of the unit.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the lot number of the batch.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the reason code of the line.</summary>
    public string? ReasonCode { get; private set; }

    /// <summary>Gets what is done with the goods after the inspection (see <see cref="RmaDispositions"/>).</summary>
    public string? Disposition { get; private set; }

    /// <summary>Gets the warehouse the goods were put in at the inspection.</summary>
    public Guid? DispositionWarehouseId { get; private set; }

    /// <summary>Gets the supplier the goods go back to.</summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>Gets the notes of the inspection.</summary>
    public string? InspectionNotes { get; private set; }

    /// <summary>Gets the stock movement that put the goods in the warehouse.</summary>
    public Guid? StockMovementId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the lines of the source documents the line comes from.
    /// </summary>
    /// <param name="invoiceItemId">The invoice line.</param>
    /// <param name="salesOrderItemId">The sales order line.</param>
    public void SetSources(Guid? invoiceItemId, Guid? salesOrderItemId)
    {
        InvoiceItemId = invoiceItemId;
        SalesOrderItemId = salesOrderItemId;
    }

    /// <summary>
    /// Sets the unit and the reason.
    /// </summary>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="reasonCode">The reason code.</param>
    public void SetDetails(string? serialNumber, string? lotNumber, string? reasonCode)
    {
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
        ReasonCode = CatalogText.Optional(reasonCode, ReturnReasonCode.CodeMaxLength, nameof(reasonCode));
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
    /// Records the inspection of the line.
    /// </summary>
    /// <param name="inspected">The quantity inspected, above zero and not above the quantity received.</param>
    /// <param name="disposition">What is done with the goods (see <see cref="RmaDispositions"/>).</param>
    /// <param name="supplierId">The supplier the goods go back to.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="warehouseId">The warehouse the goods were put in.</param>
    /// <param name="stockMovementId">The stock movement of the goods.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is out of range or the disposition is unknown.</exception>
    public void RecordInspection(decimal inspected, string disposition, Guid? supplierId, string? notes, Guid? warehouseId, Guid? stockMovementId)
    {
        if (inspected <= 0 || inspected > QuantityReceived)
        {
            throw new ArgumentOutOfRangeException(nameof(inspected), inspected, "The quantity inspected must be above zero and not above the quantity received.");
        }

        if (!RmaDispositions.All.Contains(disposition, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(disposition), disposition, "Unknown disposition.");
        }

        QuantityInspected = inspected;
        Disposition = disposition;
        SupplierId = string.Equals(disposition, RmaDispositions.ReturnToSupplier, StringComparison.Ordinal) ? supplierId : null;
        InspectionNotes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        DispositionWarehouseId = warehouseId;
        StockMovementId = stockMovementId;
    }
}

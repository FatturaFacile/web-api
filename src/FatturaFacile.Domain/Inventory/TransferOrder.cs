// <copyright file="TransferOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A transfer of stock from one warehouse to another (table "transfer_orders"). Shipping moves the stock out of the source bins into
/// the transit bin of the destination warehouse (stock in transit: still owned and valued, not available to orders); receiving moves
/// it from transit into the destination bins in one or more receipts.
/// </summary>
/// <param name="transferNumber">The number of the order.</param>
/// <param name="sourceWarehouseId">The warehouse the stock leaves.</param>
/// <param name="destinationWarehouseId">The warehouse the stock goes to.</param>
/// <param name="purpose">The purpose of the transfer.</param>
public sealed class TransferOrder(string transferNumber, Guid sourceWarehouseId, Guid destinationWarehouseId, string purpose) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of an order that waits for the manager.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The status of an order signed off and ready to ship.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The status of an order whose stock is on the transit bin.
    /// </summary>
    public const string InTransit = "in_transit";

    /// <summary>
    /// The status of an order that has been received in part.
    /// </summary>
    public const string PartiallyReceived = "partially_received";

    /// <summary>
    /// The status of an order received with nothing missing or damaged.
    /// </summary>
    public const string Received = "received";

    /// <summary>
    /// The status of an order received with shortages or damage that wait for a manager.
    /// </summary>
    public const string DiscrepancyPending = "discrepancy_pending";

    /// <summary>
    /// The status of an order that is finished.
    /// </summary>
    public const string Closed = "closed";

    /// <summary>
    /// The status of an order that never moved stock.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The purpose of a transfer between two warehouses.
    /// </summary>
    public const string InterWarehouse = "inter_warehouse";

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Gets every status an order can have.
    /// </summary>
    public static readonly IReadOnlyList<string> Statuses = [Draft, Approved, InTransit, PartiallyReceived, Received, DiscrepancyPending, Closed, Cancelled];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning company, if any.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the number of the order.
    /// </summary>
    public string TransferNumber { get; } = transferNumber;

    /// <summary>
    /// Gets the warehouse the stock leaves.
    /// </summary>
    public Guid SourceWarehouseId { get; } = sourceWarehouseId;

    /// <summary>
    /// Gets the warehouse the stock goes to.
    /// </summary>
    public Guid DestinationWarehouseId { get; } = destinationWarehouseId;

    /// <summary>
    /// Gets the transit bin the stock waits on while it travels, once shipped.
    /// </summary>
    public Guid? TransitBinId { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Draft;

    /// <summary>
    /// Gets the purpose of the transfer.
    /// </summary>
    public string Purpose { get; } = purpose;

    /// <summary>
    /// Gets a value indicating whether the two warehouses belong to different legal entities.
    /// </summary>
    public bool IsInterCompany { get; private set; }

    /// <summary>
    /// Gets the transport document of the shipment, if one was made.
    /// </summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>
    /// Gets the inter-company invoice, if one was made.
    /// </summary>
    public Guid? InterCompanyInvoiceId { get; private set; }

    /// <summary>
    /// Gets the day the stock is wanted at the destination, if any.
    /// </summary>
    public DateOnly? RequestedDate { get; private set; }

    /// <summary>
    /// Gets the notes, if any.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the manager that approved the order, if any.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets when the order was approved (UTC).
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the user that shipped the order, if any.
    /// </summary>
    public Guid? ShippedBy { get; private set; }

    /// <summary>
    /// Gets when the order was shipped (UTC).
    /// </summary>
    public DateTime? ShippedAt { get; private set; }

    /// <summary>
    /// Gets the user that received the order last, if any.
    /// </summary>
    public Guid? ReceivedBy { get; private set; }

    /// <summary>
    /// Gets when the receipt was completed (UTC).
    /// </summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>
    /// Gets when the order was closed (UTC).
    /// </summary>
    public DateTime? ClosedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the owning company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Fills in the request of the order.
    /// </summary>
    /// <param name="requestedDate">The day the stock is wanted.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="isInterCompany">Whether the two warehouses belong to different legal entities.</param>
    public void Request(DateOnly? requestedDate, string? notes, bool isInterCompany)
    {
        RequestedDate = requestedDate;
        Notes = notes;
        IsInterCompany = isInterCompany;
    }

    /// <summary>
    /// Links the documents the shipment produced.
    /// </summary>
    /// <param name="deliveryNoteId">The transport document.</param>
    /// <param name="interCompanyInvoiceId">The inter-company invoice.</param>
    public void LinkDocuments(Guid? deliveryNoteId, Guid? interCompanyInvoiceId)
    {
        DeliveryNoteId = deliveryNoteId;
        InterCompanyInvoiceId = interCompanyInvoiceId;
    }

    /// <summary>
    /// Determines whether the order has one of the statuses.
    /// </summary>
    /// <param name="statuses">The statuses.</param>
    /// <returns><see langword="true"/> when the status is one of them.</returns>
    public bool IsIn(params string[] statuses)
    {
        ArgumentNullException.ThrowIfNull(statuses);
        return statuses.Contains(Status, StringComparer.Ordinal);
    }

    /// <summary>
    /// Records the sign-off of a manager.
    /// </summary>
    /// <param name="userId">The manager.</param>
    /// <param name="at">When (UTC).</param>
    public void Approve(Guid? userId, DateTime at)
    {
        Status = Approved;
        ApprovedBy = userId;
        ApprovedAt = at;
    }

    /// <summary>
    /// Records that the stock left the source warehouse for the transit bin.
    /// </summary>
    /// <param name="transitBinId">The transit bin.</param>
    /// <param name="userId">The user that shipped.</param>
    /// <param name="at">When (UTC).</param>
    public void Ship(Guid transitBinId, Guid? userId, DateTime at)
    {
        Status = InTransit;
        TransitBinId = transitBinId;
        ShippedBy = userId;
        ShippedAt = at;
    }

    /// <summary>
    /// Records a receipt that leaves units still on their way.
    /// </summary>
    /// <param name="userId">The user that received.</param>
    public void ReceivePartially(Guid? userId)
    {
        Status = PartiallyReceived;
        ReceivedBy = userId;
    }

    /// <summary>
    /// Records the end of the receipts.
    /// </summary>
    /// <param name="hasDiscrepancies">Whether units are missing or damaged.</param>
    /// <param name="userId">The user that received.</param>
    /// <param name="at">When (UTC).</param>
    public void CompleteReceipt(bool hasDiscrepancies, Guid? userId, DateTime at)
    {
        Status = hasDiscrepancies ? DiscrepancyPending : Received;
        ReceivedAt = at;
        ReceivedBy = userId;
    }

    /// <summary>
    /// Closes the order.
    /// </summary>
    /// <param name="at">When (UTC).</param>
    public void Close(DateTime at)
    {
        Status = Closed;
        ClosedAt = at;
    }

    /// <summary>
    /// Cancels the order.
    /// </summary>
    public void Cancel() => Status = Cancelled;
}

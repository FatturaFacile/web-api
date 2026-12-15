// <copyright file="SalesReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A sales return, the reverse logistics of the sales cycle (table "sales_returns"): it refers to the delivery note or the
/// invoice the goods came with, line by line, and follows <see cref="SalesReturnStatus.Machine"/>.
/// </summary>
/// <param name="contactId">The customer contact.</param>
/// <param name="returnNumber">The number taken from the return series.</param>
/// <param name="date">The document date.</param>
/// <param name="reason">The reason of the return.</param>
public sealed class SalesReturn(Guid contactId, string returnNumber, DateOnly date, string reason) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The code of an invalid status change.
    /// </summary>
    public const string InvalidStatusTransitionCode = "invalid_sales_return_status_transition";

    /// <summary>
    /// The maximum length of the return number.
    /// </summary>
    public const int NumberMaxLength = 255;

    /// <summary>
    /// The maximum length of the reason a request may send.
    /// </summary>
    public const int ReasonMaxLength = 500;

    /// <summary>
    /// The maximum length of the notes a request may send.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The maximum length of the rejection reason a request may send.
    /// </summary>
    public const int RejectionReasonMaxLength = 1000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the number taken from the return series.
    /// </summary>
    public string ReturnNumber { get; } = CatalogText.Required(returnNumber, NumberMaxLength, nameof(returnNumber));

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly Date { get; } = date;

    /// <summary>
    /// Gets the status (see <see cref="SalesReturnStatus"/>).
    /// </summary>
    public string Status { get; private set; } = SalesReturnStatus.Requested;

    /// <summary>
    /// Gets the sales order of the delivery note the goods came with.
    /// </summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>
    /// Gets the delivery note the goods came with.
    /// </summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>
    /// Gets the invoice the goods came with, or the one the return was credited on.
    /// </summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>
    /// Gets the warehouse that receives the goods (warehouses are owned by a later slice).
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the reason of the return.
    /// </summary>
    public string Reason { get; } = CatalogText.Required(reason, int.MaxValue, nameof(reason));

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the credit note issued for the return.
    /// </summary>
    public Guid? CreditNoteId { get; private set; }

    /// <summary>
    /// Gets the user who approved the return.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the approval time.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the time the goods were received.
    /// </summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>
    /// Gets the time the return was credited.
    /// </summary>
    public DateTime? CreditedAt { get; private set; }

    /// <summary>
    /// Gets the reason the return was refused with.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the documents the goods came with.
    /// </summary>
    /// <param name="salesOrderId">The order of the delivery note, when any.</param>
    /// <param name="deliveryNoteId">The delivery note, when any.</param>
    /// <param name="invoiceId">The invoice, when any.</param>
    /// <param name="warehouseId">The warehouse that receives the goods, when any.</param>
    public void SetSources(Guid? salesOrderId, Guid? deliveryNoteId, Guid? invoiceId, Guid? warehouseId)
    {
        SalesOrderId = salesOrderId;
        DeliveryNoteId = deliveryNoteId;
        InvoiceId = invoiceId;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));

    /// <summary>
    /// Moves the return to another status; staying in the same status is allowed.
    /// </summary>
    /// <param name="status">The target status.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ChangeStatus(string status)
    {
        EnsureCanMoveTo(status);
        Status = status;
    }

    /// <summary>
    /// Checks that the return can move to a status, without moving it.
    /// </summary>
    /// <param name="status">The target status.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void EnsureCanMoveTo(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        if (!SalesReturnStatus.Machine.Allows(Status, status))
        {
            throw new BusinessRuleViolationException(
                InvalidStatusTransitionCode,
                $"A sales return cannot move from {Status} to {status}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = status });
        }
    }

    /// <summary>
    /// Authorises the return.
    /// </summary>
    /// <param name="at">The approval time.</param>
    /// <param name="by">The approving user, when known.</param>
    /// <exception cref="BusinessRuleViolationException">The return cannot be approved from its status.</exception>
    public void Approve(DateTime at, Guid? by)
    {
        ChangeStatus(SalesReturnStatus.Approved);
        ApprovedAt = at;
        ApprovedBy = by;
    }

    /// <summary>
    /// Refuses the return.
    /// </summary>
    /// <param name="rejectionReason">The reason told to the customer.</param>
    /// <exception cref="BusinessRuleViolationException">The return cannot be rejected from its status.</exception>
    public void Reject(string rejectionReason)
    {
        ChangeStatus(SalesReturnStatus.Rejected);
        RejectionReason = CatalogText.Required(rejectionReason, int.MaxValue, nameof(rejectionReason));
    }

    /// <summary>
    /// Cancels a return that was not received yet.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The return cannot be cancelled from its status.</exception>
    public void Cancel() => ChangeStatus(SalesReturnStatus.Cancelled);

    /// <summary>
    /// Records the receipt of the goods.
    /// </summary>
    /// <param name="at">The receipt time.</param>
    /// <param name="warehouseId">The warehouse that received the goods, when known.</param>
    /// <exception cref="BusinessRuleViolationException">The return cannot be received from its status.</exception>
    public void Receive(DateTime at, Guid? warehouseId)
    {
        ChangeStatus(SalesReturnStatus.Received);
        ReceivedAt = at;
        WarehouseId = warehouseId ?? WarehouseId;
    }

    /// <summary>
    /// Records the credit note of the return.
    /// </summary>
    /// <param name="at">The credit time.</param>
    /// <param name="creditNoteId">The credit note.</param>
    /// <param name="invoiceId">The invoice that was credited.</param>
    /// <exception cref="BusinessRuleViolationException">The return cannot be credited from its status.</exception>
    public void Credit(DateTime at, Guid creditNoteId, Guid invoiceId)
    {
        ChangeStatus(SalesReturnStatus.Credited);
        CreditedAt = at;
        CreditNoteId = creditNoteId;
        InvoiceId = invoiceId;
    }
}

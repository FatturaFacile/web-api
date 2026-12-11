// <copyright file="Rma.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A return authorisation of goods sold to a customer, line by line against the invoice or the sales order, with its workflow
/// (table "returns_rmas"; Laravel "Rma").
/// </summary>
/// <param name="contactId">The customer.</param>
/// <param name="rmaNumber">The return authorisation number.</param>
/// <param name="reasonCode">The reason code.</param>
/// <param name="requestedOn">The day the customer asked for the return.</param>
public sealed class Rma(Guid contactId, string rmaNumber, string reasonCode, DateOnly requestedOn) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the return number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of the notes and of the reasons.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The maximum length of the reference of the credit note.</summary>
    public const int ReferenceMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return authorisation number ("RMA-2026-0001").</summary>
    public string RmaNumber { get; } = CatalogText.Required(rmaNumber, NumberMaxLength, nameof(rmaNumber));

    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>Gets the invoice the goods were sold with.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the sales order of the goods.</summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>Gets the warehouse the goods come back to.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the status (see <see cref="RmaStatuses"/>).</summary>
    public string Status { get; private set; } = RmaStatuses.Requested;

    /// <summary>Gets the reason code.</summary>
    public string ReasonCode { get; private set; } = CatalogText.Required(reasonCode, ReturnReasonCode.CodeMaxLength, nameof(reasonCode));

    /// <summary>Gets the day the customer asked for the return.</summary>
    public DateOnly RequestedOn { get; private set; } = requestedOn;

    /// <summary>Gets a value indicating whether an approver accepted the return outside its window.</summary>
    public bool WindowOverridden { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets when the return was approved.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Gets who approved the return.</summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>Gets when the return was refused.</summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>Gets why the return was refused.</summary>
    public string? RejectionReason { get; private set; }

    /// <summary>Gets when the goods were received.</summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>Gets when the goods were inspected.</summary>
    public DateTime? InspectedAt { get; private set; }

    /// <summary>Gets when the return was settled.</summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <summary>Gets when the case was closed.</summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>Gets how the return was settled (see <see cref="RmaResolutionTypes"/>).</summary>
    public string? ResolutionType { get; private set; }

    /// <summary>Gets the amount refunded or credited.</summary>
    public decimal? RefundAmount { get; private set; }

    /// <summary>Gets the reference of the credit note.</summary>
    public string? CreditNoteReference { get; private set; }

    /// <summary>Gets the notes of the resolution.</summary>
    public string? ResolutionNotes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the source documents.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="salesOrderId">The sales order.</param>
    public void SetSources(Guid? invoiceId, Guid? salesOrderId)
    {
        InvoiceId = invoiceId;
        SalesOrderId = salesOrderId;
    }

    /// <summary>
    /// Sets the reason, the day, the window flag and the notes of a requested return.
    /// </summary>
    /// <param name="reason">The reason code.</param>
    /// <param name="requested">The day of the request.</param>
    /// <param name="windowOverridden">Whether the return is accepted outside its window.</param>
    /// <param name="notes">The notes.</param>
    public void Revise(string reason, DateOnly requested, bool windowOverridden, string? notes)
    {
        ReasonCode = CatalogText.Required(reason, ReturnReasonCode.CodeMaxLength, nameof(reason));
        RequestedOn = requested;
        WindowOverridden = windowOverridden;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Approves the return.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="by">Who.</param>
    /// <param name="warehouseId">The warehouse the goods come back to, when named.</param>
    public void Approve(DateTime at, Guid? by, Guid? warehouseId)
    {
        Status = RmaStatuses.Approved;
        ApprovedAt = at;
        ApprovedBy = by;
        WarehouseId = warehouseId ?? WarehouseId;
    }

    /// <summary>
    /// Refuses the return.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="reason">Why.</param>
    public void Reject(DateTime at, string reason)
    {
        Status = RmaStatuses.Rejected;
        RejectedAt = at;
        RejectionReason = CatalogText.Required(reason, NotesMaxLength, nameof(reason));
    }

    /// <summary>
    /// Records the receipt of the goods.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="warehouseId">The warehouse that received the goods.</param>
    public void Receive(DateTime at, Guid warehouseId)
    {
        Status = RmaStatuses.Received;
        ReceivedAt = at;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// Records the inspection of the goods.
    /// </summary>
    /// <param name="at">When.</param>
    public void Inspect(DateTime at)
    {
        Status = RmaStatuses.Inspected;
        InspectedAt = at;
    }

    /// <summary>
    /// Settles the return.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="type">How (see <see cref="RmaResolutionTypes"/>).</param>
    /// <param name="refund">The amount refunded or credited.</param>
    /// <param name="creditNoteReference">The reference of the credit note.</param>
    /// <param name="notes">The notes of the resolution.</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is unknown or the amount is negative.</exception>
    public void Resolve(DateTime at, string type, decimal? refund, string? creditNoteReference, string? notes)
    {
        if (!RmaResolutionTypes.All.Contains(type, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown resolution type.");
        }

        if (refund is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(refund), refund, "The refund cannot be negative.");
        }

        Status = RmaStatuses.Resolved;
        ResolvedAt = at;
        ResolutionType = type;
        RefundAmount = refund;
        CreditNoteReference = CatalogText.Optional(creditNoteReference, ReferenceMaxLength, nameof(creditNoteReference));
        ResolutionNotes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Closes the case.
    /// </summary>
    /// <param name="at">When.</param>
    public void Close(DateTime at)
    {
        Status = RmaStatuses.Closed;
        ClosedAt = at;
    }

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
}

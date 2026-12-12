// <copyright file="CustomerReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A return of goods asked by a customer, with its source documents, the eligibility computed when it was requested and its
/// workflow (table "returns_customer_returns"; Laravel "CustomerReturn").
/// </summary>
/// <param name="contactId">The customer.</param>
/// <param name="rmaNumber">The return authorisation number.</param>
/// <param name="rmaBarcode">The barcode of the return.</param>
/// <param name="reasonCode">The reason code.</param>
/// <param name="requestedOn">The day the customer asked for the return.</param>
public sealed class CustomerReturn(Guid contactId, string rmaNumber, string rmaBarcode, string reasonCode, DateOnly requestedOn) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The resolution of a return settled with a credit note.</summary>
    public const string CreditNoteResolution = "credit_note";

    /// <summary>The maximum length of the return number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of the barcode.</summary>
    public const int BarcodeMaxLength = 80;

    /// <summary>The maximum length of the carrier.</summary>
    public const int CarrierMaxLength = 80;

    /// <summary>The maximum length of the tracking number.</summary>
    public const int TrackingMaxLength = 100;

    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The maximum length of the reference of the credit note.</summary>
    public const int ReferenceMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return authorisation number ("CRMA-2026-0001").</summary>
    public string RmaNumber { get; } = CatalogText.Required(rmaNumber, NumberMaxLength, nameof(rmaNumber));

    /// <summary>Gets the barcode of the return.</summary>
    public string RmaBarcode { get; } = CatalogText.Required(rmaBarcode, BarcodeMaxLength, nameof(rmaBarcode));

    /// <summary>Gets the tracking number of the return shipment.</summary>
    public string? ReturnTrackingNumber { get; private set; }

    /// <summary>Gets the carrier of the return shipment.</summary>
    public string? Carrier { get; private set; }

    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>Gets the invoice the goods were sold with.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the delivery note the goods were delivered with.</summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>Gets the sales order of the goods.</summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>Gets the warehouse the goods come back to.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the reason code.</summary>
    public string ReasonCode { get; } = CatalogText.Required(reasonCode, ReturnReasonCode.CodeMaxLength, nameof(reasonCode));

    /// <summary>Gets the channel the return came from (see <see cref="CustomerReturnChannels"/>).</summary>
    public string Channel { get; private set; } = CustomerReturnChannels.Backoffice;

    /// <summary>Gets the status (see <see cref="CustomerReturnStatuses"/>).</summary>
    public string Status { get; private set; } = CustomerReturnStatuses.Requested;

    /// <summary>Gets the day the customer asked for the return.</summary>
    public DateOnly RequestedOn { get; } = requestedOn;

    /// <summary>Gets a value indicating whether the request was inside the return window.</summary>
    public bool WithinReturnWindow { get; private set; }

    /// <summary>Gets a value indicating whether the request was inside the warranty window.</summary>
    public bool WithinWarrantyWindow { get; private set; }

    /// <summary>Gets a value indicating whether an approver accepted the return outside its window.</summary>
    public bool WindowOverridden { get; private set; }

    /// <summary>Gets the days between the source document and the request.</summary>
    public int DaysSincePurchase { get; private set; }

    /// <summary>Gets a value indicating whether a restocking fee applies.</summary>
    public bool RestockingFeeApplicable { get; private set; }

    /// <summary>Gets the restocking fee percentage.</summary>
    public decimal RestockingFeePercent { get; private set; }

    /// <summary>Gets the restocking fee.</summary>
    public decimal RestockingFeeAmount { get; private set; }

    /// <summary>Gets the value of the returned lines.</summary>
    public decimal GrossReturnAmount { get; private set; }

    /// <summary>Gets the value the customer is refunded, after the fee.</summary>
    public decimal NetRefundableAmount { get; private set; }

    /// <summary>Gets the photos of the goods, as a JSON array of addresses.</summary>
    public string? PhotoUrlsJson { get; private set; }

    /// <summary>Gets the notes of the customer.</summary>
    public string? CustomerNotes { get; private set; }

    /// <summary>Gets the internal notes.</summary>
    public string? InternalNotes { get; private set; }

    /// <summary>Gets how the return was settled.</summary>
    public string? ResolutionType { get; private set; }

    /// <summary>Gets the credit note issued for the return.</summary>
    public Guid? CreditNoteId { get; private set; }

    /// <summary>Gets the number of the credit note.</summary>
    public string? CreditNoteReference { get; private set; }

    /// <summary>Gets when the return was approved.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Gets who approved the return.</summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>Gets when the goods were received.</summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>Gets when the goods were inspected.</summary>
    public DateTime? InspectedAt { get; private set; }

    /// <summary>Gets when the return was settled.</summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <summary>Gets when the return was closed.</summary>
    public DateTime? ClosedAt { get; }

    /// <summary>Gets when the return was refused.</summary>
    public DateTime? RejectedAt { get; }

    /// <summary>Gets why the return was refused.</summary>
    public string? RejectionReason { get; }

    /// <summary>Gets the addresses of the photos of the goods.</summary>
    public IReadOnlyList<string> PhotoUrls => ReturnPhotoUrls.Read(PhotoUrlsJson);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the source documents and the warehouse.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="salesOrderId">The sales order.</param>
    /// <param name="warehouseId">The warehouse.</param>
    public void SetSources(Guid? invoiceId, Guid? deliveryNoteId, Guid? salesOrderId, Guid? warehouseId)
    {
        InvoiceId = invoiceId;
        DeliveryNoteId = deliveryNoteId;
        SalesOrderId = salesOrderId;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// Sets the channel and the return shipment.
    /// </summary>
    /// <param name="channel">The channel.</param>
    /// <param name="carrier">The carrier.</param>
    /// <param name="trackingNumber">The tracking number.</param>
    /// <exception cref="ArgumentOutOfRangeException">The channel is unknown.</exception>
    public void SetShipment(string channel, string carrier, string trackingNumber)
    {
        Channel = CustomerReturnChannels.IsValid(channel)
            ? channel
            : throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unknown channel.");
        Carrier = CatalogText.Required(carrier, CarrierMaxLength, nameof(carrier));
        ReturnTrackingNumber = CatalogText.Required(trackingNumber, TrackingMaxLength, nameof(trackingNumber));
    }

    /// <summary>
    /// Sets the notes and the photos.
    /// </summary>
    /// <param name="customerNotes">The notes of the customer.</param>
    /// <param name="internalNotes">The internal notes.</param>
    /// <param name="photoUrls">The addresses of the photos.</param>
    public void SetNotes(string? customerNotes, string? internalNotes, IReadOnlyList<string>? photoUrls)
    {
        CustomerNotes = CatalogText.Optional(customerNotes, NotesMaxLength, nameof(customerNotes));
        InternalNotes = CatalogText.Optional(internalNotes, NotesMaxLength, nameof(internalNotes));
        PhotoUrlsJson = ReturnPhotoUrls.Write(photoUrls);
    }

    /// <summary>
    /// Records the eligibility and the amounts computed when the return was requested.
    /// </summary>
    /// <param name="eligibility">The eligibility.</param>
    /// <param name="windowOverridden">Whether the return was accepted outside its window.</param>
    public void RecordEligibility(ReturnEligibilityFacts eligibility, bool windowOverridden)
    {
        ArgumentNullException.ThrowIfNull(eligibility);
        WithinReturnWindow = eligibility.WithinReturnWindow;
        WithinWarrantyWindow = eligibility.WithinWarrantyWindow;
        WindowOverridden = windowOverridden;
        DaysSincePurchase = eligibility.DaysSincePurchase;
        RestockingFeeApplicable = eligibility.RestockingFeeApplicable;
        RestockingFeePercent = eligibility.RestockingFeePercent;
        RestockingFeeAmount = eligibility.RestockingFeeAmount;
        GrossReturnAmount = eligibility.GrossReturnAmount;
        NetRefundableAmount = eligibility.NetRefundableAmount;
    }

    /// <summary>
    /// Approves the return.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="by">Who.</param>
    /// <param name="warehouseId">The warehouse the goods come back to, when named.</param>
    public void Approve(DateTime at, Guid? by, Guid? warehouseId)
    {
        Status = CustomerReturnStatuses.Approved;
        ApprovedAt = at;
        ApprovedBy = by;
        WarehouseId = warehouseId ?? WarehouseId;
    }

    /// <summary>
    /// Records the receipt of the goods.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="warehouseId">The warehouse that received the goods.</param>
    public void Receive(DateTime at, Guid warehouseId)
    {
        Status = CustomerReturnStatuses.Received;
        ReceivedAt = at;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// Records that the goods arrived, when the replacement of the goods is shipped in advance (Laravel
    /// "AdvanceReplacementService::receiveDefective"): the warehouse is not changed.
    /// </summary>
    /// <param name="at">When.</param>
    public void MarkReceived(DateTime at)
    {
        Status = CustomerReturnStatuses.Received;
        ReceivedAt = at;
    }

    /// <summary>
    /// Records that the goods were inspected and graded (Laravel "ReturnGradingService::inspectAndGrade").
    /// </summary>
    /// <param name="at">When.</param>
    public void MarkInspected(DateTime at)
    {
        Status = CustomerReturnStatuses.Inspected;
        InspectedAt = at;
    }

    /// <summary>
    /// Settles the return with a credit note.
    /// </summary>
    /// <param name="creditNoteId">The credit note.</param>
    /// <param name="reference">The number of the credit note.</param>
    /// <param name="at">When.</param>
    public void ResolveWithCreditNote(Guid creditNoteId, string reference, DateTime at)
    {
        CreditNoteId = creditNoteId;
        CreditNoteReference = CatalogText.Required(reference, ReferenceMaxLength, nameof(reference));
        ResolutionType = CreditNoteResolution;
        Status = CustomerReturnStatuses.Resolved;
        ResolvedAt = at;
    }
}

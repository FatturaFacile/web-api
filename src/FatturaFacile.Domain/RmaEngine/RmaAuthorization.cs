// <copyright file="RmaAuthorization.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// An RMA authorisation of the RMA engine (Laravel "RmaAuthorization", table "rma_engine_authorizations"): the customer, the original
/// sale (invoice or sales order), the carrier data and the lifecycle timestamps of a return. It is a different aggregate from the
/// simple return authorisation of the returns module (table "returns_rmas"): it adds the channel, the return waybill, the dock
/// receipt and the financial settlement per line.
/// </summary>
/// <param name="customerId">The customer.</param>
/// <param name="rmaNumber">The number of the return.</param>
/// <param name="returnChannel">The channel the request came from.</param>
/// <param name="fiscalCountry">The fiscal regime of the sale.</param>
/// <param name="currency">The currency of the sale.</param>
/// <param name="requestedAt">When the return was requested.</param>
public sealed class RmaAuthorization(Guid customerId, string rmaNumber, string returnChannel, string fiscalCountry, string currency, DateTime requestedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of the notes and of the rejection reason.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The maximum length of the tracking number and of the barcode.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>The maximum length of the label address.</summary>
    public const int UrlMaxLength = 300;

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the legal entity (company) whose policy applies.</summary>
    public Guid? LegalEntityId { get; private set; }

    /// <summary>Gets the number of the return ("RMA-2026-00001").</summary>
    public string RmaNumber { get; } = CatalogText.Required(rmaNumber, NumberMaxLength, nameof(rmaNumber));

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>Gets the sales order of the goods, when the source is a sales order.</summary>
    public Guid? OriginalSalesOrderId { get; private set; }

    /// <summary>Gets the invoice of the goods, when the source is an invoice.</summary>
    public Guid? OriginalSalesInvoiceId { get; private set; }

    /// <summary>Gets the channel the request came from.</summary>
    public string ReturnChannel { get; } = CatalogText.Required(returnChannel, 20, nameof(returnChannel));

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = RmaEngineStatuses.Requested;

    /// <summary>Gets the fiscal regime of the sale ("IT" or "CH").</summary>
    public string FiscalCountry { get; } = CatalogText.Required(fiscalCountry, 2, nameof(fiscalCountry));

    /// <summary>Gets the currency of the sale.</summary>
    public string Currency { get; } = CatalogText.Required(currency, 3, nameof(currency));

    /// <summary>Gets the warehouse that receives the goods.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the carrier of the return waybill.</summary>
    public string? CarrierCode { get; private set; }

    /// <summary>Gets the tracking number of the return waybill.</summary>
    public string? TrackingNumber { get; private set; }

    /// <summary>Gets the address of the printable label.</summary>
    public string? ReturnLabelUrl { get; private set; }

    /// <summary>Gets the scannable barcode of the return (its number).</summary>
    public string? RmaBarcode { get; private set; }

    /// <summary>Gets when the return was requested.</summary>
    public DateTime RequestedAt { get; } = requestedAt;

    /// <summary>Gets when the return was approved.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Gets when the goods were shipped.</summary>
    public DateTime? InTransitAt { get; private set; }

    /// <summary>Gets when the goods arrived.</summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>Gets when the goods were inspected.</summary>
    public DateTime? InspectedAt { get; private set; }

    /// <summary>Gets when the return was settled.</summary>
    public DateTime? SettledAt { get; private set; }

    /// <summary>Gets when the return was refused.</summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets why the return was refused.</summary>
    public string? RejectionReason { get; private set; }

    /// <summary>Gets a value indicating whether an approver accepted the return after its window.</summary>
    public bool WindowOverridden { get; private set; }

    /// <summary>Gets the total refunded to the customer.</summary>
    public decimal TotalRefundAmount { get; private set; }

    /// <summary>Gets the summary of the settlement, as JSON.</summary>
    public string? SettlementSummary { get; private set; }

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the original sale and the legal entity of the return.
    /// </summary>
    /// <param name="invoiceId">The invoice, when the source is an invoice.</param>
    /// <param name="salesOrderId">The sales order, when the source is a sales order.</param>
    /// <param name="legalEntityId">The legal entity whose policy applies.</param>
    public void SetSource(Guid? invoiceId, Guid? salesOrderId, Guid? legalEntityId)
    {
        OriginalSalesInvoiceId = invoiceId;
        OriginalSalesOrderId = salesOrderId;
        LegalEntityId = legalEntityId;
    }

    /// <summary>
    /// Sets the notes, the window override flag and the default carrier of a new return.
    /// </summary>
    /// <param name="notes">The notes.</param>
    /// <param name="windowOverridden">Whether the return window was overridden.</param>
    /// <param name="carrierCode">The default carrier of the policy.</param>
    public void Describe(string? notes, bool windowOverridden, string? carrierCode)
    {
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        WindowOverridden = windowOverridden;
        CarrierCode = CatalogText.Optional(carrierCode, RmaEngineCarriers.CodeMaxLength, nameof(carrierCode));
    }

    /// <summary>
    /// Sets the warehouse that receives the goods.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    public void SetWarehouse(Guid? warehouseId) => WarehouseId = warehouseId ?? WarehouseId;

    /// <summary>
    /// Moves the return to another status and stamps the matching timestamp.
    /// </summary>
    /// <param name="target">The target status.</param>
    /// <param name="at">When the move happens.</param>
    /// <exception cref="InvalidOperationException">The lifecycle does not allow the move.</exception>
    public void MoveTo(string target, DateTime at)
    {
        if (!RmaEngineStatuses.CanMove(Status, target))
        {
            throw new InvalidOperationException($"A return cannot move from {Status} to {target}.");
        }

        Status = target;
        switch (target)
        {
            case RmaEngineStatuses.Approved:
                ApprovedAt = at;
                break;
            case RmaEngineStatuses.InTransit:
                InTransitAt = at;
                break;
            case RmaEngineStatuses.Received:
                ReceivedAt = at;
                break;
            case RmaEngineStatuses.Inspected:
                InspectedAt = at;
                break;
            case RmaEngineStatuses.Settled:
                SettledAt = at;
                break;
            default:
                RejectedAt = at;
                break;
        }
    }

    /// <summary>
    /// Refuses the return with its reason.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <param name="at">When the return is refused.</param>
    public void Reject(string reason, DateTime at)
    {
        RejectionReason = CatalogText.Required(reason, NotesMaxLength, nameof(reason));
        MoveTo(RmaEngineStatuses.Rejected, at);
    }

    /// <summary>
    /// Stores the return waybill the carrier booked.
    /// </summary>
    /// <param name="carrierCode">The carrier.</param>
    /// <param name="trackingNumber">The tracking number.</param>
    /// <param name="barcode">The barcode of the return.</param>
    /// <param name="labelUrl">The address of the printable label.</param>
    public void AttachLabel(string carrierCode, string trackingNumber, string barcode, string labelUrl)
    {
        CarrierCode = CatalogText.Required(carrierCode, RmaEngineCarriers.CodeMaxLength, nameof(carrierCode));
        TrackingNumber = CatalogText.Required(trackingNumber, ReferenceMaxLength, nameof(trackingNumber));
        RmaBarcode = CatalogText.Required(barcode, ReferenceMaxLength, nameof(barcode));
        ReturnLabelUrl = CatalogText.Required(labelUrl, UrlMaxLength, nameof(labelUrl));
    }

    /// <summary>
    /// Records the total refunded and the summary of the settlement.
    /// </summary>
    /// <param name="total">The total refunded.</param>
    /// <param name="summary">The summary, as JSON.</param>
    /// <exception cref="ArgumentOutOfRangeException">The total is negative.</exception>
    public void RecordSettlement(decimal total, string? summary)
    {
        TotalRefundAmount = total >= 0 ? total : throw new ArgumentOutOfRangeException(nameof(total), total, "The refund cannot be negative.");
        SettlementSummary = summary;
    }
}

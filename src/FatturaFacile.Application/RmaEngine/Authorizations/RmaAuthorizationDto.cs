// <copyright file="RmaAuthorizationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// An RMA authorisation of the RMA engine (Laravel "RmaResource"): the customer, the original sale, the carrier data, the lifecycle
/// timestamps, the lines and, on the detail views, the history and the linked documents.
/// </summary>
/// <param name="Id">The return.</param>
/// <param name="RmaNumber">The number of the return.</param>
/// <param name="LegalEntityId">The legal entity whose policy applies.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="OriginalSalesOrderId">The sales order of the goods.</param>
/// <param name="OriginalSalesInvoiceId">The invoice of the goods.</param>
/// <param name="ReturnChannel">The channel the request came from.</param>
/// <param name="Status">The status.</param>
/// <param name="AllowedTransitions">The statuses the return can move to.</param>
/// <param name="FiscalCountry">The fiscal regime of the sale.</param>
/// <param name="Currency">The currency of the sale.</param>
/// <param name="WarehouseId">The warehouse that receives the goods.</param>
/// <param name="CarrierCode">The carrier of the waybill.</param>
/// <param name="TrackingNumber">The tracking number of the waybill.</param>
/// <param name="ReturnLabelUrl">The address of the printable label.</param>
/// <param name="RmaBarcode">The scannable barcode of the return.</param>
/// <param name="RequestedAt">When the return was requested.</param>
/// <param name="ApprovedAt">When the return was approved.</param>
/// <param name="InTransitAt">When the goods were shipped.</param>
/// <param name="ReceivedAt">When the goods arrived.</param>
/// <param name="InspectedAt">When the goods were inspected.</param>
/// <param name="SettledAt">When the return was settled.</param>
/// <param name="RejectedAt">When the return was refused.</param>
/// <param name="Notes">The notes.</param>
/// <param name="RejectionReason">Why the return was refused.</param>
/// <param name="WindowOverridden">Whether an approver accepted the return after its window.</param>
/// <param name="TotalRefundAmount">The total refunded to the customer.</param>
/// <param name="SettlementSummary">The summary of the settlement.</param>
/// <param name="Lines">The lines.</param>
/// <param name="History">The status history; none on the queue.</param>
/// <param name="Documents">The linked documents; none on the queue.</param>
public sealed record RmaAuthorizationDto(
    Guid Id,
    string RmaNumber,
    Guid? LegalEntityId,
    Guid CustomerId,
    string? CustomerName,
    Guid? OriginalSalesOrderId,
    Guid? OriginalSalesInvoiceId,
    string ReturnChannel,
    string Status,
    IReadOnlyList<string> AllowedTransitions,
    string FiscalCountry,
    string Currency,
    Guid? WarehouseId,
    string? CarrierCode,
    string? TrackingNumber,
    string? ReturnLabelUrl,
    string? RmaBarcode,
    DateTime RequestedAt,
    DateTime? ApprovedAt,
    DateTime? InTransitAt,
    DateTime? ReceivedAt,
    DateTime? InspectedAt,
    DateTime? SettledAt,
    DateTime? RejectedAt,
    string? Notes,
    string? RejectionReason,
    bool WindowOverridden,
    decimal TotalRefundAmount,
    JsonElement? SettlementSummary,
    IReadOnlyList<RmaAuthorizationLineDto> Lines,
    IReadOnlyList<RmaHistoryEntryDto>? History,
    IReadOnlyList<RmaDocumentDto>? Documents);

// <copyright file="CustomerReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// A customer return with its lines and the names of its customer and source documents (Laravel "CustomerReturnResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="RmaNumber">The return authorisation number.</param>
/// <param name="RmaBarcode">The barcode.</param>
/// <param name="ReturnTrackingNumber">The tracking number of the return shipment.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="Status">The status.</param>
/// <param name="Channel">The channel.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="DeliveryNoteId">The delivery note.</param>
/// <param name="DeliveryNoteNumber">The number of the delivery note.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="RequestedOn">The day of the request.</param>
/// <param name="WithinReturnWindow">Whether the request was inside the return window.</param>
/// <param name="WithinWarrantyWindow">Whether the request was inside the warranty window.</param>
/// <param name="WindowOverridden">Whether an approver accepted the return outside its window.</param>
/// <param name="DaysSincePurchase">The days since the source document.</param>
/// <param name="RestockingFeeApplicable">Whether a restocking fee applies.</param>
/// <param name="RestockingFeePercent">The restocking fee percentage.</param>
/// <param name="RestockingFeeAmount">The restocking fee.</param>
/// <param name="GrossReturnAmount">The value of the returned lines.</param>
/// <param name="NetRefundableAmount">The value refunded after the fee.</param>
/// <param name="PhotoUrls">The addresses of the photos.</param>
/// <param name="CustomerNotes">The notes of the customer.</param>
/// <param name="InternalNotes">The internal notes.</param>
/// <param name="ResolutionType">How the return was settled.</param>
/// <param name="CreditNoteId">The credit note.</param>
/// <param name="CreditNoteReference">The number of the credit note.</param>
/// <param name="ApprovedAt">When the return was approved.</param>
/// <param name="ReceivedAt">When the goods were received.</param>
/// <param name="InspectedAt">When the goods were inspected.</param>
/// <param name="ResolvedAt">When the return was settled.</param>
/// <param name="ClosedAt">When the return was closed.</param>
/// <param name="RejectedAt">When the return was refused.</param>
/// <param name="RejectionReason">Why the return was refused.</param>
/// <param name="Lines">The lines.</param>
/// <param name="CreatedAt">When the return was created.</param>
/// <param name="UpdatedAt">When the return was last changed.</param>
public sealed record CustomerReturnDto(
    Guid Id,
    string RmaNumber,
    string RmaBarcode,
    string? ReturnTrackingNumber,
    string? Carrier,
    string Status,
    string Channel,
    Guid ContactId,
    string? CustomerName,
    Guid? InvoiceId,
    string? InvoiceNumber,
    DateOnly? InvoiceDate,
    Guid? DeliveryNoteId,
    string? DeliveryNoteNumber,
    Guid? SalesOrderId,
    Guid? WarehouseId,
    string ReasonCode,
    DateOnly RequestedOn,
    bool WithinReturnWindow,
    bool WithinWarrantyWindow,
    bool WindowOverridden,
    int DaysSincePurchase,
    bool RestockingFeeApplicable,
    decimal RestockingFeePercent,
    decimal RestockingFeeAmount,
    decimal GrossReturnAmount,
    decimal NetRefundableAmount,
    IReadOnlyList<string> PhotoUrls,
    string? CustomerNotes,
    string? InternalNotes,
    string? ResolutionType,
    Guid? CreditNoteId,
    string? CreditNoteReference,
    DateTime? ApprovedAt,
    DateTime? ReceivedAt,
    DateTime? InspectedAt,
    DateTime? ResolvedAt,
    DateTime? ClosedAt,
    DateTime? RejectedAt,
    string? RejectionReason,
    IReadOnlyList<CustomerReturnLineDto> Lines,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

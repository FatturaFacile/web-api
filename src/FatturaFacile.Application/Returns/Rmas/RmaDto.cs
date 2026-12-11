// <copyright file="RmaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A return authorisation with its lines, the name of its customer and the moves its status allows (Laravel "RmaResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="RmaNumber">The return authorisation number.</param>
/// <param name="Status">The status.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="RequestedOn">The day of the request.</param>
/// <param name="WindowOverridden">Whether the return was accepted outside its window.</param>
/// <param name="ApprovedAt">When the return was approved.</param>
/// <param name="RejectedAt">When the return was refused.</param>
/// <param name="RejectionReason">Why the return was refused.</param>
/// <param name="ReceivedAt">When the goods were received.</param>
/// <param name="InspectedAt">When the goods were inspected.</param>
/// <param name="ResolvedAt">When the return was settled.</param>
/// <param name="ClosedAt">When the case was closed.</param>
/// <param name="ResolutionType">How the return was settled.</param>
/// <param name="RefundAmount">The amount refunded or credited.</param>
/// <param name="CreditNoteReference">The reference of the credit note.</param>
/// <param name="ResolutionNotes">The notes of the resolution.</param>
/// <param name="Notes">The notes.</param>
/// <param name="AllowedTransitions">The statuses the return can move to.</param>
/// <param name="Lines">The lines.</param>
/// <param name="CreatedAt">When the record was created.</param>
/// <param name="UpdatedAt">When the record was last changed.</param>
public sealed record RmaDto(
    Guid Id,
    string RmaNumber,
    string Status,
    Guid ContactId,
    string? CustomerName,
    Guid? InvoiceId,
    string? InvoiceNumber,
    Guid? SalesOrderId,
    Guid? WarehouseId,
    string ReasonCode,
    DateOnly RequestedOn,
    bool WindowOverridden,
    DateTime? ApprovedAt,
    DateTime? RejectedAt,
    string? RejectionReason,
    DateTime? ReceivedAt,
    DateTime? InspectedAt,
    DateTime? ResolvedAt,
    DateTime? ClosedAt,
    string? ResolutionType,
    decimal? RefundAmount,
    string? CreditNoteReference,
    string? ResolutionNotes,
    string? Notes,
    IReadOnlyList<string> AllowedTransitions,
    IReadOnlyList<RmaLineDto> Lines,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

// <copyright file="TransferOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// A transfer order with its lines.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="TransferNumber">The number of the order.</param>
/// <param name="SourceWarehouseId">The warehouse the stock leaves.</param>
/// <param name="DestinationWarehouseId">The warehouse the stock goes to.</param>
/// <param name="TransitBinId">The transit bin, once shipped.</param>
/// <param name="Status">The status.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="IsInterCompany">Whether the warehouses belong to different legal entities.</param>
/// <param name="DeliveryNoteId">The transport document, if any.</param>
/// <param name="InterCompanyInvoiceId">The inter-company invoice, if any.</param>
/// <param name="ApprovedAt">When the order was approved.</param>
/// <param name="ClosedAt">When the order was closed.</param>
/// <param name="RequestedDate">The day the stock is wanted.</param>
/// <param name="ShippedAt">When the order was shipped.</param>
/// <param name="ReceivedAt">When the receipt was completed.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Lines">The lines.</param>
public sealed record TransferOrderDto(
    Guid Id,
    string TransferNumber,
    Guid SourceWarehouseId,
    Guid DestinationWarehouseId,
    Guid? TransitBinId,
    string Status,
    string Purpose,
    bool IsInterCompany,
    Guid? DeliveryNoteId,
    Guid? InterCompanyInvoiceId,
    DateTime? ApprovedAt,
    DateTime? ClosedAt,
    DateOnly? RequestedDate,
    DateTime? ShippedAt,
    DateTime? ReceivedAt,
    string? Notes,
    IReadOnlyList<TransferOrderLineDto> Lines);

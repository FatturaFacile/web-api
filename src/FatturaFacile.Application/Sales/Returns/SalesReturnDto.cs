// <copyright file="SalesReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// A sales return, as the sales API returns it; the lines are left out of the list.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ReturnNumber">The number taken from the return series.</param>
/// <param name="Date">The document date.</param>
/// <param name="Status">The status.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="Contact">The customer summary.</param>
/// <param name="SalesOrderId">The order of the delivery note.</param>
/// <param name="DeliveryNoteId">The delivery note the goods came with.</param>
/// <param name="InvoiceId">The invoice the goods came with, or the one the return was credited on.</param>
/// <param name="WarehouseId">The warehouse that receives the goods.</param>
/// <param name="Reason">The reason of the return.</param>
/// <param name="Notes">The notes.</param>
/// <param name="RejectionReason">The reason the return was refused with.</param>
/// <param name="CreditNoteId">The credit note issued for the return.</param>
/// <param name="ApprovedAt">The approval time.</param>
/// <param name="ReceivedAt">The time the goods were received.</param>
/// <param name="CreditedAt">The time the return was credited.</param>
/// <param name="Items">The lines.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record SalesReturnDto(
    Guid Id,
    string ReturnNumber,
    DateOnly Date,
    string Status,
    Guid ContactId,
    SalesReturnContactDto? Contact,
    Guid? SalesOrderId,
    Guid? DeliveryNoteId,
    Guid? InvoiceId,
    Guid? WarehouseId,
    string Reason,
    string? Notes,
    string? RejectionReason,
    Guid? CreditNoteId,
    DateTime? ApprovedAt,
    DateTime? ReceivedAt,
    DateTime? CreditedAt,
    IReadOnlyList<SalesReturnItemDto>? Items,
    DateTime? CreatedAt);

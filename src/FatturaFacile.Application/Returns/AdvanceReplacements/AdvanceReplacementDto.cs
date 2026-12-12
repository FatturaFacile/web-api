// <copyright file="AdvanceReplacementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// An advance replacement with the names of its customer and products and whether its defective unit is late (Laravel
/// "AdvanceReplacementResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ReplacementNumber">The replacement number.</param>
/// <param name="CustomerReturnId">The customer return the replacement answers.</param>
/// <param name="RmaId">The return authorisation the replacement answers.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="OriginalInvoiceId">The invoice of the defective unit.</param>
/// <param name="FaultyProductId">The product of the defective unit.</param>
/// <param name="FaultyProductName">The name of the product of the defective unit.</param>
/// <param name="FaultySerialNumber">The serial number of the defective unit.</param>
/// <param name="ReplacementProductId">The product of the replacement unit.</param>
/// <param name="ReplacementProductName">The name of the product of the replacement unit.</param>
/// <param name="ReplacementSerialNumber">The serial number of the replacement unit.</param>
/// <param name="ReplacementUnitType">The kind of unit shipped.</param>
/// <param name="RefurbishedItemId">The refurbished item shipped.</param>
/// <param name="Quantity">The quantity shipped.</param>
/// <param name="WarehouseId">The warehouse the replacement left.</param>
/// <param name="OutboundStockMovementId">The stock movement of the shipment.</param>
/// <param name="Status">The status.</param>
/// <param name="IsOverdue">Whether the defective unit is still expected after its due date.</param>
/// <param name="ShippedOn">The day the replacement shipped.</param>
/// <param name="SlaDays">The days the customer has to send the defective unit back.</param>
/// <param name="ReturnDueOn">The last day the defective unit can come back without penalty.</param>
/// <param name="DefectiveReceivedAt">When the defective unit came back.</param>
/// <param name="PenaltyAmount">The penalty invoiced when the defective unit does not come back.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PenaltyInvoiceId">The invoice of the penalty.</param>
/// <param name="PenaltyInvoiceNumber">The number of the invoice of the penalty.</param>
/// <param name="BilledAt">When the penalty was invoiced.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">When the record was created.</param>
/// <param name="UpdatedAt">When the record was last changed.</param>
public sealed record AdvanceReplacementDto(
    Guid Id,
    string ReplacementNumber,
    Guid? CustomerReturnId,
    Guid? RmaId,
    Guid ContactId,
    string? CustomerName,
    Guid? OriginalInvoiceId,
    Guid FaultyProductId,
    string? FaultyProductName,
    string? FaultySerialNumber,
    Guid ReplacementProductId,
    string? ReplacementProductName,
    string? ReplacementSerialNumber,
    string ReplacementUnitType,
    Guid? RefurbishedItemId,
    decimal Quantity,
    Guid? WarehouseId,
    Guid? OutboundStockMovementId,
    string Status,
    bool IsOverdue,
    DateOnly ShippedOn,
    int SlaDays,
    DateOnly ReturnDueOn,
    DateTime? DefectiveReceivedAt,
    decimal PenaltyAmount,
    string Currency,
    Guid? PenaltyInvoiceId,
    string? PenaltyInvoiceNumber,
    DateTime? BilledAt,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

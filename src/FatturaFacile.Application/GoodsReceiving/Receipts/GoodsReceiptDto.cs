// <copyright file="GoodsReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// A goods receipt (Laravel "GoodsReceiptResource"); the lines are present on a single receipt and absent from a list.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ReceiptNumber">The receipt number.</param>
/// <param name="Status">The status.</param>
/// <param name="PurchaseOrderId">The purchase order.</param>
/// <param name="PurchaseOrderNumber">The number of the purchase order.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="WarehouseId">The receiving warehouse.</param>
/// <param name="WarehouseName">The name of the warehouse.</param>
/// <param name="SupplierDdtNumber">The supplier delivery note number.</param>
/// <param name="SupplierDdtDate">The supplier delivery note date.</param>
/// <param name="PhysicalArrivalDate">The day the goods arrived.</param>
/// <param name="CarrierName">The carrier.</param>
/// <param name="TrackingNumber">The carrier tracking number.</param>
/// <param name="PackageCount">The number of packages.</param>
/// <param name="PackageCondition">The condition of the packages.</param>
/// <param name="PackageConditionNotes">The notes on the condition of the packages.</param>
/// <param name="ToleranceDecision">The buyer decision on the tolerance.</param>
/// <param name="ToleranceApprovedByName">The name of the buyer who authorised the delivery.</param>
/// <param name="ToleranceApprovedAt">When the delivery was authorised.</param>
/// <param name="ToleranceApprovalNotes">The notes of the authorisation.</param>
/// <param name="ToleranceRejectedAt">When the delivery was refused.</param>
/// <param name="ToleranceRejectionNotes">The notes of the refusal.</param>
/// <param name="InternalVoucherGeneratedAt">When the internal voucher was generated.</param>
/// <param name="PostedAt">When the receipt was posted.</param>
/// <param name="Notes">The notes.</param>
/// <param name="LinesCount">The number of lines.</param>
/// <param name="HasQualityControl">Whether a line needs an incoming inspection.</param>
/// <param name="ToleranceWarnings">The lines outside the tolerance.</param>
/// <param name="Abilities">What the caller may do.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
/// <param name="Lines">The lines, absent from a list.</param>
public sealed record GoodsReceiptDto(
    Guid Id,
    string ReceiptNumber,
    string Status,
    Guid PurchaseOrderId,
    string? PurchaseOrderNumber,
    Guid SupplierId,
    string? SupplierName,
    Guid? WarehouseId,
    string? WarehouseName,
    string SupplierDdtNumber,
    DateOnly? SupplierDdtDate,
    DateOnly PhysicalArrivalDate,
    string? CarrierName,
    string? TrackingNumber,
    int PackageCount,
    string PackageCondition,
    string? PackageConditionNotes,
    string? ToleranceDecision,
    string? ToleranceApprovedByName,
    DateTime? ToleranceApprovedAt,
    string? ToleranceApprovalNotes,
    DateTime? ToleranceRejectedAt,
    string? ToleranceRejectionNotes,
    DateTime? InternalVoucherGeneratedAt,
    DateTime? PostedAt,
    string? Notes,
    int LinesCount,
    bool HasQualityControl,
    IReadOnlyList<ToleranceWarningDto> ToleranceWarnings,
    GoodsReceiptAbilitiesDto Abilities,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<GoodsReceiptLineDto>? Lines);

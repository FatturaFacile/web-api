// <copyright file="AsnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A shipping notice.
/// </summary>
/// <param name="Id">The notice.</param>
/// <param name="AsnNumber">The notice number.</param>
/// <param name="Status">The status.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="PurchaseOrder">The order number.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="SupplierDdtNumber">The delivery note number.</param>
/// <param name="SupplierDdtDate">The delivery note date.</param>
/// <param name="ShipDate">The shipping day.</param>
/// <param name="ExpectedArrivalDate">The expected arrival.</param>
/// <param name="CarrierName">The carrier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="PackagesCount">The packages.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="Notes">The notes.</param>
/// <param name="SubmittedAt">When it was submitted.</param>
/// <param name="ReceivingStartedAt">When receiving started.</param>
/// <param name="ReceivedAt">When everything was received.</param>
/// <param name="CancelledAt">When it was cancelled.</param>
/// <param name="CancelReason">Why it was cancelled.</param>
/// <param name="LastPurchaseReceiptId">The last goods receipt booked on it.</param>
/// <param name="CanEdit">Whether the supplier may edit it.</param>
/// <param name="CanSubmit">Whether the supplier may submit it.</param>
/// <param name="CanCancel">Whether the supplier may cancel it.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="Lines">The lines; empty in lists.</param>
/// <param name="LogisticUnits">The logistic units; empty in lists.</param>
public sealed record AsnDto(
    Guid Id,
    string AsnNumber,
    string Status,
    Guid PurchaseOrderId,
    AsnOrderRefDto? PurchaseOrder,
    Guid SupplierId,
    string? SupplierName,
    string SupplierDdtNumber,
    DateOnly? SupplierDdtDate,
    DateOnly ShipDate,
    DateOnly? ExpectedArrivalDate,
    string? CarrierName,
    string? TrackingNumber,
    int? PackagesCount,
    string? GrossWeightKg,
    string? Notes,
    DateTime? SubmittedAt,
    DateTime? ReceivingStartedAt,
    DateTime? ReceivedAt,
    DateTime? CancelledAt,
    string? CancelReason,
    Guid? LastPurchaseReceiptId,
    bool CanEdit,
    bool CanSubmit,
    bool CanCancel,
    DateTime? CreatedAt,
    IReadOnlyList<AsnLineDto> Lines,
    IReadOnlyList<AsnUnitDto> LogisticUnits);

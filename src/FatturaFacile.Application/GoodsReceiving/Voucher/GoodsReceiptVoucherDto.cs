// <copyright file="GoodsReceiptVoucherDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// The internal goods receipt voucher (buono di entrata merci interno): receipt data, supplier delivery note, carrier, package condition,
/// line quantities with the lot, serial and expiry breakdown, storage locations and quarantine flags.
/// </summary>
/// <param name="ReceiptNumber">The receipt number.</param>
/// <param name="Status">The status of the receipt.</param>
/// <param name="GeneratedAt">When the voucher was generated.</param>
/// <param name="PurchaseOrderNumber">The purchase order number.</param>
/// <param name="Supplier">The supplier.</param>
/// <param name="Warehouse">The receiving warehouse.</param>
/// <param name="SupplierDdtNumber">The supplier delivery note number.</param>
/// <param name="SupplierDdtDate">The supplier delivery note date.</param>
/// <param name="PhysicalArrivalDate">The day the goods arrived.</param>
/// <param name="CarrierName">The carrier.</param>
/// <param name="TrackingNumber">The carrier tracking number.</param>
/// <param name="PackageCount">The number of packages.</param>
/// <param name="PackageCondition">The condition of the packages.</param>
/// <param name="PackageConditionNotes">The notes on the condition of the packages.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Lines">The lines.</param>
public sealed record GoodsReceiptVoucherDto(
    string ReceiptNumber,
    string Status,
    DateTime GeneratedAt,
    string? PurchaseOrderNumber,
    VoucherPartyDto Supplier,
    VoucherPartyDto? Warehouse,
    string SupplierDdtNumber,
    DateOnly? SupplierDdtDate,
    DateOnly PhysicalArrivalDate,
    string? CarrierName,
    string? TrackingNumber,
    int PackageCount,
    string PackageCondition,
    string? PackageConditionNotes,
    string? Notes,
    IReadOnlyList<VoucherLineDto> Lines);

// <copyright file="SerialRecallReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The recall dossier of a serial number (the legacy "LotRecallService::serialRecallReport"): the serial number itself, where it went and,
/// when it belongs to a lot, the recall report of that lot.
/// </summary>
/// <param name="SubjectType">Always "serial".</param>
/// <param name="SerialId">The serial number record.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="Status">The lifecycle status of the serial number.</param>
/// <param name="ComplianceStatus">The compliance status.</param>
/// <param name="BlockReason">Why the serial number is restricted.</param>
/// <param name="OnHandQuantity">1 when the serial number is in stock or reserved, else 0.</param>
/// <param name="DeliveredQuantity">1 when the serial number shipped on a delivery note, else 0.</param>
/// <param name="GeneratedAt">When the dossier was produced (UTC).</param>
/// <param name="Delivery">Where the serial number went, or <see langword="null"/> when it never shipped.</param>
/// <param name="LotReport">The recall report of the lot the serial number belongs to, or <see langword="null"/> without a lot.</param>
public sealed record SerialRecallReportDto(
    string SubjectType,
    Guid SerialId,
    string SerialNumber,
    string? Sku,
    string? ItemName,
    string Status,
    string ComplianceStatus,
    string? BlockReason,
    decimal OnHandQuantity,
    decimal DeliveredQuantity,
    DateTime GeneratedAt,
    SerialRecallDeliveryDto? Delivery,
    LotRecallReportDto? LotReport);

// <copyright file="LotRecallSerialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A serial number of an affected lot.
/// </summary>
/// <param name="SerialId">The serial number record.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="Status">The status.</param>
/// <param name="ComplianceStatus">The compliance status.</param>
/// <param name="WarehouseName">The warehouse the unit is in.</param>
/// <param name="WarrantyStartDate">The start of the warranty.</param>
/// <param name="WarrantyEndDate">The end of the warranty.</param>
public sealed record LotRecallSerialDto(
    Guid SerialId,
    string SerialNumber,
    string? Sku,
    string? ItemName,
    string Status,
    string ComplianceStatus,
    string? WarehouseName,
    DateOnly? WarrantyStartDate,
    DateOnly? WarrantyEndDate);

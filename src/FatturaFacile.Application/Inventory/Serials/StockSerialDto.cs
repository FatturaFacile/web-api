// <copyright file="StockSerialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// A serial number (the legacy "StockSerialResource"). The delivery note and invoice numbers of the legacy resource are not resolved yet,
/// only their identifiers.
/// </summary>
/// <param name="Id">The serial number record.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="ProductId">The product of the item, if any.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="StockLotId">The lot, if any (the same value as the lot).</param>
/// <param name="SerialNumber">The serial number text.</param>
/// <param name="Status">The lifecycle status.</param>
/// <param name="ComplianceStatus">The compliance status; "released" when the serial number was never restricted.</param>
/// <param name="IsRestricted">Whether the serial number is quarantined or blocked.</param>
/// <param name="BlockReason">Why the serial number is restricted, if it is.</param>
/// <param name="BlockedAt">When the serial number was restricted, if it is.</param>
/// <param name="BlockedBy">The user who restricted the serial number, if it is restricted.</param>
/// <param name="CurrentWarehouseId">The warehouse the serial number is in, if any.</param>
/// <param name="CurrentWarehouseBinId">The bin the serial number is in, if any.</param>
/// <param name="CurrentLocationId">The bin the serial number is in, if any (the same value as the bin).</param>
/// <param name="WarrantyMonths">The warranty period in months; 24 when none was entered.</param>
/// <param name="WarrantyStartDate">The start of the warranty, if any.</param>
/// <param name="WarrantyEndDate">The end of the warranty, if any.</param>
/// <param name="WarrantyActive">Whether the warranty covers today.</param>
/// <param name="WarrantyDaysRemaining">The days of warranty left, if the warranty is active.</param>
/// <param name="WarrantyTerms">The warranty terms, if any.</param>
/// <param name="CustomerId">The customer the serial number was sold to, if any.</param>
/// <param name="SalesDdtId">The delivery note the serial number left with, if any.</param>
/// <param name="InvoiceId">The invoice the serial number was sold with, if any.</param>
/// <param name="PurchaseDate">The purchase date, if any.</param>
/// <param name="PurchaseValue">The purchase value, if any.</param>
/// <param name="PurchaseCurrency">The currency of the purchase value, if any.</param>
/// <param name="Notes">The notes, if any.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="LotNumber">The number of the lot, if any.</param>
/// <param name="WarehouseName">The name of the warehouse, if any.</param>
/// <param name="BinCode">The code of the bin, if any.</param>
/// <param name="CustomerName">The name of the customer, if any.</param>
/// <param name="CreatedAt">When the serial number was recorded.</param>
public sealed record StockSerialDto(
    Guid Id,
    Guid StockItemId,
    Guid? ProductId,
    Guid? LotId,
    Guid? StockLotId,
    string SerialNumber,
    string Status,
    string ComplianceStatus,
    bool IsRestricted,
    string? BlockReason,
    DateTime? BlockedAt,
    Guid? BlockedBy,
    Guid? CurrentWarehouseId,
    Guid? CurrentWarehouseBinId,
    Guid? CurrentLocationId,
    int WarrantyMonths,
    DateOnly? WarrantyStartDate,
    DateOnly? WarrantyEndDate,
    bool WarrantyActive,
    int? WarrantyDaysRemaining,
    string? WarrantyTerms,
    Guid? CustomerId,
    Guid? SalesDdtId,
    Guid? InvoiceId,
    DateOnly? PurchaseDate,
    decimal? PurchaseValue,
    string? PurchaseCurrency,
    string? Notes,
    string? Sku,
    string? ItemName,
    string? LotNumber,
    string? WarehouseName,
    string? BinCode,
    string? CustomerName,
    DateTime? CreatedAt);

// <copyright file="StockLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// A stock lot with its item, supplier, stock and (on a single read) its serial numbers.
/// </summary>
/// <param name="Id">The lot.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="ProductId">The catalogue product.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="LotLevel">The lot level.</param>
/// <param name="SupplierLotNumber">The lot number of the supplier.</param>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="ManufacturingDate">The manufacturing date.</param>
/// <param name="ProductionDate">The production date.</param>
/// <param name="ExpirationDate">The expiration date.</param>
/// <param name="BestBeforeDate">The best-before date.</param>
/// <param name="RemovalAlertDate">The removal alert date.</param>
/// <param name="SerialOrSscc">The serial number or SSCC.</param>
/// <param name="QuarantinedAt">When a stock move put the lot in quarantine.</param>
/// <param name="QuarantineReason">Why a stock move put the lot in quarantine.</param>
/// <param name="QuarantineLocationId">The quarantine bin.</param>
/// <param name="ReceivedAt">The reception date.</param>
/// <param name="IsQuarantined">Whether the lot is quarantined.</param>
/// <param name="ComplianceStatus">The effective compliance status (a released lot past its expiry is "expired").</param>
/// <param name="BlockReason">Why the lot is blocked.</param>
/// <param name="BlockedAt">When the lot was blocked.</param>
/// <param name="BlockedBy">The user that blocked the lot.</param>
/// <param name="CertificationScheme">The certification scheme.</param>
/// <param name="CertificationReference">The certification reference.</param>
/// <param name="CertificationDate">The certification date.</param>
/// <param name="CoaReference">The certificate of analysis reference.</param>
/// <param name="CoaOriginalName">The file name of the uploaded certificate of analysis.</param>
/// <param name="HasCoa">Whether a certificate of analysis file was uploaded.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="OnHandQuantity">The quantity on hand over every bin.</param>
/// <param name="AvailableQuantity">The quantity on hand less the reserved one.</param>
/// <param name="Quants">The stock of the lot per bin.</param>
/// <param name="SerialNumbers">The serial numbers of the lot (only when a single lot is read).</param>
/// <param name="CreatedAt">When the lot was created.</param>
public sealed record StockLotDto(
    Guid Id,
    Guid StockItemId,
    Guid? ProductId,
    string LotNumber,
    string LotLevel,
    string? SupplierLotNumber,
    Guid? SupplierId,
    DateOnly? ManufacturingDate,
    DateOnly? ProductionDate,
    DateOnly? ExpirationDate,
    DateOnly? BestBeforeDate,
    DateOnly? RemovalAlertDate,
    string? SerialOrSscc,
    DateTime? QuarantinedAt,
    string? QuarantineReason,
    Guid? QuarantineLocationId,
    DateOnly? ReceivedAt,
    bool IsQuarantined,
    string ComplianceStatus,
    string? BlockReason,
    DateTime? BlockedAt,
    Guid? BlockedBy,
    string? CertificationScheme,
    string? CertificationReference,
    DateOnly? CertificationDate,
    string? CoaReference,
    string? CoaOriginalName,
    bool HasCoa,
    string? Notes,
    string? Sku,
    string? ItemName,
    string? SupplierName,
    decimal OnHandQuantity,
    decimal AvailableQuantity,
    IReadOnlyList<StockLotQuantDto> Quants,
    IReadOnlyList<StockLotSerialDto>? SerialNumbers,
    DateTime? CreatedAt);

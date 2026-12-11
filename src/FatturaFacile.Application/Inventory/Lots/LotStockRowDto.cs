// <copyright file="LotStockRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// The stock of one lot in one warehouse.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="ExpirationDate">The expiration date.</param>
/// <param name="ComplianceStatus">The effective compliance status.</param>
/// <param name="IsQuarantined">Whether the lot is quarantined.</param>
/// <param name="CertificationScheme">The certification scheme.</param>
/// <param name="CertificationReference">The certification reference.</param>
/// <param name="CertificationDate">The certification date.</param>
/// <param name="QuantityOnHand">The quantity on hand.</param>
/// <param name="QuantityReserved">The reserved quantity.</param>
public sealed record LotStockRowDto(
    Guid LotId,
    string? LotNumber,
    Guid StockItemId,
    Guid? WarehouseId,
    DateOnly? ExpirationDate,
    string ComplianceStatus,
    bool IsQuarantined,
    string? CertificationScheme,
    string? CertificationReference,
    DateOnly? CertificationDate,
    decimal QuantityOnHand,
    decimal QuantityReserved);

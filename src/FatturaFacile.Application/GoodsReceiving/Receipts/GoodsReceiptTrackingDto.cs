// <copyright file="GoodsReceiptTrackingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// The lot, serial number and expiry of a part of a receipt line.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="ExpirationDate">The expiration date.</param>
/// <param name="ManufacturingDate">The manufacturing date.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="StorageLocationId">The storage location.</param>
/// <param name="StorageLocationCode">The code of the storage location.</param>
public sealed record GoodsReceiptTrackingDto(
    Guid Id,
    string? LotNumber,
    string? SerialNumber,
    DateOnly? ExpirationDate,
    DateOnly? ManufacturingDate,
    decimal Quantity,
    Guid? StorageLocationId,
    string? StorageLocationCode);

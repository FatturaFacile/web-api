// <copyright file="VoucherTrackingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// A lot or serial number entry of a voucher line.
/// </summary>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="ExpirationDate">The expiration date.</param>
/// <param name="ManufacturingDate">The manufacturing date.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="StorageLocation">The code of the storage location.</param>
public sealed record VoucherTrackingDto(
    string? LotNumber,
    string? SerialNumber,
    DateOnly? ExpirationDate,
    DateOnly? ManufacturingDate,
    decimal Quantity,
    string? StorageLocation);

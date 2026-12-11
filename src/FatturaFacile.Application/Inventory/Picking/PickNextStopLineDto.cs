// <copyright file="PickNextStopLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The stop a picker walks to next, with the bin and lot barcodes to scan.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="SequenceNumber">The position in the walk.</param>
/// <param name="BinCode">The code of the bin.</param>
/// <param name="BinBarcode">The barcode of the bin.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="ItemName">The item name.</param>
/// <param name="LotNumber">The lot number, if any.</param>
/// <param name="ExpirationDate">The expiration date of the lot, if any.</param>
/// <param name="QuantityToPick">The quantity to pick, with four decimals.</param>
public sealed record PickNextStopLineDto(
    Guid Id,
    int SequenceNumber,
    string? BinCode,
    string? BinBarcode,
    Guid StockItemId,
    string? Sku,
    string? ItemName,
    string? LotNumber,
    DateOnly? ExpirationDate,
    string QuantityToPick);

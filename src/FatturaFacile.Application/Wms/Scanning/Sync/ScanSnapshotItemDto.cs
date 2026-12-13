// <copyright file="ScanSnapshotItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// An item of the offline snapshot.
/// </summary>
/// <param name="Id">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="TrackingType">The tracking.</param>
/// <param name="Gtin">The barcode.</param>
/// <param name="BarcodeCustom">The company barcode.</param>
/// <param name="ProductBarcode">The barcode of the catalog product.</param>
public sealed record ScanSnapshotItemDto(
    Guid Id,
    string Sku,
    string Name,
    string Uom,
    string TrackingType,
    string? Gtin,
    string? BarcodeCustom,
    string? ProductBarcode);

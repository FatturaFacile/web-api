// <copyright file="ScannedItemInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The item a scan points at.
/// </summary>
/// <param name="Id">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="TrackingType">none, lot or serial.</param>
/// <param name="Gtin">The barcode.</param>
/// <param name="ProductId">The catalog product.</param>
public sealed record ScannedItemInfo(Guid Id, string Sku, string Name, string Uom, string TrackingType, string? Gtin, Guid? ProductId);

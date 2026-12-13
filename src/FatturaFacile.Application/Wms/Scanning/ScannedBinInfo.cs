// <copyright file="ScannedBinInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The bin a scan points at.
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The code.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="BinType">The type.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="ZoneType">The type of the zone.</param>
/// <param name="IsLocked">Whether the bin is locked.</param>
public sealed record ScannedBinInfo(Guid Id, string Code, string Barcode, string BinType, Guid? WarehouseId, Guid? ZoneId, string? ZoneType, bool IsLocked);

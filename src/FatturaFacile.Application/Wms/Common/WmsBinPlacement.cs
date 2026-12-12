// <copyright file="WmsBinPlacement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// A bin with the zone and the warehouse it lies in (the Laravel "WarehouseBins" query: bin, rack, aisle, zone).
/// </summary>
/// <param name="BinId">The bin.</param>
/// <param name="Code">The bin code.</param>
/// <param name="Barcode">The bin barcode.</param>
/// <param name="BinType">The bin type.</param>
/// <param name="IsLocked">Whether the bin is locked.</param>
/// <param name="PickSequence">The position of the bin on the pick path.</param>
/// <param name="ZoneId">The zone of the bin.</param>
/// <param name="WarehouseId">The warehouse of the zone.</param>
public sealed record WmsBinPlacement(Guid BinId, string Code, string Barcode, string BinType, bool IsLocked, int? PickSequence, Guid ZoneId, Guid WarehouseId);

// <copyright file="WarehouseLocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// A storage bin of a warehouse with its position in the zone, aisle and rack hierarchy.
/// </summary>
/// <param name="Id">The bin identifier.</param>
/// <param name="Code">The bin code.</param>
/// <param name="Path">The path "zone-aisle-rack-bin".</param>
/// <param name="ZoneType">The type of the zone the bin is in.</param>
public sealed record WarehouseLocation(Guid Id, string Code, string Path, string ZoneType);

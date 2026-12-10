// <copyright file="BinLocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// A bin with the path of the location tree it hangs under.
/// </summary>
/// <param name="BinId">The bin.</param>
/// <param name="WarehouseId">The warehouse of its zone.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="ZoneCode">The zone code.</param>
/// <param name="ZoneType">The zone type.</param>
/// <param name="AisleCode">The aisle code.</param>
/// <param name="RackCode">The rack code.</param>
public sealed record BinLocation(Guid BinId, Guid WarehouseId, Guid ZoneId, string ZoneCode, string ZoneType, string AisleCode, string RackCode);

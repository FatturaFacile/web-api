// <copyright file="PalletBuildGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// The grid columns of pallet builds.
/// </summary>
public static class PalletBuildGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<PalletBuild> Map { get; } = new GridColumnMap<PalletBuild>()
        .Add("id", b => b.Id)
        .Add("warehouse_id", b => b.WarehouseId)
        .Add("destination_key", b => b.DestinationKey)
        .Add("carrier", b => b.Carrier)
        .Add("status", b => b.Status)
        .Add("parcels_count", b => b.ParcelsCount)
        .Add("gross_weight_kg", b => b.GrossWeightKg)
        .Add("created_at", b => b.CreatedAt);
}

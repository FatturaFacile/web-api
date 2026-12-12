// <copyright file="PackingStationGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// The columns of the packing station grid.
/// </summary>
public static class PackingStationGridColumns
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<PackingStation> Map { get; } = new GridColumnMap<PackingStation>()
        .Add("id", s => s.Id)
        .Add("warehouse_id", s => s.WarehouseId)
        .Add("code", s => s.Code)
        .Add("name", s => s.Name)
        .Add("scale_mode", s => s.ScaleMode)
        .Add("is_active", s => s.IsActive)
        .Add("created_at", s => s.CreatedAt);
}

// <copyright file="LoadUnitGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The columns of the load units grid.
/// </summary>
public static class LoadUnitGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<LoadUnit> Map { get; } = new GridColumnMap<LoadUnit>()
        .Add("id", u => u.Id)
        .Add("warehouse_id", u => u.WarehouseId)
        .Add("bin_id", u => u.BinId)
        .Add("parent_load_unit_id", u => u.ParentLoadUnitId)
        .Add("lpn", u => u.Lpn)
        .Add("sscc", u => u.Sscc)
        .Add("container_type", u => u.ContainerType)
        .Add("status", u => u.Status)
        .Add("tare_weight_kg", u => u.TareWeightKg)
        .Add("max_weight_kg", u => u.MaxWeightKg)
        .Add("is_hazmat", u => u.IsHazmat)
        .Add("sealed_at", u => u.SealedAt)
        .Add("shipped_at", u => u.ShippedAt)
        .Add("created_at", u => u.CreatedAt);
}

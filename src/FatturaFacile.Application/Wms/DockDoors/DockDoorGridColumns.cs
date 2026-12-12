// <copyright file="DockDoorGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// The columns of the dock doors grid.
/// </summary>
public static class DockDoorGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<DockDoor> Map { get; } = new GridColumnMap<DockDoor>()
        .Add("id", d => d.Id)
        .Add("warehouse_id", d => d.WarehouseId)
        .Add("code", d => d.Code)
        .Add("name", d => d.Name)
        .Add("direction", d => d.Direction)
        .Add("is_active", d => d.IsActive)
        .Add("created_at", d => d.CreatedAt);
}

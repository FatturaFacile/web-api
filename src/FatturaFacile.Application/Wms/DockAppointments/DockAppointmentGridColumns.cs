// <copyright file="DockAppointmentGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// The columns of the dock appointments grid.
/// </summary>
public static class DockAppointmentGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<DockAppointment> Map { get; } = new GridColumnMap<DockAppointment>()
        .Add("id", a => a.Id)
        .Add("dock_door_id", a => a.DockDoorId)
        .Add("warehouse_id", a => a.WarehouseId)
        .Add("carrier_name", a => a.CarrierName)
        .Add("reference", a => a.Reference)
        .Add("direction", a => a.Direction)
        .Add("status", a => a.Status)
        .Add("starts_at", a => a.StartsAt)
        .Add("ends_at", a => a.EndsAt)
        .Add("created_at", a => a.CreatedAt);
}

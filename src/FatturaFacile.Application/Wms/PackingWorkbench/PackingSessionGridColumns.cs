// <copyright file="PackingSessionGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>The columns of the packing sessions grid.</summary>
public static class PackingSessionGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<PackingSession> Map { get; } = new GridColumnMap<PackingSession>()
        .Add("id", s => s.Id)
        .Add("picking_wave_id", s => s.PickingWaveId)
        .Add("sales_order_id", s => s.SalesOrderId)
        .Add("packing_station_id", s => s.PackingStationId)
        .Add("operator_user_id", s => s.OperatorUserId)
        .Add("status", s => s.Status)
        .Add("delivery_note_number", s => s.DeliveryNoteNumber)
        .Add("started_at", s => s.StartedAt)
        .Add("closed_at", s => s.ClosedAt);
}

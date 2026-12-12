// <copyright file="CrossDockGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The sortable and filterable columns of the cross-dock orders.
/// </summary>
public static class CrossDockGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<CrossDockOrder> Map { get; } = new GridColumnMap<CrossDockOrder>()
        .Add("id", o => o.Id)
        .Add("number", o => o.Number)
        .Add("warehouse_id", o => o.WarehouseId)
        .Add("status", o => o.Status)
        .Add("inbound_reference", o => o.InboundReference)
        .Add("outbound_reference", o => o.OutboundReference)
        .Add("planned_inbound_at", o => o.PlannedInboundAt)
        .Add("planned_outbound_at", o => o.PlannedOutboundAt)
        .Add("created_at", o => o.CreatedAt);
}

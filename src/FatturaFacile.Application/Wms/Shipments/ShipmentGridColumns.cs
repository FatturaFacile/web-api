// <copyright file="ShipmentGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The grid columns of shipments.
/// </summary>
public static class ShipmentGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<WmsShipment> Map { get; } = new GridColumnMap<WmsShipment>()
        .Add("id", s => s.Id)
        .Add("shipment_number", s => s.ShipmentNumber)
        .Add("tracking_number", s => s.TrackingNumber)
        .Add("warehouse_id", s => s.WarehouseId)
        .Add("carrier_service_id", s => s.CarrierServiceId)
        .Add("status", s => s.Status)
        .Add("destination_country", s => s.DestinationCountry)
        .Add("planned_at", s => s.PlannedAt)
        .Add("dispatched_at", s => s.DispatchedAt)
        .Add("created_at", s => s.CreatedAt);
}

// <copyright file="PortalDeliveryNoteListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Grid column mappings for customer portal delivery notes.
/// </summary>
public static class PortalDeliveryNoteListing
{
    /// <summary>Gets the grid columns for portal delivery notes.</summary>
    public static GridColumnMap<DeliveryNote> Columns { get; } = new GridColumnMap<DeliveryNote>()
        .Add("id", n => n.Id)
        .Add("ddt_number", n => n.DdtNumber)
        .Add("sales_order_id", n => n.SalesOrderId)
        .Add("date", n => n.Date)
        .Add("packages_count", n => n.PackagesCount)
        .Add("shipping_status", n => n.ShippingStatus)
        .Add("shipped_at", n => n.ShippedAt)
        .Add("delivered_at", n => n.DeliveredAt)
        .Add("carrier_name", n => n.CarrierName)
        .Add("tracking_number", n => n.TrackingNumber);
}

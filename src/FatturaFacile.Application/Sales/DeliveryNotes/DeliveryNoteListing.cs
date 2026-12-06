// <copyright file="DeliveryNoteListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Listing rules of the delivery notes: the grid columns.
/// </summary>
public static class DeliveryNoteListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<DeliveryNote> Columns { get; } = new GridColumnMap<DeliveryNote>()
        .Add("id", n => n.Id)
        .Add("tenant_id", n => n.TenantId)
        .Add("contact_id", n => n.ContactId)
        .Add("sales_order_id", n => n.SalesOrderId)
        .Add("ddt_number", n => n.DdtNumber)
        .Add("date", n => n.Date)
        .Add("transport_reason", n => n.TransportReason)
        .Add("goods_appearance", n => n.GoodsAppearance)
        .Add("packages_count", n => n.PackagesCount)
        .Add("gross_weight_kg", n => n.GrossWeightKg)
        .Add("net_weight_kg", n => n.NetWeightKg)
        .Add("carrier_name", n => n.CarrierName)
        .Add("carrier_license_plate", n => n.CarrierLicensePlate)
        .Add("departure_time", n => n.DepartureTime)
        .Add("notes", n => n.Notes)
        .Add("shipping_address", n => n.ShippingAddress)
        .Add("courier", n => n.Courier)
        .Add("tracking_number", n => n.TrackingNumber)
        .Add("shipping_terms", n => n.ShippingTerms)
        .Add("transport_by", n => n.TransportBy)
        .Add("warehouse_id", n => n.WarehouseId)
        .Add("show_prices", n => n.ShowPrices)
        .Add("status", n => n.Status)
        .Add("shipping_status", n => n.ShippingStatus)
        .Add("shipped_at", n => n.ShippedAt)
        .Add("delivered_at", n => n.DeliveredAt)
        .Add("type", n => n.Type)
        .Add("created_at", n => n.CreatedAt)
        .Add("updated_at", n => n.UpdatedAt);
}

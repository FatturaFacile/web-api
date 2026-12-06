// <copyright file="SbcVanSellingRouteListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.VanRoutes;

/// <summary>
/// Listing rules of the van selling route records: the grid columns and the order.
/// </summary>
public sealed class SbcVanSellingRouteListing : ISbcListing<SbcVanSellingRoute>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcVanSellingRoute> Columns { get; } = new GridColumnMap<SbcVanSellingRoute>()
        .Add("id", e => e.Id)
        .Add("route_code", e => e.RouteCode)
        .Add("driver_agent_name", e => e.DriverAgentName)
        .Add("vehicle_plate", e => e.VehiclePlate)
        .Add("traveling_warehouse_code", e => e.TravelingWarehouseCode)
        .Add("document_series_sezionale", e => e.DocumentSeriesSezionale)
        .Add("loaded_stock_qty", e => e.LoadedStockQty)
        .Add("sold_stock_qty", e => e.SoldStockQty)
        .Add("returned_unsold_qty", e => e.ReturnedUnsoldQty)
        .Add("stock_variance_qty", e => e.StockVarianceQty)
        .Add("expected_cash_amount", e => e.ExpectedCashAmount)
        .Add("collected_cash_amount", e => e.CollectedCashAmount)
        .Add("electronic_payment_amount", e => e.ElectronicPaymentAmount)
        .Add("cash_discrepancy_amount", e => e.CashDiscrepancyAmount)
        .Add("currency", e => e.Currency)
        .Add("bluetooth_escpos_payload", e => e.BluetoothEscposPayload)
        .Add("offline_sync_batch_id", e => e.OfflineSyncBatchId)
        .Add("reconciliation_status", e => e.ReconciliationStatus)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcVanSellingRoute> Order(IQueryable<SbcVanSellingRoute> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}

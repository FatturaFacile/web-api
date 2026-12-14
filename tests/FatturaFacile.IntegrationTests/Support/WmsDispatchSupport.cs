// <copyright file="WmsDispatchSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and calls shared by the dispatch tests.
/// </summary>
public static class WmsDispatchSupport
{
    private const string Units = "/api/v1/wms/load-units";

    /// <summary>Creates a load unit through the API.</summary>
    /// <param name="client">The client.</param>
    /// <param name="floor">The floor.</param>
    /// <param name="type">The container type.</param>
    /// <param name="bin">The bin.</param>
    /// <returns>The unit id.</returns>
    public static Task<Guid> CreateUnitAsync(this HttpClient client, WmsFloorWorld floor, string type, Guid bin)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(floor);
        return CreateUnitAsyncCoreAsync(client, floor, type, bin);
    }

    /// <summary>Posts a load unit action.</summary>
    /// <param name="client">The client.</param>
    /// <param name="unit">The unit.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> UnitActionAsync(this HttpClient client, Guid unit, string action, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Units}/{unit}/{action}", body);
    }

    /// <summary>Gets the stock of an item in a bin.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="bin">The bin.</param>
    /// <param name="item">The item.</param>
    /// <returns>The quantity on hand.</returns>
    public static Task<decimal> StockOnHandAsync(this ApiFactory factory, Guid bin, Guid item)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
            (await ctx.Set<StockQuant>().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(q => q.WarehouseBinId == bin && q.StockItemId == item).ToListAsync()).Sum(q => q.QuantityOnHand));
    }

    /// <summary>Opens a physical count that freezes the warehouse.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <returns>The session id.</returns>
    public static Task<Guid> FreezeWarehouseAsync(this ApiFactory factory, Guid tenantId, Guid warehouse)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var session = new InventoryCountSession(warehouse, "CNT-" + Guid.NewGuid().ToString("N")[..8], "spot_check", DateOnly.FromDateTime(DateTime.UtcNow));
            session.AssignTenant(tenantId);
            session.FreezeNow(DateTime.UtcNow);
            _ = ctx.Set<InventoryCountSession>().Add(session);
            _ = await ctx.SaveChangesAsync();
            return session.Id;
        });
    }

    /// <summary>Cancels a physical count.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="sessionId">The session.</param>
    /// <returns>A task.</returns>
    public static Task CancelCountAsync(this ApiFactory factory, Guid sessionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var session = await ctx.Set<InventoryCountSession>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(s => s.Id == sessionId);
            ctx.Entry(session).Property(nameof(InventoryCountSession.Status)).CurrentValue = InventoryCountSession.Cancelled;
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Closes an inventory period far in the future.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <returns>A task.</returns>
    public static Task ClosePeriodAsync(this ApiFactory factory, Guid tenantId, Guid warehouse)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var closing = new InventoryPeriodClosing(warehouse, "2099-01");
            closing.AssignTenant(tenantId);
            _ = ctx.Set<InventoryPeriodClosing>().Add(closing);
            ctx.Entry(closing).Property(nameof(InventoryPeriodClosing.PeriodStart)).CurrentValue = new DateOnly(2099, 1, 1);
            ctx.Entry(closing).Property(nameof(InventoryPeriodClosing.PeriodEnd)).CurrentValue = new DateOnly(2099, 1, 31);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Seeds a sales order shipping to an address with one closed parcel.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="stationId">The packing station.</param>
    /// <param name="address">The shipping address.</param>
    /// <param name="measure">The parcel size and weight.</param>
    /// <returns>The sales order id.</returns>
    public static Task<Guid> AddClosedParcelAsync(this ApiFactory factory, Guid tenantId, Guid stationId, string address, ParcelMeasure measure)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddClosedParcelAsyncCoreAsync(factory, tenantId, stationId, address, measure);
    }

    private static async Task<Guid> CreateUnitAsyncCoreAsync(HttpClient client, WmsFloorWorld floor, string type, Guid bin)
    {
        using var response = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = type, bin_id = bin });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<Guid> AddClosedParcelAsyncCoreAsync(ApiFactory factory, Guid tenantId, Guid stationId, string address, ParcelMeasure measure)
    {
        var customer = await factory.AddContactAsync(tenantId, "Parcel " + Guid.NewGuid().ToString("N")[..8]);
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var order = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], DateOnly.FromDateTime(DateTime.UtcNow), "EUR");
            order.AssignTenant(tenantId);
            order.SetCommercialTerms(null, null, null, "DHL");
            _ = ctx.Set<SalesOrder>().Add(order);
            ctx.Entry(order).Property(nameof(SalesOrder.ShippingAddress)).CurrentValue = address;
            var session = new PackingSession(stationId);
            session.AssignTenant(tenantId);
            _ = ctx.Set<PackingSession>().Add(session);
            var parcel = new ShipmentParcel(session.Id, order.Id, 1);
            parcel.AssignTenant(tenantId);
            parcel.Close(Guid.NewGuid(), null, measure);
            _ = ctx.Set<ShipmentParcel>().Add(parcel);
            _ = await ctx.SaveChangesAsync();
            return order.Id;
        });
    }
}

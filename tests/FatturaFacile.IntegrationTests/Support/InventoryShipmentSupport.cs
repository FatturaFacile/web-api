// <copyright file="InventoryShipmentSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and reading helpers of the shipment HTTP tests.
/// </summary>
public static class InventoryShipmentSupport
{
    /// <summary>
    /// Adds a shipment of a carrier that was booked outside the API.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="carrierId">The carrier.</param>
    /// <param name="status">The status of the shipment.</param>
    /// <returns>The shipment.</returns>
    public static Task<Guid> AddShipmentAsync(this ApiFactory factory, Guid tenantId, Guid carrierId, string status = Shipment.Booked)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var shipment = new Shipment(carrierId, "SHP-" + Guid.NewGuid().ToString("N")[..8], /*lang=json,strict*/ "{\"name\":\"Mario\"}");
            shipment.AssignTenant(tenantId);
            shipment.Book("TRK-1", carrierReference: null, "pdf", Convert.ToBase64String("PDF"u8));
            _ = shipment.MoveTo(status, DateTime.UtcNow);
            _ = ctx.Shipments.Add(shipment);
            _ = await ctx.SaveChangesAsync();
            return shipment.Id;
        });
    }

    /// <summary>
    /// Counts the tracking events of a shipment as stored.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="shipmentId">The shipment.</param>
    /// <returns>The number of events.</returns>
    public static Task<int> TrackingEventCountAsync(this ApiFactory factory, Guid shipmentId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => await ctx.ShipmentTrackingEvents.IgnoreQueryFilters().CountAsync(e => e.ShipmentId == shipmentId));
    }
}

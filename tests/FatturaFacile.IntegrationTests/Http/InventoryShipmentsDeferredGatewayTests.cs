// <copyright file="InventoryShipmentsDeferredGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryShipmentsDeferredGatewayTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Carriers = InventoryTestSupport.Root + "/carriers";
    private const string Shipments = InventoryTestSupport.Root + "/shipments";

    [Fact]
    public async Task RealDrivers_AnswerBadGateway_ForBookingTrackingAndCancellation_UntilTheyArePorted()
    {
        var world = await factory.SeedInventoryWorldAsync("ShipD");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ups = await owner.CreateAsync(Carriers, InventoryCarrierBodies.Ups("UPS-D"));
        var dhl = await owner.CreateAsync(Carriers, InventoryCarrierBodies.Dhl("DHL-D"));
        var upsShipment = await factory.AddShipmentAsync(world.Tenant, Guid.Parse(ups.Id()));
        var dhlShipment = await factory.AddShipmentAsync(world.Tenant, Guid.Parse(dhl.Id()));

        using var book = await owner.PostAsJsonAsync(Shipments, new { shipping_carrier_id = ups.Id(), recipient = InventoryCarrierBodies.Recipient });
        using var refresh = await owner.PostAsync($"{Shipments}/{upsShipment}/refresh", content: null);
        using var cancelWithCarrier = await owner.PostAsync($"{Shipments}/{upsShipment}/cancel", content: null);
        using var cancelInApp = await owner.PostAsync($"{Shipments}/{dhlShipment}/cancel", content: null);

        Assert.Equal(HttpStatusCode.BadGateway, book.StatusCode);
        Assert.Equal(HttpStatusCode.BadGateway, refresh.StatusCode);
        Assert.Equal(HttpStatusCode.BadGateway, cancelWithCarrier.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelInApp.StatusCode);
        Assert.False((await cancelInApp.DataAsync()).GetProperty("carrier_notified").GetBoolean());
        Assert.Equal(0, await factory.TrackingEventCountAsync(upsShipment));
    }
}

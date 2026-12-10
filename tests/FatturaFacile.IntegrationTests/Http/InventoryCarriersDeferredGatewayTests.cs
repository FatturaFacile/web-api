// <copyright file="InventoryCarriersDeferredGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCarriersDeferredGatewayTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task RealDrivers_AnswerBadGateway_UntilTheyArePorted()
    {
        var world = await factory.SeedInventoryWorldAsync("CarD");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string root = InventoryTestSupport.Root + "/carriers";

        var created = await client.CreateAsync(root, InventoryCarrierBodies.Dhl("DHL-D"));
        using var test = await client.PostAsync($"{root}/{created.Id()}/test-connection", content: null);

        Assert.Equal(HttpStatusCode.BadGateway, test.StatusCode);
    }
}

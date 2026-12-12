// <copyright file="InventoryPersistentCostLayerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPersistentCostLayerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Layers = InventoryTestSupport.Root + "/valuation/cost-layers";

    [Fact]
    public async Task CostLayers_ArePersisted_SoARepeatedReadReturnsTheSameLayers()
    {
        var world = await factory.SeedInventoryWorldAsync("PersistLayers");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (null, stock.Bin), 100m, DateTime.UtcNow.AddDays(-3));
        await factory.AddMovementAsync(world.Tenant, stock.ItemB, (stock.Bin, null), 30m, DateTime.UtcNow.AddDays(-2));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.GetAtAsync($"{Layers}?item_id={stock.ItemB}");
        using var second = await owner.GetAtAsync($"{Layers}?item_id={stock.ItemB}");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var before = (await first.DataAsync()).EnumerateArray().Select(l => (l.GetProperty("id").GetString(), l.GetProperty("remaining_quantity").GetDecimal())).ToList();
        var after = (await second.DataAsync()).EnumerateArray().Select(l => (l.GetProperty("id").GetString(), l.GetProperty("remaining_quantity").GetDecimal())).ToList();
        Assert.NotEmpty(before);
        Assert.Equal(before, after);
    }
}

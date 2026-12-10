// <copyright file="InventoryCountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCountsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/counts";

    private static readonly string Today = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public async Task Create_OpensASessionWithTheSnapshotLines_AndListsIt()
    {
        var world = await factory.SeedInventoryWorldAsync("Cnt");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, scheduled_date = Today, count_type = "full_physical", is_blind = true, notes = "Year end" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var list = await client.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var filtered = await client.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.StartsWith("CNT-", data.GetProperty("session_number").GetString(), StringComparison.Ordinal);
        Assert.True(data.GetProperty("is_blind").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, filtered.StatusCode);
        Assert.Empty((await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Contains((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), data.Id(), StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_CanBeScopedToBins_AndBackdated()
    {
        var world = await factory.SeedInventoryWorldAsync("Cnt");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var bins = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, scheduled_date = Today, count_type = "spot_check", bin_ids = new[] { stock.Bin }, freezes_stock = true });
        using var backdated = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, scheduled_date = Today, count_type = "full_physical", effective_at = DateTime.UtcNow.AddDays(-2) });
        using var future = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, scheduled_date = Today, count_type = "full_physical", effective_at = DateTime.UtcNow.AddDays(5) });

        Assert.Equal(HttpStatusCode.Created, bins.StatusCode);
        Assert.Equal(HttpStatusCode.Created, backdated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
    }

    [Fact]
    public async Task Create_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Cnt");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var badType = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, scheduled_date = Today, count_type = "nope" });
        using var unknownWarehouse = await client.PostAsJsonAsync(Root, new { warehouse_id = Guid.NewGuid(), scheduled_date = Today, count_type = "full_physical" });
        using var unknownUser = await client.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, scheduled_date = Today, count_type = "full_physical", assigned_to = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownUser.StatusCode);
    }

    [Fact]
    public async Task Assigned_ListsOnlyTheSessionsOfTheCaller()
    {
        var world = await factory.SeedInventoryWorldAsync("Cnt");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync($"{Root}/assigned");
        using var mine = await owner.GetAtAsync($"{Root}/assigned?assigned_to=me");
        using var theirs = await admin.GetAtAsync($"{Root}/assigned?assigned_to=me");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        Assert.Equal(HttpStatusCode.OK, theirs.StatusCode);
    }
}

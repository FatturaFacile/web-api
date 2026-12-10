// <copyright file="InventoryCycleCountPlansTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCycleCountPlansTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/cycle-count-plans";

    [Fact]
    public async Task Store_CreatesAPlanDueToday_AndListsItByName()
    {
        var world = await factory.SeedInventoryWorldAsync("Ccp");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);

        using var created = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Class A", interval_days = 30, abc_class = "A", freezes_stock = true });
        using var second = await admin.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Class B", interval_days = 7, is_active = false, next_run_on = "2027-01-15", warehouse_zone_id = (Guid?)null });
        using var list = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var other = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var all = await owner.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var plan = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("monthly", plan.GetProperty("cadence").GetString());
        Assert.Equal("A", plan.GetProperty("abc_class").GetString());
        Assert.True(plan.GetProperty("freezes_stock").GetBoolean());
        Assert.True(plan.GetProperty("is_active").GetBoolean());
        Assert.Equal(DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), plan.GetProperty("next_run_on").GetString());
        Assert.Equal(JsonValueKind.Null, plan.GetProperty("last_run_at").ValueKind);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var custom = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("custom", custom.GetProperty("cadence").GetString());
        Assert.Equal("2027-01-15", custom.GetProperty("next_run_on").GetString());
        Assert.False(custom.GetProperty("is_active").GetBoolean());
        Assert.Equal(["Class A", "Class B"], (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("name").GetString()));
        Assert.Empty((await other.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Store_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Ccp");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var badInterval = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Plan", interval_days = 0 });
        using var tooLong = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Plan", interval_days = 3661 });
        using var badClass = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Plan", interval_days = 5, abc_class = "X" });
        using var longName = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = new string('n', 151), interval_days = 5 });
        using var unknownWarehouse = await owner.PostAsJsonAsync(Root, new { warehouse_id = Guid.NewGuid(), name = "Plan", interval_days = 5 });
        using var unknownZone = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, warehouse_zone_id = Guid.NewGuid(), name = "Plan", interval_days = 5 });
        using var badFilter = await owner.GetAtAsync($"{Root}?warehouse_id=nope");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badInterval.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badClass.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longName.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownZone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    [Fact]
    public async Task Plans_AreManagerOnlyToCreate_AndTenantScoped()
    {
        var world = await factory.SeedInventoryWorldAsync("Ccp");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var actors = await InventoryCountActors.SeedAsync(factory, world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("Ccp");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var counter = await factory.CreateBearerClientAsync(actors.CounterEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var created = await owner.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Plan", interval_days = 90 });

        using var byCounter = await counter.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Mine", interval_days = 90 });
        using var byReader = await reader.PostAsJsonAsync(Root, new { warehouse_id = stock.Warehouse, name = "Mine", interval_days = 90 });
        using var readByReader = await reader.GetAtAsync(Root);
        using var readByDenied = await denied.GetAtAsync(Root);
        using var readByAnonymous = await anonymous.GetAtAsync(Root);
        using var readByStranger = await stranger.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("quarterly", (await created.ReadJsonAsync()).GetProperty("data").GetProperty("cadence").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, byCounter.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readByReader.StatusCode);
        Assert.Equal(1, (await readByReader.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, readByDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, readByAnonymous.StatusCode);
        Assert.Empty((await readByStranger.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }
}

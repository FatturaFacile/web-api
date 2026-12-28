// <copyright file="AssetCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The categories, classes, locations and fiscal rates of the asset management module.</summary>
/// <param name="factory">The API host.</param>
public sealed class AssetCatalogTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/eam";

    [Fact]
    public async Task Category_IsCreated_Read_Updated_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamCategory");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var parent = await client.CreateAsync(Root + "/categories", new { code = "MACH", name = "Machinery" });
        using var child = await client.PostAsJsonAsync(Root + "/categories", new
        {
            code = "PRESS",
            name = "Presses",
            parent_id = parent.Id(),
            asset_type = "tangible",
            depreciation_method = "declining_balance",
            useful_life_years = 8,
            statutory_rate_percent = 12.5m,
            salvage_value_percent = 5m,
            declining_balance_factor = 1.5m,
            gl_asset_account_code = "1500",
        });
        var childId = (await child.ReadJsonAsync()).GetProperty("data").Id();
        using var show = await client.GetAtAsync($"{Root}/categories/{childId}");
        using var update = await client.PutAsJsonAsync($"{Root}/categories/{childId}", new { name = "Heavy presses", is_active = false });
        using var list = await member.GetAtAsync(Root + "/categories");

        Assert.Equal(HttpStatusCode.Created, child.StatusCode);
        var created = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("PRESS", "Presses", "declining_balance", 8, "12.50", "5.00", "1500", parent.Id()), (Text(created, "code"), Text(created, "name"), Text(created, "depreciation_method"), created.GetProperty("useful_life_years").GetInt32(), Text(created, "statutory_rate_percent"), Text(created, "salvage_value_percent"), Text(created, "gl_asset_account_code"), Text(created, "parent_id")));
        Assert.Equal("MACH", Text(parent, "code"));
        Assert.True(parent.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var changed = (await update.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("PRESS", "Heavy presses", false), (Text(changed, "code"), Text(changed, "name"), changed.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(["MACH", "PRESS"], Pick(await list.ReadJsonAsync(), "MACH", "PRESS"));
    }

    [Fact]
    public async Task Category_RefusesWrongInput_UnknownRows_AndForeignTenants()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamCategoryRules");
        var foreign = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new AssetCategory { Code = "FOREIGN", Name = "Foreign" };
            row.AssignTenant(world.Foreign);
            _ = ctx.Set<AssetCategory>().Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var own = await client.CreateAsync(Root + "/categories", new { code = "OWN", name = "Own" });

        using var empty = await client.PostAsJsonAsync(Root + "/categories", new { });
        using var wrong = await client.PostAsJsonAsync(Root + "/categories", new { code = "X", name = "X", asset_type = "gold", depreciation_method = "magic", useful_life_years = 0, statutory_rate_percent = 101, parent_id = Guid.NewGuid() });
        using var duplicate = await client.PostAsJsonAsync(Root + "/categories", new { code = "OWN", name = "Again" });
        using var ownParent = await client.PutAsJsonAsync($"{Root}/categories/{own.Id()}", new { parent_id = own.Id() });
        using var blankName = await client.PutAsJsonAsync($"{Root}/categories/{own.Id()}", new { name = string.Empty });
        using var missing = await client.GetAtAsync($"{Root}/categories/{Guid.NewGuid()}");
        using var foreignShow = await client.GetAtAsync($"{Root}/categories/{foreign}");
        using var foreignUpdate = await client.PutAsJsonAsync($"{Root}/categories/{foreign}", new { name = "Hijack" });
        using var forbidden = await reader.PostAsJsonAsync(Root + "/categories", new { code = "RO", name = "Read only" });
        using var readerReads = await reader.GetAtAsync(Root + "/categories");
        using var list = await client.GetAtAsync(Root + "/categories");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("asset_type", "depreciation_method", "useful_life_years", "statutory_rate_percent", "parent_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ownParent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blankName.StatusCode);
        (await blankName.ReadJsonAsync()).AssertErrors("name");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerReads.StatusCode);
        Assert.DoesNotContain("FOREIGN", (await list.ReadJsonAsync()).Strings("code"));
    }

    [Fact]
    public async Task Class_IsCreated_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamClass");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var plain = await client.CreateAsync(Root + "/classes", new { code = "PUMP", name = "Pumps" });
        var custom = await client.CreateAsync(Root + "/classes", new { code = "LAB", name = "Laboratory", criticality = "high", default_maintenance_interval_days = 30, requires_custodian = true, requires_calibration = true });
        using var empty = await client.PostAsJsonAsync(Root + "/classes", new { });
        using var wrong = await client.PostAsJsonAsync(Root + "/classes", new { code = "BAD", name = "Bad", criticality = "extreme", default_maintenance_interval_days = 0 });
        using var duplicate = await client.PostAsJsonAsync(Root + "/classes", new { code = "PUMP", name = "Again" });
        using var forbidden = await reader.PostAsJsonAsync(Root + "/classes", new { code = "RO", name = "Read only" });
        using var list = await client.GetAtAsync(Root + "/classes");

        Assert.Equal(("medium", true), (Text(plain, "criticality"), plain.GetProperty("is_active").GetBoolean()));
        Assert.False(plain.GetProperty("requires_custodian").GetBoolean());
        Assert.Equal(("high", 30, true, true), (Text(custom, "criticality"), custom.GetProperty("default_maintenance_interval_days").GetInt32(), custom.GetProperty("requires_custodian").GetBoolean(), custom.GetProperty("requires_calibration").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("criticality", "default_maintenance_interval_days");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(["LAB", "PUMP"], Pick(await list.ReadJsonAsync(), "LAB", "PUMP"));
    }

    [Fact]
    public async Task Location_IsCreated_Updated_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamLocation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var site = await client.CreateAsync(Root + "/locations", new { code = "HQ", name = "Head office" });
        var room = await client.CreateAsync(Root + "/locations", new { code = "R1", name = "Room 1", parent_id = site.Id(), location_type = "room", city = "Lugano", country = "CH" });
        using var update = await client.PutAsJsonAsync($"{Root}/locations/{room.Id()}", new { city = "Bellinzona", address = "Via Roma 1" });
        using var empty = await client.PostAsJsonAsync(Root + "/locations", new { });
        using var wrong = await client.PostAsJsonAsync(Root + "/locations", new { code = "BAD", name = "Bad", location_type = "garage", country = "CHE", parent_id = Guid.NewGuid(), warehouse_id = Guid.NewGuid() });
        using var duplicate = await client.PostAsJsonAsync(Root + "/locations", new { code = "HQ", name = "Again" });
        using var ownParent = await client.PutAsJsonAsync($"{Root}/locations/{site.Id()}", new { parent_id = site.Id() });
        using var missing = await client.PutAsJsonAsync($"{Root}/locations/{Guid.NewGuid()}", new { name = "Ghost" });
        using var forbidden = await reader.PutAsJsonAsync($"{Root}/locations/{site.Id()}", new { name = "Nope" });
        using var list = await client.GetAtAsync(Root + "/locations");

        Assert.Equal(("facility", "HQ"), (Text(site, "location_type"), Text(site, "code")));
        Assert.Equal(("room", "Lugano", "CH", site.Id()), (Text(room, "location_type"), Text(room, "city"), Text(room, "country"), Text(room, "parent_id")));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var changed = (await update.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("R1", "Bellinzona", "Via Roma 1"), (Text(changed, "code"), Text(changed, "city"), Text(changed, "address")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("location_type", "country", "parent_id", "warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ownParent.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(["HQ", "R1"], Pick(await list.ReadJsonAsync(), "HQ", "R1"));
    }

    [Fact]
    public async Task FiscalRates_AreFiltered_AndLocalized()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamRates");
        var sector = "T-" + Guid.NewGuid().ToString("N")[..8];
        await factory.InGlobalScopeAsync(async ctx =>
        {
            foreach (var (code, name, translations, active) in new (string, string, string?, bool)[]
            {
                ("B-OFFICE", "Office", /*lang=json,strict*/ """{"de-CH":"Buero"}""", true),
                ("A-VEHICLE", "Vehicles", null, true),
                ("C-HIDDEN", "Hidden", null, false),
            })
            {
                _ = ctx.Set<FiscalDepreciationRate>().Add(new FiscalDepreciationRate { Jurisdiction = "CH", SectorCode = sector, SectorName = "Test sector", CategoryCode = code, CategoryName = name, TranslationsJson = translations, IsActive = active });
            }

            _ = await ctx.SaveChangesAsync();
            return true;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await client.GetAtAsync($"{Root}/fiscal-rates?sector_code={sector}&jurisdiction=CH");
        using var german = await client.GetAtAsync($"{Root}/fiscal-rates?sector_code={sector}&locale=de-CH");
        using var searched = await client.GetAtAsync($"{Root}/fiscal-rates?sector_code={sector}&search=veh");
        using var other = await client.GetAtAsync($"{Root}/fiscal-rates?sector_code={sector}&jurisdiction=IT");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(["A-VEHICLE", "B-OFFICE"], (await all.ReadJsonAsync()).Strings("category_code"));
        Assert.Equal(["Vehicles", "Buero"], (await german.ReadJsonAsync()).Strings("localized_category_name"));
        Assert.Equal(["A-VEHICLE"], (await searched.ReadJsonAsync()).Strings("category_code"));
        Assert.Empty((await other.ReadJsonAsync()).Strings("category_code"));
    }

    private static string[] Pick(JsonElement body, params string[] codes) => [.. body.Strings("code").Where(code => Array.Exists(codes, wanted => string.Equals(wanted, code, StringComparison.Ordinal))).Order(StringComparer.Ordinal)];

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;
}

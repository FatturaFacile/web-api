// <copyright file="WmsItemProfilesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class WmsItemProfilesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Profiles = "/api/v1/wms/packing/item-profiles";

    [Fact]
    public async Task Index_ListsTheActiveItemsBySku_FiltersMissingAndSearch_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WipIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await factory.AddStockItemAsync(world.Tenant, "AAA-1");
        _ = await factory.AddStockItemAsync(world.Tenant, "BBB-2");
        _ = await factory.AddStockItemAsync(world.Tenant, "CCC-3", active: false);
        using var saved = await client.PutAsJsonAsync($"{Profiles}/{first}", new { length_cm = 10.555, width_cm = 20, height_cm = 30, is_stackable = false });

        var all = await SkusAsync(client, string.Empty);
        var missing = await SkusAsync(client, "?missing=true");
        var search = await SkusAsync(client, "?search=BBB");
        var sorted = await SkusAsync(client, "?sort_by=sku&sort_dir=desc");
        using var values = await client.GetAtAsync(Profiles + "?grid_values=sku");
        using var invalid = await client.GetAtAsync(Profiles + "?missing=maybe&search=" + new string('s', 101));
        using var list = await client.GetAtAsync(Profiles);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(["AAA-1", "BBB-2"], all);
        Assert.Equal(["BBB-2"], missing);
        Assert.Equal(["BBB-2"], search);
        Assert.Equal(["BBB-2", "AAA-1"], sorted);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("missing", "search");
        var rows = (await list.ReadJsonAsync()).GetProperty("data");
        var profiled = rows[0];
        Assert.Equal((10.56m, 20m, 30m, false, true, true, 2.5m), (profiled.GetProperty("length_cm").GetDecimal(), profiled.GetProperty("width_cm").GetDecimal(), profiled.GetProperty("height_cm").GetDecimal(), profiled.GetProperty("is_stackable").GetBoolean(), profiled.GetProperty("has_dimensions").GetBoolean(), profiled.GetProperty("has_profile").GetBoolean(), profiled.GetProperty("weight_kg").GetDecimal()));
        var bare = rows[1];
        Assert.Equal((JsonValueKind.Null, true, false, false), (bare.GetProperty("length_cm").ValueKind, bare.GetProperty("is_stackable").GetBoolean(), bare.GetProperty("has_dimensions").GetBoolean(), bare.GetProperty("has_profile").GetBoolean()));
    }

    [Fact]
    public async Task Update_SavesTheProfileAsAWhole_AndRefusesPartialOrInvalidDimensions()
    {
        var world = await factory.SeedInvoicingWorldAsync("WipUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = await factory.AddStockItemAsync(world.Tenant, "UPD-1");

        using var created = await client.PutAsJsonAsync($"{Profiles}/{item}", new { length_cm = 10, width_cm = 20, height_cm = 30 });
        using var replaced = await client.PutAsJsonAsync($"{Profiles}/{item}", new { length_cm = 1, width_cm = 2, height_cm = 3, is_stackable = false });
        using var cleared = await client.PutAsJsonAsync($"{Profiles}/{item}", new { });
        using var partial = await client.PutAsJsonAsync($"{Profiles}/{item}", new { length_cm = 10 });
        using var invalid = await client.PutAsJsonAsync($"{Profiles}/{item}", new { length_cm = 0, width_cm = 10000, height_cm = -1 });
        using var typed = await client.PutAsJsonAsync($"{Profiles}/{item}", new { length_cm = "long", width_cm = "wide", height_cm = "tall", is_stackable = "maybe" });
        using var unknown = await client.PutAsJsonAsync($"{Profiles}/{Guid.NewGuid()}", new { });

        var first = await created.ReportDataAsync();
        Assert.Equal((10m, true), (first.GetProperty("length_cm").GetDecimal(), first.GetProperty("is_stackable").GetBoolean()));
        var second = await replaced.ReportDataAsync();
        Assert.Equal((1m, false), (second.GetProperty("length_cm").GetDecimal(), second.GetProperty("is_stackable").GetBoolean()));
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, true, true), (blank.GetProperty("length_cm").ValueKind, blank.GetProperty("is_stackable").GetBoolean(), blank.GetProperty("has_profile").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, partial.StatusCode);
        (await partial.ReadJsonAsync()).AssertErrors("length_cm");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("length_cm", "width_cm", "height_cm");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("length_cm", "width_cm", "height_cm", "is_stackable");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Destroy_ResetsTheProfile_AndAnUnknownItemIsNotFound()
    {
        var world = await factory.SeedInvoicingWorldAsync("WipDestroy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = await factory.AddStockItemAsync(world.Tenant, "DEL-1");
        using var saved = await client.PutAsJsonAsync($"{Profiles}/{item}", new { length_cm = 1, width_cm = 1, height_cm = 1 });

        using var deleted = await client.DeleteAtAsync($"{Profiles}/{item}");
        using var again = await client.DeleteAtAsync($"{Profiles}/{item}");
        using var unknown = await client.DeleteAtAsync($"{Profiles}/{Guid.NewGuid()}");
        using var list = await client.GetAtAsync(Profiles + "?search=DEL");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.False((await list.ReadJsonAsync()).GetProperty("data")[0].GetProperty("has_profile").GetBoolean());
    }

    [Fact]
    public async Task Profiles_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WipAccess");
        var other = await factory.SeedInvoicingWorldAsync("WipAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WipDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var item = await factory.AddStockItemAsync(world.Tenant, "ACC-1");

        using var crossUpdate = await foreign.PutAsJsonAsync($"{Profiles}/{item}", new { });
        using var crossDelete = await foreign.DeleteAtAsync($"{Profiles}/{item}");
        using var crossList = await foreign.GetAtAsync(Profiles);
        using var deniedList = await denied.GetAtAsync(Profiles);
        using var readerList = await reader.GetAtAsync(Profiles);
        using var readerUpdate = await reader.PutAsJsonAsync($"{Profiles}/{item}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Profiles}/{item}");
        using var anonymousList = await anonymous.GetAtAsync(Profiles);

        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<string[]> SkusAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Profiles + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetProperty("sku").GetString()!)];
    }
}

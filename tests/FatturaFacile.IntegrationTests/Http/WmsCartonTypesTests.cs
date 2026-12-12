// <copyright file="WmsCartonTypesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The carton types of the WMS packing: creation, listing, change, deletion, the weight rule, validation, access and the isolation
/// between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsCartonTypesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Cartons = "/api/v1/wms/packing/carton-types";

    [Fact]
    public async Task Store_CreatesACarton_AndTheCodeIsUnique()
    {
        var world = await factory.SeedInvoicingWorldAsync("WtStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var full = await client.PostAsJsonAsync(Cartons, new { code = "BOX-M", name = "Medium", length_cm = 40.555, width_cm = 30, height_cm = 20, tare_weight_kg = 0.4, max_weight_kg = 15, unit_cost = 0.123456, is_active = false });
        using var minimal = await client.PostAsJsonAsync(Cartons, new { code = "BOX-S", name = "Small", length_cm = 20, width_cm = 15, height_cm = 10, tare_weight_kg = 0 });
        using var duplicate = await client.PostAsJsonAsync(Cartons, new { code = "BOX-M", name = "Again", length_cm = 1, width_cm = 1, height_cm = 1, tare_weight_kg = 0 });

        Assert.Equal(HttpStatusCode.Created, full.StatusCode);
        var data = await full.ReportDataAsync();
        Assert.Equal(("BOX-M", 40.56m, 30m, 20m, 0.4m, 15m, 0.1235m, false), (data.GetProperty("code").GetString(), data.GetProperty("length_cm").GetDecimal(), data.GetProperty("width_cm").GetDecimal(), data.GetProperty("height_cm").GetDecimal(), data.GetProperty("tare_weight_kg").GetDecimal(), data.GetProperty("max_weight_kg").GetDecimal(), data.GetProperty("unit_cost").GetDecimal(), data.GetProperty("is_active").GetBoolean()));
        var defaults = await minimal.ReportDataAsync();
        Assert.Equal((true, JsonValueKind.Null, JsonValueKind.Null), (defaults.GetProperty("is_active").GetBoolean(), defaults.GetProperty("max_weight_kg").ValueKind, defaults.GetProperty("unit_cost").ValueKind));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidValues_AndAMaximumWeightBelowTheTare()
    {
        var world = await factory.SeedInvoicingWorldAsync("WtInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Cartons, new { });
        using var invalid = await client.PostAsJsonAsync(Cartons, new { code = "bad code", name = new string('n', 121), length_cm = 0, width_cm = 10000, height_cm = -1, tare_weight_kg = -0.1, max_weight_kg = 0, unit_cost = -1 });
        using var typed = await client.PostAsJsonAsync(Cartons, new { code = 5, name = true, length_cm = "long", width_cm = "wide", height_cm = "tall", tare_weight_kg = "heavy", max_weight_kg = "x", unit_cost = "free", is_active = "maybe" });
        using var big = await client.PostAsJsonAsync(Cartons, new { code = "BIG", name = "Big", length_cm = 1, width_cm = 1, height_cm = 1, tare_weight_kg = 100_000, max_weight_kg = 100_000, unit_cost = 1_000_000 });
        using var below = await client.PostAsJsonAsync(Cartons, new { code = "LOW", name = "Low", length_cm = 1, width_cm = 1, height_cm = 1, tare_weight_kg = 2, max_weight_kg = 2 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "length_cm", "width_cm", "height_cm", "tare_weight_kg");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "length_cm", "width_cm", "height_cm", "tare_weight_kg", "max_weight_kg", "unit_cost");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("code", "name", "length_cm", "width_cm", "height_cm", "tare_weight_kg", "max_weight_kg", "unit_cost", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, big.StatusCode);
        (await big.ReadJsonAsync()).AssertErrors("tare_weight_kg", "max_weight_kg", "unit_cost");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, below.StatusCode);
        (await below.ReadJsonAsync()).AssertErrors("max_weight_kg");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheCartons_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WtIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateAsync(client, "AAA", "Alpha box");
        _ = await CreateAsync(client, "BBB", "Beta box", isActive: false);
        _ = await CreateAsync(client, "CCC", "Gamma crate");

        var all = await CodesAsync(client, string.Empty);
        var active = await CodesAsync(client, "?is_active=true");
        var inactive = await CodesAsync(client, "?is_active=0");
        var search = await CodesAsync(client, "?search=crate");
        var sorted = await CodesAsync(client, "?sort_by=code&sort_dir=desc");
        using var paged = await client.GetAtAsync(Cartons + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Cartons + "?grid_values=is_active");
        using var invalid = await client.GetAtAsync(Cartons + "?is_active=maybe&search=" + new string('s', 101));

        Assert.Equal(["AAA", "BBB", "CCC"], all);
        Assert.Equal(["AAA", "CCC"], active);
        Assert.Equal(["BBB"], inactive);
        Assert.Equal(["CCC"], search);
        Assert.Equal(["CCC", "BBB", "AAA"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("BBB", 3), (page.GetProperty("data")[0].GetProperty("code").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("is_active", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndKeepsTheWeightRule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WtUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "UPD-1", "Box");
        _ = await CreateAsync(client, "UPD-2", "Second");

        using var changed = await client.PutAsJsonAsync($"{Cartons}/{id}", new { code = "UPD-9", name = "Renamed", length_cm = 50, width_cm = 40, height_cm = 30, tare_weight_kg = 1, max_weight_kg = 20, unit_cost = 2.5, is_active = false });
        using var same = await client.PutAsJsonAsync($"{Cartons}/{id}", new { code = "UPD-9" });
        using var untouched = await client.PutAsJsonAsync($"{Cartons}/{id}", new { });
        using var belowTare = await client.PutAsJsonAsync($"{Cartons}/{id}", new { tare_weight_kg = 25 });
        using var belowMax = await client.PutAsJsonAsync($"{Cartons}/{id}", new { max_weight_kg = 1 });
        using var cleared = await client.PutAsJsonAsync($"{Cartons}/{id}", new { max_weight_kg = (decimal?)null, unit_cost = (decimal?)null });
        using var heavy = await client.PutAsJsonAsync($"{Cartons}/{id}", new { tare_weight_kg = 25 });
        using var taken = await client.PutAsJsonAsync($"{Cartons}/{id}", new { code = "UPD-2" });
        using var invalid = await client.PutAsJsonAsync($"{Cartons}/{id}", new { code = "no way", length_cm = 0 });
        using var nulls = await client.PutAsJsonAsync($"{Cartons}/{id}", new { code = (string?)null, name = (string?)null, length_cm = (decimal?)null, tare_weight_kg = (decimal?)null });
        using var unknown = await client.PutAsJsonAsync($"{Cartons}/{Guid.NewGuid()}", new { name = "Z" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("UPD-9", "Renamed", 50m, 1m, 20m, 2.5m, false), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("length_cm").GetDecimal(), data.GetProperty("tare_weight_kg").GetDecimal(), data.GetProperty("max_weight_kg").GetDecimal(), data.GetProperty("unit_cost").GetDecimal(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, belowTare.StatusCode);
        (await belowTare.ReadJsonAsync()).AssertErrors("max_weight_kg");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, belowMax.StatusCode);
        (await belowMax.ReadJsonAsync()).AssertErrors("max_weight_kg");
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (blank.GetProperty("max_weight_kg").ValueKind, blank.GetProperty("unit_cost").ValueKind));
        Assert.Equal(HttpStatusCode.OK, heavy.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "length_cm");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("code", "name", "length_cm", "tare_weight_kg");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveACarton()
    {
        var world = await factory.SeedInvoicingWorldAsync("WtShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "SHW-1", "Box");

        using var shown = await client.GetAtAsync($"{Cartons}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Cartons}/{id}");
        using var again = await client.DeleteAtAsync($"{Cartons}/{id}");
        using var gone = await client.GetAtAsync($"{Cartons}/{id}");
        using var reused = await client.PostAsJsonAsync(Cartons, new { code = "SHW-1", name = "Again", length_cm = 1, width_cm = 1, height_cm = 1, tare_weight_kg = 0 });

        Assert.Equal("SHW-1", (await shown.ReportDataAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Cartons_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WtAccess");
        var other = await factory.SeedInvoicingWorldAsync("WtAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WtDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateAsync(client, "ACC-1", "Box");

        using var crossShow = await foreign.GetAtAsync($"{Cartons}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Cartons}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Cartons}/{id}");
        using var crossList = await foreign.GetAtAsync(Cartons);
        using var sameCode = await foreign.PostAsJsonAsync(Cartons, new { code = "ACC-1", name = "Mine", length_cm = 1, width_cm = 1, height_cm = 1, tare_weight_kg = 0 });
        using var deniedList = await denied.GetAtAsync(Cartons);
        using var readerList = await reader.GetAtAsync(Cartons);
        using var readerStore = await reader.PostAsJsonAsync(Cartons, new { code = "RDR", name = "R", length_cm = 1, width_cm = 1, height_cm = 1, tare_weight_kg = 0 });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Cartons}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Cartons}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Cartons);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, sameCode.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, string code, string name, bool isActive = true)
    {
        using var response = await client.PostAsJsonAsync(Cartons, new { code, name, length_cm = 40, width_cm = 30, height_cm = 20, tare_weight_kg = 0.5, max_weight_kg = 10, is_active = isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Cartons + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetProperty("code").GetString()!)];
    }
}

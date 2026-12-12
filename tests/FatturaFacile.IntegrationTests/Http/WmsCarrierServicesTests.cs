// <copyright file="WmsCarrierServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The carrier services of the WMS module: creation with the rate card, listing, change, deletion, validation, access and the isolation
/// between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsCarrierServicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Services = "/api/v1/wms/carrier-services";

    [Fact]
    public async Task Store_CreatesAServiceWithItsRateCard_AndTheCodeIsUnique()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "DHL");

        using var created = await client.PostAsJsonAsync(Services, Body(carrier, "EXPRESS", extra: new
        {
            cutoff_time = "17:30",
            max_weight_kg = 30.5559,
            transit_days = 2,
            tracking_url_template = "https://t.example/{id}",
            rate_card = new[] { new { zone = "EU", max_weight_kg = 5, price = 9.5 }, new { zone = "CH", max_weight_kg = 10, price = 0.0 } },
            is_active = false,
        }));
        using var minimal = await client.PostAsJsonAsync(Services, Body(carrier, "ECONOMY"));
        using var duplicate = await client.PostAsJsonAsync(Services, Body(carrier, "EXPRESS"));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var data = await created.ReportDataAsync();
        Assert.Equal(("EXPRESS", "17:30", 5000, 30.556m, 2, "EUR", false), (data.GetProperty("code").GetString(), data.GetProperty("cutoff_time").GetString(), data.GetProperty("volumetric_divisor").GetInt32(), data.GetProperty("max_weight_kg").GetDecimal(), data.GetProperty("transit_days").GetInt32(), data.GetProperty("currency").GetString(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal(("DHL", carrier.ToString()), (data.GetProperty("carrier").GetProperty("code").GetString(), data.GetProperty("shipping_carrier_id").GetString()));
        var card = data.GetProperty("rate_card").EnumerateArray().ToArray();
        Assert.Equal(("EU", 5m, 9.5m, "CH"), (card[0].GetProperty("zone").GetString(), card[0].GetProperty("max_weight_kg").GetDecimal(), card[0].GetProperty("price").GetDecimal(), card[1].GetProperty("zone").GetString()));
        var defaults = await minimal.ReportDataAsync();
        Assert.Equal((true, 0, JsonValueKind.Null), (defaults.GetProperty("is_active").GetBoolean(), defaults.GetProperty("rate_card").GetArrayLength(), defaults.GetProperty("cutoff_time").ValueKind));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcInvalid");
        var other = await factory.SeedInvoicingWorldAsync("WcInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "UPS");
        var foreignCarrier = await factory.AddShippingCarrierAsync(other.Tenant, "FDX");

        using var empty = await client.PostAsJsonAsync(Services, new { });
        using var invalid = await client.PostAsJsonAsync(Services, new
        {
            shipping_carrier_id = carrier,
            code = "bad code!",
            name = new string('n', 121),
            cutoff_time = "25:00",
            volumetric_divisor = 999,
            max_weight_kg = 0,
            transit_days = 61,
            tracking_url_template = new string('u', 256),
            currency = "EURO",
        });
        using var typed = await client.PostAsJsonAsync(Services, new { shipping_carrier_id = "x", code = 5, volumetric_divisor = "lots", rate_card = "none", is_active = "maybe" });
        using var lines = await client.PostAsJsonAsync(Services, Body(carrier, "LINES", extra: new { rate_card = new object[] { new { }, new { zone = new string('z', 41), max_weight_kg = 0, price = -1 }, new { zone = "A", max_weight_kg = "heavy", price = "cheap" } } }));
        using var tooMany = await client.PostAsJsonAsync(Services, Body(carrier, "MANY", extra: new { rate_card = Enumerable.Range(0, 501).Select(_ => new { zone = "Z", max_weight_kg = 1, price = 1 }).ToArray() }));
        using var unknown = await client.PostAsJsonAsync(Services, Body(Guid.NewGuid(), "UNK"));
        using var foreign = await client.PostAsJsonAsync(Services, Body(foreignCarrier, "FRN"));
        using var highDivisor = await client.PostAsJsonAsync(Services, Body(carrier, "HIGH", divisor: 20001));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("shipping_carrier_id", "code", "name", "volumetric_divisor", "currency");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "cutoff_time", "volumetric_divisor", "max_weight_kg", "transit_days", "tracking_url_template", "currency");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("shipping_carrier_id", "code", "volumetric_divisor", "rate_card", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lines.StatusCode);
        (await lines.ReadJsonAsync()).AssertErrors("rate_card.0.zone", "rate_card.0.max_weight_kg", "rate_card.0.price", "rate_card.1.zone", "rate_card.1.max_weight_kg", "rate_card.1.price", "rate_card.2.max_weight_kg", "rate_card.2.price");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        (await tooMany.ReadJsonAsync()).AssertErrors("rate_card");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("shipping_carrier_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("shipping_carrier_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, highDivisor.StatusCode);
        (await highDivisor.ReadJsonAsync()).AssertErrors("volumetric_divisor");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheServices_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var dhl = await factory.AddShippingCarrierAsync(world.Tenant, "DHL");
        var ups = await factory.AddShippingCarrierAsync(world.Tenant, "UPS");
        _ = await CreateAsync(client, dhl, "AAA");
        _ = await CreateAsync(client, dhl, "BBB");
        _ = await CreateAsync(client, ups, "CCC");

        var all = await CodesAsync(client, string.Empty);
        var byCarrier = await CodesAsync(client, $"?shipping_carrier_id={ups}");
        var search = await CodesAsync(client, "?search=bb");
        var sorted = await CodesAsync(client, "?sort_by=code&sort_dir=desc");
        using var paged = await client.GetAtAsync(Services + "?per_page=1&page=3");
        using var values = await client.GetAtAsync(Services + "?grid_values=currency");
        using var invalid = await client.GetAtAsync(Services + "?shipping_carrier_id=x&search=" + new string('s', 101));

        Assert.Equal(["AAA", "BBB", "CCC"], all);
        Assert.Equal(["CCC"], byCarrier);
        Assert.Equal(["BBB"], search);
        Assert.Equal(["CCC", "BBB", "AAA"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("CCC", 3), (page.GetProperty("data")[0].GetProperty("code").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("shipping_carrier_id", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndReplacesTheRateCard()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "DHL");
        var id = await CreateAsync(client, carrier, "UPD-1");
        _ = await CreateAsync(client, carrier, "UPD-2");

        using var changed = await client.PutAsJsonAsync($"{Services}/{id}", new { code = "UPD-9", name = "Renamed", cutoff_time = "08:05", volumetric_divisor = 6000, max_weight_kg = 20, transit_days = 3, tracking_url_template = "https://x/{id}", currency = "chf", rate_card = new[] { new { zone = "IT", max_weight_kg = 2, price = 4 } }, is_active = false });
        using var same = await client.PutAsJsonAsync($"{Services}/{id}", new { code = "UPD-9" });
        using var untouched = await client.PutAsJsonAsync($"{Services}/{id}", new { });
        using var cleared = await client.PutAsJsonAsync($"{Services}/{id}", new { cutoff_time = (string?)null, max_weight_kg = (decimal?)null, transit_days = (int?)null, tracking_url_template = (string?)null, rate_card = (object?)null });
        using var taken = await client.PutAsJsonAsync($"{Services}/{id}", new { code = "UPD-2" });
        using var invalid = await client.PutAsJsonAsync($"{Services}/{id}", new { code = "no way", cutoff_time = "7:5", volumetric_divisor = 1 });
        using var nulls = await client.PutAsJsonAsync($"{Services}/{id}", new { code = (string?)null, name = (string?)null, volumetric_divisor = (int?)null, currency = (string?)null });
        using var unknown = await client.PutAsJsonAsync($"{Services}/{Guid.NewGuid()}", new { name = "Z" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("UPD-9", "Renamed", "08:05", 6000, "CHF", false, 1), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("cutoff_time").GetString(), data.GetProperty("volumetric_divisor").GetInt32(), data.GetProperty("currency").GetString(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("rate_card").GetArrayLength()));
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, 0), (blank.GetProperty("cutoff_time").ValueKind, blank.GetProperty("max_weight_kg").ValueKind, blank.GetProperty("transit_days").ValueKind, blank.GetProperty("tracking_url_template").ValueKind, blank.GetProperty("rate_card").GetArrayLength()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "cutoff_time", "volumetric_divisor");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("code", "name", "volumetric_divisor", "currency");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveAService()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "DHL");
        var id = await CreateAsync(client, carrier, "SHW-1");

        using var shown = await client.GetAtAsync($"{Services}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Services}/{id}");
        using var again = await client.DeleteAtAsync($"{Services}/{id}");
        using var gone = await client.GetAtAsync($"{Services}/{id}");

        Assert.Equal("SHW-1", (await shown.ReportDataAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Services_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcAccess");
        var other = await factory.SeedInvoicingWorldAsync("WcAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WcDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "DHL");
        var id = await CreateAsync(client, carrier, "ACC-1");

        using var crossShow = await foreign.GetAtAsync($"{Services}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Services}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Services}/{id}");
        using var crossList = await foreign.GetAtAsync(Services);
        using var deniedList = await denied.GetAtAsync(Services);
        using var readerList = await reader.GetAtAsync(Services);
        using var readerStore = await reader.PostAsJsonAsync(Services, Body(carrier, "RDR"));
        using var readerUpdate = await reader.PutAsJsonAsync($"{Services}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Services}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Services);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static Dictionary<string, object?> Body(Guid carrier, string code, int divisor = 5000, object? extra = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["shipping_carrier_id"] = carrier,
            ["code"] = code,
            ["name"] = "Service " + code,
            ["volumetric_divisor"] = divisor,
            ["currency"] = "EUR",
        };
        if (extra is not null)
        {
            foreach (var property in extra.GetType().GetProperties())
            {
                body[property.Name] = property.GetValue(extra);
            }
        }

        return body;
    }

    private static async Task<Guid> CreateAsync(HttpClient client, Guid carrier, string code)
    {
        using var response = await client.PostAsJsonAsync(Services, Body(carrier, code));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Services + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(s => s.GetProperty("code").GetString()!)];
    }
}

// <copyright file="LedgerUsTaxCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.UsTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUsTaxCalculationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Preload_CreatesTheSelectedStatesAndSkipsTheOnesThatExist()
    {
        using var world = await factory.SeedVatWorldAsync("UtPreload");

        using var first = await world.Client.PostAsJsonAsync(UsTaxPreloadRoot, new { states = new[] { "TX", "CA", "TX" } });
        var firstJson = await first.ReadJsonAsync();
        var second = await world.Client.PostAsJsonAsync(UsTaxPreloadRoot, new { states = new[] { "CA", "NY" } });
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        var list = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("State sales tax rates preloaded successfully", firstJson.GetProperty("message").GetString());
        Assert.Equal(["CA", "TX"], firstJson.GetProperty("data").GetProperty("created").EnumerateArray().Select(s => s.GetString()));
        Assert.Equal(0, firstJson.GetProperty("data").GetProperty("skipped").GetArrayLength());
        Assert.Equal(["NY"], secondData.GetProperty("created").EnumerateArray().Select(s => s.GetString()));
        Assert.Equal(["CA"], secondData.GetProperty("skipped").EnumerateArray().Select(s => s.GetString()));
        Assert.Equal(["US-CA", "US-NY", "US-TX"], list.EnumerateArray().Select(j => j.GetProperty("code").GetString()));
        var california = list[0];
        var texas = list[2];
        Assert.Equal(("state", "7.2500", "2025-01-01", false), (california.GetProperty("level").GetString(), california.GetProperty("rates")[0].GetProperty("rate_percent").GetString(), california.GetProperty("rates")[0].GetProperty("effective_from").GetString(), california.GetProperty("rates")[0].GetProperty("applies_to_shipping").GetBoolean()));
        Assert.Equal(("6.2500", true), (texas.GetProperty("rates")[0].GetProperty("rate_percent").GetString(), texas.GetProperty("rates")[0].GetProperty("applies_to_shipping").GetBoolean()));
    }

    [Fact]
    public async Task Preload_WithoutStatesLoadsTheWholeCatalog()
    {
        using var world = await factory.SeedVatWorldAsync("UtPreloadAll");

        using var response = await world.Client.PostAsJsonAsync(UsTaxPreloadRoot, new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var list = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(51, data.GetProperty("created").GetArrayLength());
        Assert.Equal(51, list.GetArrayLength());
    }

    [Fact]
    public async Task Preload_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("UtPreloadInvalid");

        using var unknown = await world.Client.PostAsJsonAsync(UsTaxPreloadRoot, new { states = new[] { "CA", "ZZ" } });
        using var lower = await world.Client.PostAsJsonAsync(UsTaxPreloadRoot, new { states = new[] { "ca" } });
        using var types = await world.Client.PostAsJsonAsync(UsTaxPreloadRoot, new { states = "CA" });

        Assert.All(new[] { unknown, lower, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["states"], await UsTaxErrorKeysAsync(unknown));
        Assert.Equal(["states"], await UsTaxErrorKeysAsync(lower));
        Assert.Equal(["states"], await UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Lookup_ListsTheJurisdictionsOfThePlaceStateFirst()
    {
        using var world = await factory.SeedVatWorldAsync("UtLookup");
        _ = await SeedCaliforniaAsync(world.Client);
        var inactive = await world.Client.CreateTaxedJurisdictionAsync("US-CA-OFF", "CA", "county", 9m, "Los Angeles");
        _ = await world.Client.CreateNexusAsync(NexusBody("CA"));
        using var off = await world.Client.PutAsJsonAsync($"{UsTaxJurisdictionsRoot}/{inactive}", new { is_active = false });

        var place = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=ca&county={Uri.EscapeDataString("los angeles")}&city={Uri.EscapeDataString("Santa Monica")}&date=2026-03-01");
        var stateOnly = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=CA&date=2026-03-01");
        var otherState = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=TX");

        Assert.Equal(HttpStatusCode.OK, off.StatusCode);
        Assert.Equal(["state", "county", "city"], place.GetProperty("jurisdictions").EnumerateArray().Select(j => j.GetProperty("level").GetString()));
        Assert.Equal(("CA", "2026-03-01", "8.5000", true), (place.GetProperty("state").GetString(), place.GetProperty("date").GetString(), place.GetProperty("combined_rate_percent").GetString(), place.GetProperty("nexus").GetBoolean()));
        Assert.Equal(("7.2500", "7.2500"), (stateOnly.GetProperty("combined_rate_percent").GetString(), stateOnly.GetProperty("jurisdictions")[0].GetProperty("rate_percent").GetString()));
        Assert.Equal((0, "0.0000", false), (otherState.GetProperty("jurisdictions").GetArrayLength(), otherState.GetProperty("combined_rate_percent").GetString(), otherState.GetProperty("nexus").GetBoolean()));
    }

    [Fact]
    public async Task Lookup_DerivesTheStateFromTheZipCodeAndMatchesSpecialDistricts()
    {
        using var world = await factory.SeedVatWorldAsync("UtLookupZip");
        _ = await SeedCaliforniaAsync(world.Client);
        _ = await world.Client.CreateTaxedJurisdictionAsync("US-CA-SF", "CA", "special", 0.5m, "941");

        var inside = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?zip=94105-1234&date=2026-03-01");
        var outside = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?zip=90001&date=2026-03-01");

        Assert.Equal(("CA", "94105-1234", "7.7500", 2), (inside.GetProperty("state").GetString(), inside.GetProperty("zip").GetString(), inside.GetProperty("combined_rate_percent").GetString(), inside.GetProperty("jurisdictions").GetArrayLength()));
        Assert.Equal(("7.2500", 1), (outside.GetProperty("combined_rate_percent").GetString(), outside.GetProperty("jurisdictions").GetArrayLength()));
    }

    [Fact]
    public async Task Lookup_UsesTheRateInForceOnTheDate()
    {
        using var world = await factory.SeedVatWorldAsync("UtLookupDate");
        var id = (await world.Client.CreateJurisdictionAsync(JurisdictionBody("US-CA"))).Id();
        _ = await world.Client.CreateRateAsync(id, RateBody(5m, "2020-01-01", "2024-12-31"));
        _ = await world.Client.CreateRateAsync(id, RateBody(6m, "2025-01-01"));

        var before = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=CA&date=2024-06-01");
        var after = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=CA&date=2025-06-01");
        var tooEarly = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=CA&date=2019-06-01");
        var today = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=CA");

        Assert.Equal(["5.0000", "6.0000", "0.0000", "6.0000"], new[] { before, after, tooEarly, today }.Select(d => d.GetProperty("combined_rate_percent").GetString()));
    }

    [Fact]
    public async Task Lookup_RejectsInvalidQueriesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("UtLookupInvalid");

        using var neither = await world.Client.GetAtAsync(UsTaxLookupRoot);
        using var unknownZip = await world.Client.GetAtAsync($"{UsTaxLookupRoot}?zip=00001");
        using var malformedZip = await world.Client.GetAtAsync($"{UsTaxLookupRoot}?zip=ab");
        using var badState = await world.Client.GetAtAsync($"{UsTaxLookupRoot}?state=C1");
        using var badDate = await world.Client.GetAtAsync($"{UsTaxLookupRoot}?state=CA&date=01/02/2026");
        using var tooLong = await world.Client.GetAtAsync($"{UsTaxLookupRoot}?state=CA&county={new string('c', 81)}&city={new string('y', 81)}&zip={new string('9', 11)}");

        Assert.All(new[] { neither, unknownZip, malformedZip, badState, badDate, tooLong }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["state", "zip"], await UsTaxErrorKeysAsync(neither));
        Assert.Equal(["zip"], await UsTaxErrorKeysAsync(unknownZip));
        Assert.Equal(["zip"], await UsTaxErrorKeysAsync(malformedZip));
        Assert.Equal(["state"], await UsTaxErrorKeysAsync(badState));
        Assert.Equal(["date"], await UsTaxErrorKeysAsync(badDate));
        Assert.Equal(["city", "county", "zip"], await UsTaxErrorKeysAsync(tooLong));
    }

    [Fact]
    public async Task Calculate_ChargesEveryJurisdictionOfThePlaceAndTaxesShippingWhereTheRateSaysSo()
    {
        using var world = await factory.SeedVatWorldAsync("UtCalc");
        _ = await SeedCaliforniaAsync(world.Client);

        using var response = await world.Client.PostAsJsonAsync(UsTaxCalculateRoot, new { state = "ca", date = "2026-03-01", taxable_amount = 100, shipping_amount = 10, county = "los angeles", city = "santa monica" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var lines = data.GetProperty("breakdown").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("CA", "2026-03-01", "100.00", "10.00", "8.5000", "8.60", "118.60", false, false), (data.GetProperty("state").GetString(), data.GetProperty("date").GetString(), data.GetProperty("taxable_amount").GetString(), data.GetProperty("shipping_amount").GetString(), data.GetProperty("combined_rate_percent").GetString(), data.GetProperty("tax_amount").GetString(), data.GetProperty("total_amount").GetString(), data.GetProperty("exempt").GetBoolean(), data.GetProperty("nexus").GetBoolean()));
        Assert.Equal(["state", "county", "city"], lines.Select(l => l.GetProperty("level").GetString()));
        Assert.Equal([("7.25", "0.00", false), ("1.00", "0.10", true), ("0.25", "0.00", false)], lines.Select(l => (l.GetProperty("tax_on_goods").GetString()!, l.GetProperty("tax_on_shipping").GetString()!, l.GetProperty("applies_to_shipping").GetBoolean())));
    }

    [Fact]
    public async Task Calculate_WithoutJurisdictionsChargesNothingAndDefaultsTheDateAndShipping()
    {
        using var world = await factory.SeedVatWorldAsync("UtCalcEmpty");

        using var response = await world.Client.PostAsJsonAsync(UsTaxCalculateRoot, new { state = "NY", taxable_amount = 50.555 });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        var day = DateOnly.ParseExact(data.GetProperty("date").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        Assert.InRange(day, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
        Assert.Equal(("0.00", "0.00", "50.56", "0.0000", false), (data.GetProperty("shipping_amount").GetString(), data.GetProperty("tax_amount").GetString(), data.GetProperty("total_amount").GetString(), data.GetProperty("combined_rate_percent").GetString(), data.GetProperty("exempt").GetBoolean()));
        Assert.Equal(0, data.GetProperty("breakdown").GetArrayLength());
    }

    [Fact]
    public async Task Calculate_AppliesTheExemptionCertificatesOfTheCustomer()
    {
        using var world = await factory.SeedVatWorldAsync("UtCalcExempt");
        var county = (await SeedCaliforniaAsync(world.Client)).County;
        var customer = await factory.AddContactAsync(world.World.Tenant, "Reseller");
        var stranger = await factory.AddContactAsync(world.World.Tenant, "Stranger");
        var body = new { state = "CA", date = "2026-03-01", taxable_amount = 100, county = "Los Angeles", city = "Santa Monica", customer_id = customer };

        var whole = await world.Client.CreateCertificateAsync(CertificateBody(customer));
        var allExempt = await CalculateAsync(world.Client, body);
        using var disable = await world.Client.PutAsJsonAsync($"{UsTaxCertificatesRoot}/{whole.Id()}", new { is_active = false });
        var limited = await world.Client.CreateCertificateAsync(CertificateBody(customer, jurisdiction: county));
        var countyExempt = await CalculateAsync(world.Client, body);
        using var expire = await world.Client.PutAsJsonAsync($"{UsTaxCertificatesRoot}/{limited.Id()}", new { expires_on = "2025-12-31" });
        var expired = await CalculateAsync(world.Client, body);
        var otherCustomer = await CalculateAsync(world.Client, body with { customer_id = stranger });

        Assert.Equal((true, "0.00", whole.Id()), (allExempt.GetProperty("exempt").GetBoolean(), allExempt.GetProperty("tax_amount").GetString(), allExempt.GetProperty("breakdown")[0].GetProperty("exemption_certificate_id").GetString()));
        Assert.Equal((false, "7.50"), (countyExempt.GetProperty("exempt").GetBoolean(), countyExempt.GetProperty("tax_amount").GetString()));
        Assert.Equal([false, true, false], countyExempt.GetProperty("breakdown").EnumerateArray().Select(l => l.GetProperty("exempt").GetBoolean()));
        Assert.Equal("7.5000", countyExempt.GetProperty("combined_rate_percent").GetString());
        Assert.Equal(HttpStatusCode.OK, disable.StatusCode);
        Assert.Equal(HttpStatusCode.OK, expire.StatusCode);
        Assert.Equal("8.50", expired.GetProperty("tax_amount").GetString());
        Assert.Equal("8.50", otherCustomer.GetProperty("tax_amount").GetString());
    }

    [Fact]
    public async Task Calculate_ReportsTheNexusOfTheStateOnTheDate()
    {
        using var world = await factory.SeedVatWorldAsync("UtCalcNexus");
        _ = await SeedCaliforniaAsync(world.Client);
        var body = new { state = "CA", date = "2026-03-01", taxable_amount = 100 };

        var without = await CalculateAsync(world.Client, body);
        _ = await world.Client.CreateNexusAsync(NexusBody("CA", "2026-01-01", "2026-12-31"));
        var inside = await CalculateAsync(world.Client, body);
        var before = await CalculateAsync(world.Client, body with { date = "2025-12-31" });
        var after = await CalculateAsync(world.Client, body with { date = "2027-01-01" });

        Assert.Equal([false, true, false, false], new[] { without, inside, before, after }.Select(d => d.GetProperty("nexus").GetBoolean()));
    }

    [Fact]
    public async Task Calculate_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("UtCalcInvalid");
        const string path = UsTaxCalculateRoot;

        using var empty = await world.Client.PostAsJsonAsync(path, new { });
        using var negative = await world.Client.PostAsJsonAsync(path, new { state = "CA", taxable_amount = -1, shipping_amount = -1 });
        using var badState = await world.Client.PostAsJsonAsync(path, new { state = "C1", taxable_amount = 1 });
        using var tooLong = await world.Client.PostAsJsonAsync(path, new { state = "CA", taxable_amount = 1, county = new string('c', 81), city = new string('y', 81), zip = new string('9', 11) });
        using var types = await world.Client.PostAsJsonAsync(path, new { state = 1, date = "x", taxable_amount = "a", shipping_amount = "b", county = 2, city = 3, zip = 4, customer_id = "c" });

        Assert.All(new[] { empty, negative, badState, tooLong, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["state", "taxable_amount"], await UsTaxErrorKeysAsync(empty));
        Assert.Equal(["shipping_amount", "taxable_amount"], await UsTaxErrorKeysAsync(negative));
        Assert.Equal(["state"], await UsTaxErrorKeysAsync(badState));
        Assert.Equal(["city", "county", "zip"], await UsTaxErrorKeysAsync(tooLong));
        Assert.Equal(["city", "county", "customer_id", "date", "shipping_amount", "state", "taxable_amount", "zip"], await UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Calculate_IgnoresTheDataOfAnotherTenant()
    {
        using var world = await factory.SeedVatWorldAsync("UtCalcIsolation");
        using var other = await factory.SeedVatWorldAsync("UtCalcIsolationOther");
        _ = await other.Client.CreateTaxedJurisdictionAsync("US-CA", "CA", "state", 9m);
        var theirContact = await factory.AddContactAsync(other.World.Tenant, "Their customer");
        _ = await other.Client.CreateCertificateAsync(CertificateBody(theirContact));
        _ = await other.Client.CreateNexusAsync(NexusBody("CA"));

        var own = await CalculateAsync(world.Client, new { state = "CA", date = "2026-03-01", taxable_amount = 100, customer_id = theirContact });
        var lookup = await world.Client.ReadDataAsync($"{UsTaxLookupRoot}?state=CA&date=2026-03-01");

        Assert.Equal(("0.00", false, 0), (own.GetProperty("tax_amount").GetString(), own.GetProperty("nexus").GetBoolean(), own.GetProperty("breakdown").GetArrayLength()));
        Assert.Equal((0, false), (lookup.GetProperty("jurisdictions").GetArrayLength(), lookup.GetProperty("nexus").GetBoolean()));
    }

    private static async Task<JsonElement> CalculateAsync<T>(HttpClient client, T body)
    {
        using var response = await client.PostAsJsonAsync(UsTaxCalculateRoot, body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<(string State, string County, string City)> SeedCaliforniaAsync(HttpClient client)
    {
        var state = await client.CreateTaxedJurisdictionAsync("US-CA", "CA", "state", 7.25m);
        var county = await client.CreateTaxedJurisdictionAsync("US-CA-LA", "CA", "county", 1m, "Los Angeles", shipping: true);
        var city = await client.CreateTaxedJurisdictionAsync("US-CA-SM", "CA", "city", 0.25m, "Santa Monica");
        return (state, county, city);
    }
}

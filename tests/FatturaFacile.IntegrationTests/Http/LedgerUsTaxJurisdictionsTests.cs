// <copyright file="LedgerUsTaxJurisdictionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.UsTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUsTaxJurisdictionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_Returns201AndTheListShowsTheRatesNewestFirst()
    {
        using var world = await factory.SeedVatWorldAsync("UtJurList");

        using var created = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, JurisdictionBody("US-CA"));
        var json = await created.ReadJsonAsync();
        var id = json.GetProperty("data").Id();
        _ = await world.Client.CreateRateAsync(id, RateBody(7.25m, "2020-01-01", "2024-12-31"));
        _ = await world.Client.CreateRateAsync(id, RateBody(7.5m, "2025-01-01"));
        _ = await world.Client.CreateTaxedJurisdictionAsync("US-TX", "TX", "state", 6.25m);
        var all = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot);
        var california = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot + "?state=ca");
        var none = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot + "?state=NY");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Jurisdiction created successfully", json.GetProperty("message").GetString());
        Assert.Equal(("US-CA", "CA", "state", true, 0), (json.GetProperty("data").GetProperty("code").GetString(), json.GetProperty("data").GetProperty("state").GetString(), json.GetProperty("data").GetProperty("level").GetString(), json.GetProperty("data").GetProperty("is_active").GetBoolean(), json.GetProperty("data").GetProperty("rates").GetArrayLength()));
        Assert.Equal(["US-CA", "US-TX"], all.EnumerateArray().Select(j => j.GetProperty("code").GetString()));
        var row = Assert.Single(california.EnumerateArray());
        Assert.Equal(["7.5000", "7.2500"], row.GetProperty("rates").EnumerateArray().Select(r => r.GetProperty("rate_percent").GetString()));
        Assert.Equal(0, none.GetArrayLength());
    }

    [Fact]
    public async Task Create_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("UtJurInvalid");
        _ = await world.Client.CreateJurisdictionAsync(JurisdictionBody("DUP"));

        using var empty = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, new { });
        using var badValues = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, JurisdictionBody("OK-1", "C1", "bad"));
        using var noCounty = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, JurisdictionBody("OK-2", "CA", "county"));
        using var noCity = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, JurisdictionBody("OK-3", "CA", "city"));
        using var noZip = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, JurisdictionBody("OK-4", "CA", "special"));
        using var duplicate = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, JurisdictionBody("DUP"));
        using var tooLong = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, JurisdictionBody(new string('c', 41), county: new string('x', 81), city: new string('y', 81), zipPrefix: new string('9', 11)));
        using var types = await world.Client.PostAsJsonAsync(UsTaxJurisdictionsRoot, new { code = 1, name = 2, state = 3, level = 4, is_active = "x" });

        Assert.All(new[] { empty, badValues, noCounty, noCity, noZip, duplicate, tooLong, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["code", "level", "name", "state"], await UsTaxErrorKeysAsync(empty));
        Assert.Equal(["level", "state"], await UsTaxErrorKeysAsync(badValues));
        Assert.Equal(["county"], await UsTaxErrorKeysAsync(noCounty));
        Assert.Equal(["city"], await UsTaxErrorKeysAsync(noCity));
        Assert.Equal(["zip_prefix"], await UsTaxErrorKeysAsync(noZip));
        Assert.Equal(["code"], await UsTaxErrorKeysAsync(duplicate));
        Assert.Equal(["city", "code", "county", "zip_prefix"], await UsTaxErrorKeysAsync(tooLong));
        Assert.Contains("is_active", await UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSuppliedFields()
    {
        using var world = await factory.SeedVatWorldAsync("UtJurUpdate");
        var other = await world.Client.CreateJurisdictionAsync(JurisdictionBody("OTHER"));
        var county = await world.Client.CreateJurisdictionAsync(JurisdictionBody("US-CA-LA", "CA", "county", county: "Los Angeles"));
        _ = await world.Client.CreateRateAsync(county.Id(), RateBody(1m));
        var path = $"{UsTaxJurisdictionsRoot}/{county.Id()}";

        using var renamed = await world.Client.PutAsJsonAsync(path, new { name = "LA County", is_active = false });
        var json = await renamed.ReadJsonAsync();
        using var sameCode = await world.Client.PutAsJsonAsync(path, new { code = "US-CA-LA" });
        using var newCode = await world.Client.PutAsJsonAsync(path, new { code = "LA-2", state = "TX", level = "city", county = "Kern" });
        var recoded = await newCode.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal("Jurisdiction updated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("US-CA-LA", "LA County", false, "Los Angeles", 1), (json.GetProperty("data").GetProperty("code").GetString(), json.GetProperty("data").GetProperty("name").GetString(), json.GetProperty("data").GetProperty("is_active").GetBoolean(), json.GetProperty("data").GetProperty("county").GetString(), json.GetProperty("data").GetProperty("rates").GetArrayLength()));
        Assert.Equal(HttpStatusCode.OK, sameCode.StatusCode);
        Assert.Equal(("LA-2", "CA", "county", "Kern"), (recoded.GetProperty("data").GetProperty("code").GetString(), recoded.GetProperty("data").GetProperty("state").GetString(), recoded.GetProperty("data").GetProperty("level").GetString(), recoded.GetProperty("data").GetProperty("county").GetString()));
        Assert.NotEqual(other.Id(), county.Id());
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesAndUnknownJurisdictions()
    {
        using var world = await factory.SeedVatWorldAsync("UtJurUpdateInvalid");
        _ = await world.Client.CreateJurisdictionAsync(JurisdictionBody("TAKEN"));
        var county = await world.Client.CreateJurisdictionAsync(JurisdictionBody("CTY", "CA", "county", county: "Kern"));
        var path = $"{UsTaxJurisdictionsRoot}/{county.Id()}";

        using var duplicate = await world.Client.PutAsJsonAsync(path, new { code = "TAKEN" });
        using var blank = await world.Client.PutAsJsonAsync(path, new { code = string.Empty, name = string.Empty, is_active = (bool?)null });
        using var clearedLocator = await world.Client.PutAsJsonAsync(path, new { county = (string?)null });
        using var missing = await world.Client.PutAsJsonAsync($"{UsTaxJurisdictionsRoot}/{Guid.NewGuid()}", new { name = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(["code"], await UsTaxErrorKeysAsync(duplicate));
        Assert.Equal(["code", "is_active", "name"], await UsTaxErrorKeysAsync(blank));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clearedLocator.StatusCode);
        Assert.Equal(["county"], await UsTaxErrorKeysAsync(clearedLocator));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Update_ClearsTheLocatorsOfAStateAndRequiresTheOnesOfACityAndASpecialDistrict()
    {
        using var world = await factory.SeedVatWorldAsync("UtJurLocators");
        var state = await world.Client.CreateJurisdictionAsync(JurisdictionBody("ST"));
        var city = await world.Client.CreateJurisdictionAsync(JurisdictionBody("CT", "CA", "city", city: "Fresno"));
        var special = await world.Client.CreateJurisdictionAsync(JurisdictionBody("SP", "CA", "special", zipPrefix: "900"));

        using var stateUpdate = await world.Client.PutAsJsonAsync($"{UsTaxJurisdictionsRoot}/{state.Id()}", new { county = "Any", city = "Any", zip_prefix = "1" });
        using var cityBlank = await world.Client.PutAsJsonAsync($"{UsTaxJurisdictionsRoot}/{city.Id()}", new { city = string.Empty });
        using var specialBlank = await world.Client.PutAsJsonAsync($"{UsTaxJurisdictionsRoot}/{special.Id()}", new { zip_prefix = (string?)null });

        Assert.Equal(HttpStatusCode.OK, stateUpdate.StatusCode);
        Assert.Equal(["city"], await UsTaxErrorKeysAsync(cityBlank));
        Assert.Equal(["zip_prefix"], await UsTaxErrorKeysAsync(specialBlank));
    }

    [Fact]
    public async Task Delete_RemovesTheJurisdictionAndItsRates()
    {
        using var world = await factory.SeedVatWorldAsync("UtJurDelete");
        var id = await world.Client.CreateTaxedJurisdictionAsync("DEL", "CA", "state", 5m);
        var rate = (await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot)).EnumerateArray().Single().GetProperty("rates").EnumerateArray().Single().Id();

        using var deleted = await world.Client.DeleteAtAsync($"{UsTaxJurisdictionsRoot}/{id}");
        var json = await deleted.ReadJsonAsync();
        using var again = await world.Client.DeleteAtAsync($"{UsTaxJurisdictionsRoot}/{id}");
        using var rateGone = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{rate}", new { rate_percent = 1 });
        var list = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Jurisdiction deleted successfully", json.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, rateGone.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Rates_AreAddedUpdatedAndDeleted()
    {
        using var world = await factory.SeedVatWorldAsync("UtRates");
        var jurisdiction = (await world.Client.CreateJurisdictionAsync(JurisdictionBody("RATES"))).Id();

        using var added = await world.Client.PostAsJsonAsync($"{UsTaxJurisdictionsRoot}/{jurisdiction}/rates", new { rate_percent = 7.25, effective_from = "2026-01-01" });
        var addedJson = await added.ReadJsonAsync();
        var rate = addedJson.GetProperty("data");
        using var updated = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{rate.Id()}", new { rate_percent = 8, effective_to = "2026-12-31", applies_to_shipping = true });
        var updatedJson = (await updated.ReadJsonAsync()).GetProperty("data");
        using var reopened = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{rate.Id()}", new { effective_to = (string?)null });
        using var deleted = await world.Client.DeleteAtAsync($"{UsTaxRatesRoot}/{rate.Id()}");
        using var again = await world.Client.DeleteAtAsync($"{UsTaxRatesRoot}/{rate.Id()}");

        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal("Rate created successfully", addedJson.GetProperty("message").GetString());
        Assert.Equal((jurisdiction, "7.2500", "2026-01-01", false), (rate.GetProperty("jurisdiction_id").GetString(), rate.GetProperty("rate_percent").GetString(), rate.GetProperty("effective_from").GetString(), rate.GetProperty("applies_to_shipping").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(("8.0000", "2026-12-31", true), (updatedJson.GetProperty("rate_percent").GetString(), updatedJson.GetProperty("effective_to").GetString(), updatedJson.GetProperty("applies_to_shipping").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Rates_RejectInvalidBodiesAndUnknownIds()
    {
        using var world = await factory.SeedVatWorldAsync("UtRatesInvalid");
        var jurisdiction = (await world.Client.CreateJurisdictionAsync(JurisdictionBody("RINV"))).Id();
        var rate = (await world.Client.CreateRateAsync(jurisdiction, RateBody(5m, "2026-01-01"))).Id();
        var add = $"{UsTaxJurisdictionsRoot}/{jurisdiction}/rates";

        using var empty = await world.Client.PostAsJsonAsync(add, new { });
        using var tooHigh = await world.Client.PostAsJsonAsync(add, RateBody(25.5m));
        using var negative = await world.Client.PostAsJsonAsync(add, RateBody(-1m));
        using var reversed = await world.Client.PostAsJsonAsync(add, RateBody(5m, "2026-02-01", "2026-01-01"));
        using var types = await world.Client.PostAsJsonAsync(add, new { rate_percent = "a", effective_from = "b", effective_to = "c", applies_to_shipping = "d" });
        using var unknownJurisdiction = await world.Client.PostAsJsonAsync($"{UsTaxJurisdictionsRoot}/{Guid.NewGuid()}/rates", RateBody());
        using var updateHigh = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{rate}", new { rate_percent = 26 });
        using var updateReversed = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{rate}", new { effective_to = "2025-12-31" });
        using var updateBlank = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{rate}", new { rate_percent = (decimal?)null, effective_from = (string?)null, applies_to_shipping = (bool?)null });
        using var unknownRate = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{Guid.NewGuid()}", new { rate_percent = 1 });
        using var unknownDelete = await world.Client.DeleteAtAsync($"{UsTaxRatesRoot}/{Guid.NewGuid()}");

        Assert.Equal(["effective_from", "rate_percent"], await UsTaxErrorKeysAsync(empty));
        Assert.Equal(["rate_percent"], await UsTaxErrorKeysAsync(tooHigh));
        Assert.Equal(["rate_percent"], await UsTaxErrorKeysAsync(negative));
        Assert.Equal(["effective_to"], await UsTaxErrorKeysAsync(reversed));
        Assert.Equal(["applies_to_shipping", "effective_from", "effective_to", "rate_percent"], await UsTaxErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, unknownJurisdiction.StatusCode);
        Assert.Equal(["rate_percent"], await UsTaxErrorKeysAsync(updateHigh));
        Assert.Equal(["effective_to"], await UsTaxErrorKeysAsync(updateReversed));
        Assert.Equal(["applies_to_shipping", "effective_from", "rate_percent"], await UsTaxErrorKeysAsync(updateBlank));
        Assert.Equal(HttpStatusCode.NotFound, unknownRate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDelete.StatusCode);
    }

    [Fact]
    public async Task JurisdictionsAndRatesOfAnotherTenantAreInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("UtJurIsolation");
        using var other = await factory.SeedVatWorldAsync("UtJurIsolationOther");
        var theirs = await other.Client.CreateTaxedJurisdictionAsync("THEIRS", "CA", "state", 5m);
        var theirRate = (await other.Client.ReadDataAsync(UsTaxJurisdictionsRoot)).EnumerateArray().Single().GetProperty("rates").EnumerateArray().Single().Id();
        _ = await world.Client.CreateJurisdictionAsync(JurisdictionBody("THEIRS"));

        var own = await world.Client.ReadDataAsync(UsTaxJurisdictionsRoot);
        using var update = await world.Client.PutAsJsonAsync($"{UsTaxJurisdictionsRoot}/{theirs}", new { name = "x" });
        using var delete = await world.Client.DeleteAtAsync($"{UsTaxJurisdictionsRoot}/{theirs}");
        using var addRate = await world.Client.PostAsJsonAsync($"{UsTaxJurisdictionsRoot}/{theirs}/rates", RateBody());
        using var updateRate = await world.Client.PutAsJsonAsync($"{UsTaxRatesRoot}/{theirRate}", new { rate_percent = 1 });
        using var deleteRate = await world.Client.DeleteAtAsync($"{UsTaxRatesRoot}/{theirRate}");

        Assert.Equal(1, own.GetArrayLength());
        Assert.Equal(0, Assert.Single(own.EnumerateArray()).GetProperty("rates").GetArrayLength());
        Assert.All(new[] { update, delete, addRate, updateRate, deleteRate }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }
}

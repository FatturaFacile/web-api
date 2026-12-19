// <copyright file="TravelRatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The per-diem and mileage rate tables of travel expense over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TravelRatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string PerDiem = "/api/v1/travel/rates/per-diem";
    private const string Mileage = "/api/v1/travel/rates/mileage";
    private const string Defaults = "/api/v1/travel/rates/defaults";

    /// <summary>A per-diem rate is created, listed with filters, replaced and deleted; the rules of the key and of the fields are enforced.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiemRates_AreCreated_Listed_Replaced_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelPerDiem");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var created = await owner.CreateAsync(PerDiem, Rate("IT", 2027, "domestic", country: null, daily: 46.48m));
        var id = created.Id();
        Assert.Equal("IT", created.GetProperty("jurisdiction").GetString());
        Assert.Equal(46.48m, created.GetProperty("daily_amount").AsDecimal());
        Assert.Equal(0m, created.GetProperty("lodging_deduction_percent").AsDecimal());
        Assert.False(created.GetProperty("deduct_each_meal").GetBoolean());
        Assert.Equal(8, created.GetProperty("half_day_min_hours").GetInt32());
        Assert.Equal(12, created.GetProperty("full_day_min_hours").GetInt32());

        var abroad = await accountant.CreateAsync(PerDiem, Rate("IT", 2027, "abroad", country: "de", daily: 77.47m));
        Assert.Equal("DE", abroad.GetProperty("country").GetString());
        _ = await owner.CreateAsync(PerDiem, Rate("CH", 2026, "domestic", country: null, daily: 75m));

        using var duplicate = await owner.PostAsJsonAsync(PerDiem, Rate("IT", 2027, "domestic", country: null, daily: 1m));
        using var otherCountry = await owner.PostAsJsonAsync(PerDiem, Rate("IT", 2027, "domestic", country: "FR", daily: 1m));
        using var empty = await owner.PostAsJsonAsync(PerDiem, new { });
        using var invalid = await owner.PostAsJsonAsync(PerDiem, new { jurisdiction = "FR", year = 1999, scope = "moon", country = "DEU", currency = "USD", daily_amount = -1, half_day_min_hours = 10, full_day_min_hours = 6 });
        using var wrongType = await owner.PostAsJsonAsync(PerDiem, new { jurisdiction = "IT", year = "x", scope = "domestic", currency = "EUR", daily_amount = "many" });
        using var byMember = await member.PostAsJsonAsync(PerDiem, Rate("IT", 2030, "domestic", country: null, daily: 1m));
        using var byReader = await reader.PostAsJsonAsync(PerDiem, Rate("IT", 2031, "domestic", country: null, daily: 1m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.Created, otherCountry.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var broken = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "jurisdiction", "year", "scope", "country", "currency", "daily_amount", "full_day_min_hours" })
        {
            Assert.True(broken.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);

        using var all = await member.GetAsync(PerDiem);
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(4, rows.Length);
        Assert.Equal([2027, 2027, 2027, 2026], rows.Select(x => x.GetProperty("year").GetInt32()));
        Assert.Equal(2, (await ListAsync(member, PerDiem + "?year=2027&scope=domestic")).Length);
        Assert.Single(await ListAsync(member, PerDiem + "?jurisdiction=CH"));
        Assert.Single(await ListAsync(member, PerDiem + "?scope=abroad"));
        Assert.Equal(4, (await ListAsync(member, PerDiem + "?year=many")).Length);

        using var update = await owner.PutAsJsonAsync($"{PerDiem}/{id}", Rate("IT", 2027, "domestic", country: null, daily: 50m, notes: "Reviewed"));
        var updated = (await update.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(50m, updated.GetProperty("daily_amount").AsDecimal());
        Assert.Equal("Reviewed", updated.GetProperty("notes").GetString());
        using var keepsOwn = await owner.PutAsJsonAsync($"{PerDiem}/{id}", Rate("IT", 2027, "domestic", country: null, daily: 51m));
        using var clash = await owner.PutAsJsonAsync($"{PerDiem}/{id}", Rate("IT", 2027, "abroad", country: "DE", daily: 1m));
        using var missing = await owner.PutAsJsonAsync($"{PerDiem}/{Guid.NewGuid()}", Rate("IT", 2040, "domestic", country: null, daily: 1m));
        using var invalidUpdate = await owner.PutAsJsonAsync($"{PerDiem}/{id}", new { });
        using var updateByMember = await member.PutAsJsonAsync($"{PerDiem}/{id}", Rate("IT", 2027, "domestic", country: null, daily: 1m));
        Assert.Equal(HttpStatusCode.OK, keepsOwn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, updateByMember.StatusCode);

        using var deleteByMember = await member.DeleteAsync(new Uri($"{PerDiem}/{id}", UriKind.Relative));
        using var deleted = await owner.DeleteAsync(new Uri($"{PerDiem}/{id}", UriKind.Relative));
        using var deletedAgain = await owner.DeleteAsync(new Uri($"{PerDiem}/{id}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Forbidden, deleteByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        using var freed = await owner.PostAsJsonAsync(PerDiem, Rate("IT", 2027, "domestic", country: null, daily: 46.48m));
        Assert.Equal(HttpStatusCode.Created, freed.StatusCode);
    }

    /// <summary>A mileage rate is created, listed with filters, replaced and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageRates_AreCreated_Listed_Replaced_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelMileage");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var created = await owner.CreateAsync(Mileage, Vehicle("IT", 2027, "car", 0.4m));
        var id = created.Id();
        Assert.Equal(0.4m, created.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal("car", created.GetProperty("vehicle_type").GetString());
        _ = await owner.CreateAsync(Mileage, Vehicle("IT", 2027, "motorcycle", 0.2m));
        _ = await owner.CreateAsync(Mileage, Vehicle("CH", 2026, "bicycle", 0.1m));

        using var duplicate = await owner.PostAsJsonAsync(Mileage, Vehicle("IT", 2027, "car", 0.5m));
        using var empty = await owner.PostAsJsonAsync(Mileage, new { });
        using var invalid = await owner.PostAsJsonAsync(Mileage, new { jurisdiction = "FR", year = 3000, vehicle_type = "boat", currency = "USD", rate_per_km = 1000 });
        using var byMember = await member.PostAsJsonAsync(Mileage, Vehicle("IT", 2030, "car", 0.4m));
        using var byReader = await reader.PostAsJsonAsync(Mileage, Vehicle("IT", 2031, "car", 0.4m));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var broken = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "jurisdiction", "year", "vehicle_type", "currency", "rate_per_km" })
        {
            Assert.True(broken.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);

        Assert.Equal(3, (await ListAsync(member, Mileage)).Length);
        Assert.Equal(2, (await ListAsync(member, Mileage + "?year=2027&jurisdiction=IT")).Length);
        Assert.Single(await ListAsync(member, Mileage + "?vehicle_type=bicycle"));

        using var update = await owner.PutAsJsonAsync($"{Mileage}/{id}", Vehicle("IT", 2027, "car", 0.45m));
        using var clash = await owner.PutAsJsonAsync($"{Mileage}/{id}", Vehicle("IT", 2027, "motorcycle", 0.45m));
        using var missing = await owner.PutAsJsonAsync($"{Mileage}/{Guid.NewGuid()}", Vehicle("IT", 2040, "car", 0.45m));
        using var updateByMember = await member.PutAsJsonAsync($"{Mileage}/{id}", Vehicle("IT", 2027, "car", 0.45m));
        Assert.Equal(0.45m, (await update.ReadJsonAsync()).GetProperty("data").GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, updateByMember.StatusCode);

        using var deleteByMember = await member.DeleteAsync(new Uri($"{Mileage}/{id}", UriKind.Relative));
        using var deleted = await owner.DeleteAsync(new Uri($"{Mileage}/{id}", UriKind.Relative));
        using var deletedAgain = await owner.DeleteAsync(new Uri($"{Mileage}/{id}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Forbidden, deleteByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(2, (await ListAsync(member, Mileage)).Length);
    }

    /// <summary>The reference rates are added once; what the company already has is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Defaults_AddTheReferenceRates_OnlyOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelDefaults");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var first = await owner.PostAsJsonAsync(Defaults, new { jurisdiction = "IT", year = 2028 });
        var created = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(2, created.GetProperty("per_diem_created").GetInt32());
        Assert.Equal(2, created.GetProperty("mileage_created").GetInt32());

        using var again = await owner.PostAsJsonAsync(Defaults, new { jurisdiction = "IT", year = 2028 });
        var none = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, none.GetProperty("per_diem_created").GetInt32());
        Assert.Equal(0, none.GetProperty("mileage_created").GetInt32());

        using var swiss = await owner.PostAsJsonAsync(Defaults, new { jurisdiction = "CH", year = 2028 });
        Assert.Equal(2, (await swiss.ReadJsonAsync()).GetProperty("data").GetProperty("per_diem_created").GetInt32());

        var italy = await ListAsync(member, PerDiem + "?jurisdiction=IT&year=2028");
        Assert.Equal([46.48m, 77.47m], italy.Select(x => x.GetProperty("daily_amount").AsDecimal()).Order());
        Assert.All(italy, x => Assert.Equal("EUR", x.GetProperty("currency").GetString()));
        var cars = await ListAsync(member, Mileage + "?jurisdiction=CH&vehicle_type=car");
        Assert.Equal(0.7m, Assert.Single(cars).GetProperty("rate_per_km").AsDecimal());
        Assert.Equal("CHF", cars[0].GetProperty("currency").GetString());

        using var partial = await owner.PostAsJsonAsync(PerDiem, Rate("IT", 2029, "domestic", country: null, daily: 60m));
        Assert.Equal(HttpStatusCode.Created, partial.StatusCode);
        using var topUp = await owner.PostAsJsonAsync(Defaults, new { jurisdiction = "IT", year = 2029 });
        var added = (await topUp.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, added.GetProperty("per_diem_created").GetInt32());
        Assert.Equal(2, added.GetProperty("mileage_created").GetInt32());

        using var empty = await owner.PostAsJsonAsync(Defaults, new { });
        using var invalid = await owner.PostAsJsonAsync(Defaults, new { jurisdiction = "FR", year = 1 });
        using var byMember = await member.PostAsJsonAsync(Defaults, new { jurisdiction = "IT", year = 2030 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
    }

    /// <summary>The rates of a company are not visible to another company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rates_AreIsolatedPerCompany()
    {
        var first = await factory.SeedPurchasesWorldAsync("TravelIsolationA");
        var second = await factory.SeedPurchasesWorldAsync("TravelIsolationB");
        using var firstOwner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var secondOwner = await factory.CreateBearerClientAsync(second.OwnerEmail);

        _ = await firstOwner.CreateAsync(PerDiem, Rate("IT", 2027, "domestic", country: null, daily: 46.48m));
        _ = await firstOwner.CreateAsync(Mileage, Vehicle("IT", 2027, "car", 0.4m));

        Assert.Empty(await ListAsync(secondOwner, PerDiem));
        Assert.Empty(await ListAsync(secondOwner, Mileage));
        using var created = await secondOwner.PostAsJsonAsync(PerDiem, Rate("IT", 2027, "domestic", country: null, daily: 1m));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
    }

    private static object Rate(string jurisdiction, int year, string scope, string? country, decimal daily, string? notes = null) => new
    {
        jurisdiction,
        year,
        scope,
        country,
        currency = string.Equals(jurisdiction, "CH", StringComparison.Ordinal) ? "CHF" : "EUR",
        daily_amount = daily,
        notes,
    };

    private static object Vehicle(string jurisdiction, int year, string type, decimal rate) => new
    {
        jurisdiction,
        year,
        vehicle_type = type,
        currency = string.Equals(jurisdiction, "CH", StringComparison.Ordinal) ? "CHF" : "EUR",
        rate_per_km = rate,
    };

    private static async Task<System.Text.Json.JsonElement[]> ListAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }
}

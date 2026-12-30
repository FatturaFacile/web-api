// <copyright file="TravelTripPerDiemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Travel;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.TravelTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The per-diem days and the mileage claim changes of a business trip over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TravelTripPerDiemTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string PerDiemRates = "/api/v1/travel/rates/per-diem";

    /// <summary>The per-diem days are calculated from the rate table, keep the meals sent by day and are listed with their totals.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiem_IsCalculated_FromTheRateTable()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelPerDiem");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelPerDiemForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var plain = await factory.CreateBearerClientAsync(plainEmail);
        using var rate = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2027, scope = "domestic", currency = "EUR", daily_amount = 100m, tax_free_daily_amount = 60m, lodging_deduction_percent = 30m, breakfast_deduction_percent = 10m, meal_deduction_percent = 20m, deduct_each_meal = false, half_day_min_hours = 8, full_day_min_hours = 12 });
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);

        var trip = await member.CreateAsync(Trips, Body("Per diem", "2027-09-01", "2027-09-03", "08:00", "20:00"));
        var path = $"{Trips}/{trip.Id()}/per-diem";

        using var none = await member.GetAsync(path);
        var empty = await none.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, none.StatusCode);
        Assert.Empty(empty.GetProperty("data").EnumerateArray());
        Assert.Equal(0m, empty.GetProperty("meta").GetProperty("totals").GetProperty("amount").AsDecimal());

        using var plain200 = await member.PutAsync(path, content: null);
        var days = (await plain200.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(HttpStatusCode.OK, plain200.StatusCode);
        Assert.Equal(["2027-09-01", "2027-09-02", "2027-09-03"], days.Select(d => d.GetProperty("day").GetString()));
        Assert.Equal([16m, 24m, 20m], days.Select(d => d.GetProperty("hours_away").AsDecimal()));
        Assert.All(days, d => Assert.Equal(100m, d.GetProperty("amount").AsDecimal()));
        Assert.Equal(40m, days[0].GetProperty("taxable_amount").AsDecimal());

        using var withMeals = await member.PutAsJsonAsync(path, new
        {
            days = new object[]
            {
                new { day = "2027-09-02", lunch_provided = true, dinner_provided = true, lodging_provided = true },
                new { day = "2027-09-03", breakfast_provided = true },
            },
        });
        var calculated = await withMeals.ReadJsonAsync();
        var rows = calculated.GetProperty("data").EnumerateArray().ToArray();
        var totals = calculated.GetProperty("meta").GetProperty("totals");
        Assert.Equal(HttpStatusCode.OK, withMeals.StatusCode);
        Assert.Equal(50m, rows[1].GetProperty("amount").AsDecimal());
        Assert.Equal(50m, rows[1].GetProperty("deduction_amount").AsDecimal());
        Assert.Equal(30m, rows[1].GetProperty("tax_free_amount").AsDecimal());
        Assert.Equal(20m, rows[1].GetProperty("taxable_amount").AsDecimal());
        Assert.True(rows[1].GetProperty("lodging_provided").GetBoolean());
        Assert.Equal(90m, rows[2].GetProperty("amount").AsDecimal());
        Assert.Equal(54m, rows[2].GetProperty("tax_free_amount").AsDecimal());
        Assert.Equal(100m, rows[0].GetProperty("amount").AsDecimal());
        Assert.Equal(240m, totals.GetProperty("amount").AsDecimal());
        Assert.Equal(144m, totals.GetProperty("tax_free_amount").AsDecimal());
        Assert.Equal(96m, totals.GetProperty("taxable_amount").AsDecimal());
        Assert.Equal("EUR", totals.GetProperty("currency").GetString());

        using var again = await member.PutAsync(path, content: null);
        var kept = await again.ReadJsonAsync();
        Assert.Equal(240m, kept.GetProperty("meta").GetProperty("totals").GetProperty("amount").AsDecimal());
        using var listed = await reader.GetAsync(path);
        Assert.Equal(HttpStatusCode.Forbidden, listed.StatusCode);
        using var shown = await owner.GetAsync($"{Trips}/{trip.Id()}");
        Assert.Equal(3, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("per_diem_days").GetArrayLength());

        using var outside = await member.PutAsJsonAsync(path, new { days = new[] { new { day = "2027-09-09" } } });
        using var duplicate = await member.PutAsJsonAsync(path, new { days = new[] { new { day = "2027-09-01" }, new { day = "2027-09-01" } } });
        using var noDay = await member.PutAsJsonAsync(path, new { days = new[] { new { lunch_provided = true } } });
        using var wrongTypes = await member.PutAsJsonAsync(path, new { days = new[] { new { day = "1 September", lunch_provided = "yes" } } });
        using var notAnArray = await member.PutAsJsonAsync(path, new { days = "all" });
        using var tooMany = await member.PutAsJsonAsync(path, new { days = Enumerable.Range(0, 367).Select(i => new { day = new DateOnly(2027, 1, 1).AddDays(i).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) }).ToArray() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.True((await outside.ReadJsonAsync()).HasError("days"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("days.1.day"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDay.StatusCode);
        Assert.True((await noDay.ReadJsonAsync()).HasError("days.0.day"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnArray.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.True((await tooMany.ReadJsonAsync()).HasError("days"));

        using var byReader = await reader.PutAsync(path, content: null);
        using var notYours = await plain.PutAsync(path, content: null);
        using var notYoursList = await plain.GetAsync(path);
        using var foreignTrip = await stranger.PutAsync(path, content: null);
        using var foreignList = await stranger.GetAsync(path);
        using var missing = await member.PutAsync($"{Trips}/{Guid.NewGuid()}/per-diem", content: null);
        using var missingList = await member.GetAsync($"{Trips}/{Guid.NewGuid()}/per-diem");
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notYours.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notYoursList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingList.StatusCode);

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Submitted);
        using var submitted = await member.PutAsync(path, content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submitted.StatusCode);
        Assert.True((await submitted.ReadJsonAsync()).HasError("status"));
        using var stillListed = await member.GetAsync(path);
        Assert.Equal(3, (await stillListed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>The first and last days count only the hours away, a day below the thresholds counts nothing and a single day uses the times of the trip.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiem_CountsTheHoursAwayOfEveryDay()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelHours");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var rate = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2027, scope = "domestic", currency = "EUR", daily_amount = 100m, lodging_deduction_percent = 60m, breakfast_deduction_percent = 60m, meal_deduction_percent = 30m, deduct_each_meal = true, half_day_min_hours = 8, full_day_min_hours = 12 });
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);

        var twoDays = await member.CreateAsync(Trips, Body("Two days", "2027-09-01", "2027-09-02", "20:00", "10:30"));
        using var split = await member.PutAsync($"{Trips}/{twoDays.Id()}/per-diem", content: null);
        var rows = (await split.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal([4m, 10.5m], rows.Select(d => d.GetProperty("hours_away").AsDecimal()));
        Assert.Equal([0m, 0.5m], rows.Select(d => d.GetProperty("day_factor").AsDecimal()));
        Assert.Equal([0m, 50m], rows.Select(d => d.GetProperty("gross_amount").AsDecimal()));
        Assert.Equal(50m, rows[1].GetProperty("tax_free_amount").AsDecimal());

        var single = await member.CreateAsync(Trips, Body("Single day", "2027-10-01", "2027-10-01", "07:00", "15:20"));
        using var oneDay = await member.PutAsync($"{Trips}/{single.Id()}/per-diem", content: null);
        var one = (await oneDay.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(8.33m, one.GetProperty("hours_away").AsDecimal());
        Assert.Equal(0.5m, one.GetProperty("day_factor").AsDecimal());

        // A day trip cannot end before it starts
        using var backwards = await member.PostAsJsonAsync(Trips, Body("Backwards", "2027-10-05", "2027-10-05", "18:00", "09:00"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.True((await backwards.ReadJsonAsync()).HasError("return_time"));

        var wholeDays = await member.CreateAsync(Trips, new { purpose = "No times", destination_city = "Rome", destination_country = "IT", start_date = "2027-10-10", end_date = "2027-10-11", rate_jurisdiction = "IT" });
        using var full = await member.PutAsJsonAsync($"{Trips}/{wholeDays.Id()}/per-diem", new { days = new[] { new { day = "2027-10-10", breakfast_provided = true, lunch_provided = true, dinner_provided = true, lodging_provided = true } } });
        var all = (await full.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(24m, all[0].GetProperty("hours_away").AsDecimal());
        Assert.Equal(0m, all[0].GetProperty("amount").AsDecimal());
        Assert.Equal(100m, all[0].GetProperty("deduction_amount").AsDecimal());
        Assert.Equal(100m, all[1].GetProperty("amount").AsDecimal());
    }

    /// <summary>The destination country row wins over the generic one, a missing rate or a rate in another currency is refused, and the latest earlier year is used.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiem_FindsTheRate_ByCountryAndYear()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelRateLookup");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var abroad = await member.CreateAsync(Trips, new { purpose = "Berlin", destination_city = "Berlin", destination_country = "DE", start_date = "2028-03-01", end_date = "2028-03-01", rate_jurisdiction = "IT", departure_time = "06:00", return_time = "20:00" });
        using var missing = await member.PutAsync($"{Trips}/{abroad.Id()}/per-diem", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("rate"));

        using var generic = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2027, scope = "abroad", currency = "EUR", daily_amount = 80m });
        using var domestic = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2027, scope = "domestic", currency = "EUR", daily_amount = 50m });
        Assert.Equal(HttpStatusCode.Created, generic.StatusCode);
        Assert.Equal(HttpStatusCode.Created, domestic.StatusCode);
        using var useGeneric = await member.PutAsync($"{Trips}/{abroad.Id()}/per-diem", content: null);
        Assert.Equal(80m, (await useGeneric.ReadJsonAsync()).GetProperty("data")[0].GetProperty("amount").AsDecimal());

        using var germany = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2027, scope = "abroad", country = "DE", currency = "EUR", daily_amount = 90m });
        using var france = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2027, scope = "abroad", country = "FR", currency = "EUR", daily_amount = 95m });
        using var newer = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2028, scope = "abroad", currency = "EUR", daily_amount = 85m });
        Assert.Equal(HttpStatusCode.Created, germany.StatusCode);
        Assert.Equal(HttpStatusCode.Created, france.StatusCode);
        Assert.Equal(HttpStatusCode.Created, newer.StatusCode);
        using var useCountry = await member.PutAsync($"{Trips}/{abroad.Id()}/per-diem", content: null);
        Assert.Equal(85m, (await useCountry.ReadJsonAsync()).GetProperty("data")[0].GetProperty("amount").AsDecimal());

        var older = await member.CreateAsync(Trips, new { purpose = "Berlin 2027", destination_city = "Berlin", destination_country = "DE", start_date = "2027-03-01", end_date = "2027-03-01", rate_jurisdiction = "IT", departure_time = "06:00", return_time = "20:00" });
        using var useOlder = await member.PutAsync($"{Trips}/{older.Id()}/per-diem", content: null);
        Assert.Equal(90m, (await useOlder.ReadJsonAsync()).GetProperty("data")[0].GetProperty("amount").AsDecimal());

        var swissCurrency = await member.CreateAsync(Trips, new { purpose = "Franc", destination_city = "Rome", destination_country = "IT", start_date = "2027-04-01", end_date = "2027-04-01", rate_jurisdiction = "IT", currency = "CHF" });
        using var mismatch = await member.PutAsync($"{Trips}/{swissCurrency.Id()}/per-diem", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.True((await mismatch.ReadJsonAsync()).HasError("currency"));

        var swiss = await member.CreateAsync(Trips, new { purpose = "Zurich", destination_city = "Zurich", destination_country = "CH", start_date = "2027-04-01", end_date = "2027-04-01", rate_jurisdiction = "CH" });
        using var noSwissRate = await member.PutAsync($"{Trips}/{swiss.Id()}/per-diem", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSwissRate.StatusCode);
    }

    /// <summary>Changing the dates, times, country, jurisdiction or currency of a draft trip clears its calculated days; other changes keep them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiem_IsCleared_WhenTheTripChanges()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelPerDiemClear");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var rate = await owner.PostAsJsonAsync(PerDiemRates, new { jurisdiction = "IT", year = 2027, scope = "domestic", currency = "EUR", daily_amount = 100m });
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);

        var trip = await member.CreateAsync(Trips, Body("Clear", "2027-09-01", "2027-09-02", "08:00", "20:00"));
        var path = $"{Trips}/{trip.Id()}";
        using var calculated = await member.PutAsync($"{path}/per-diem", content: null);
        Assert.Equal(HttpStatusCode.OK, calculated.StatusCode);

        using var sameFields = await member.PutAsJsonAsync(path, Body("Renamed", "2027-09-01", "2027-09-02", "08:00", "20:00"));
        Assert.Equal(HttpStatusCode.OK, sameFields.StatusCode);
        using var kept = await member.GetAsync($"{path}/per-diem");
        Assert.Equal(2, (await kept.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var moved = await member.PutAsJsonAsync(path, Body("Renamed", "2027-09-01", "2027-09-03", "08:00", "20:00"));
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        using var cleared = await member.GetAsync($"{path}/per-diem");
        Assert.Empty((await cleared.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var shown = await member.GetAsync(path);
        Assert.Empty((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("per_diem_days").EnumerateArray());

        using var again = await member.PutAsync($"{path}/per-diem", content: null);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        using var deleted = await member.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(0, await factory.CountTripRowsAsync<TravelPerDiemDay>(trip.Id(), deleted: false));
        Assert.True(await factory.CountTripRowsAsync<TravelPerDiemDay>(trip.Id(), deleted: true) > 0);
    }

    /// <summary>A mileage claim is replaced with the rate in force and removed while the trip is being worked on.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageClaims_AreUpdatedAndRemoved()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelClaims");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelClaimsForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var plain = await factory.CreateBearerClientAsync(plainEmail);
        using var first = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "car", currency = "EUR", rate_per_km = 0.4m });
        using var second = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "motorcycle", currency = "EUR", rate_per_km = 0.2m });
        using var swiss = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "bicycle", currency = "CHF", rate_per_km = 0.1m });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.Created, swiss.StatusCode);

        var trip = await member.CreateAsync(Trips, TripBody("Claims", "2027-09-01", "2027-09-05"));
        var other = await member.CreateAsync(Trips, TripBody("Other", "2027-10-01", "2027-10-05"));
        var path = $"{Trips}/{trip.Id()}/mileage-claims";
        var claim = await member.CreateAsync(path, new { travel_date = "2027-09-02", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 10m });
        var body = new { travel_date = "2027-09-03", from_location = " C ", to_location = "D", vehicle_type = "motorcycle", round_trip = true, distance_km = 25.5m, notes = " Client " };

        using var replaced = await member.PutAsJsonAsync($"{path}/{claim.Id()}", body);
        var data = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal(claim.Id(), data.Id());
        Assert.Equal("C", data.GetProperty("from_location").GetString());
        Assert.Equal("motorcycle", data.GetProperty("vehicle_type").GetString());
        Assert.Equal(0.2m, data.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(10.2m, data.GetProperty("amount").AsDecimal());
        Assert.Equal("Client", data.GetProperty("notes").GetString());
        using var shown = await member.GetAsync($"{Trips}/{trip.Id()}");
        Assert.Single((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("mileage_claims").EnumerateArray());

        using var outside = await member.PutAsJsonAsync($"{path}/{claim.Id()}", new { travel_date = "2027-09-09", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 1 });
        using var otherCurrency = await member.PutAsJsonAsync($"{path}/{claim.Id()}", new { travel_date = "2027-09-03", from_location = "A", to_location = "B", vehicle_type = "bicycle", distance_km = 1 });
        using var empty = await member.PutAsJsonAsync($"{path}/{claim.Id()}", new { });
        using var byReader = await reader.PutAsJsonAsync($"{path}/{claim.Id()}", body);
        using var notYours = await plain.PutAsJsonAsync($"{path}/{claim.Id()}", body);
        using var foreignTrip = await stranger.PutAsJsonAsync($"{path}/{claim.Id()}", body);
        using var otherTrip = await member.PutAsJsonAsync($"{Trips}/{other.Id()}/mileage-claims/{claim.Id()}", new { travel_date = "2027-10-02", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 1 });
        using var missing = await member.PutAsJsonAsync($"{path}/{Guid.NewGuid()}", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.True((await outside.ReadJsonAsync()).HasError("travel_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherCurrency.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notYours.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var notYoursDelete = await plain.DeleteAsync($"{path}/{claim.Id()}");
        using var byReaderDelete = await reader.DeleteAsync($"{path}/{claim.Id()}");
        using var otherTripDelete = await member.DeleteAsync($"{Trips}/{other.Id()}/mileage-claims/{claim.Id()}");
        using var foreignDelete = await stranger.DeleteAsync($"{path}/{claim.Id()}");
        Assert.Equal(HttpStatusCode.Forbidden, notYoursDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReaderDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherTripDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Submitted);
        using var submittedUpdate = await member.PutAsJsonAsync($"{path}/{claim.Id()}", body);
        using var submittedDelete = await member.DeleteAsync($"{path}/{claim.Id()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submittedUpdate.StatusCode);
        Assert.True((await submittedUpdate.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submittedDelete.StatusCode);

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Approved);
        using var removed = await member.DeleteAsync($"{path}/{claim.Id()}");
        using var again = await member.DeleteAsync($"{path}/{claim.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    private static object Body(string purpose, string start, string end, string departure, string back) => new
    {
        purpose,
        destination_city = "Milan",
        destination_country = "IT",
        start_date = start,
        end_date = end,
        departure_time = departure,
        return_time = back,
        rate_jurisdiction = "IT",
    };
}

// <copyright file="TravelTripItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Travel;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.TravelTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The itinerary legs and the mileage claims of a business trip over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TravelTripItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>Legs are added in sequence, replaced and removed, and the single trip lists them in order.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Legs_AreAddedUpdatedAndRemoved()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelLegs");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelLegsForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var trip = await member.CreateAsync(Trips, TripBody("Legs", "2027-09-01", "2027-09-03", budget: 1000m));
        var other = await member.CreateAsync(Trips, TripBody("Other", "2027-10-01", "2027-10-03"));
        var path = $"{Trips}/{trip.Id()}/legs";

        var first = await member.CreateAsync(path, new { leg_type = "flight", from_location = " Zurich ", to_location = " Berlin ", provider = "Swiss", booking_reference = "ABC123", booking_status = "booked", booked_cost = 210.505m, departs_at = "2027-09-01T07:00:00Z", arrives_at = "2027-09-01T08:30:00Z", notes = "Window seat" });
        var second = await owner.CreateAsync(path, new { leg_type = "hotel", to_location = "Berlin Mitte", departs_at = "2027-09-01T15:00:00Z", arrives_at = "2027-09-03T11:00:00Z", booked_cost = 300m, currency = "EUR" });
        var explicitPosition = await member.CreateAsync(path, new { leg_type = "train", to_location = "Home", sequence = 1 });

        Assert.Equal(1, first.GetProperty("sequence").GetInt32());
        Assert.Equal("Zurich", first.GetProperty("from_location").GetString());
        Assert.Equal("Berlin", first.GetProperty("to_location").GetString());
        Assert.Equal(210.51m, first.GetProperty("booked_cost").AsDecimal());
        Assert.Equal("booked", first.GetProperty("booking_status").GetString());
        Assert.Equal(trip.Id(), first.GetProperty("trip_id").GetString());
        Assert.Equal("EUR", first.GetProperty("currency").GetString());
        Assert.Equal(2, second.GetProperty("sequence").GetInt32());
        Assert.Equal("planned", second.GetProperty("booking_status").GetString());
        Assert.Equal(1, explicitPosition.GetProperty("sequence").GetInt32());
        Assert.Equal(0m, explicitPosition.GetProperty("booked_cost").AsDecimal());
        Assert.Equal(JsonValueKind.Null, explicitPosition.GetProperty("departs_at").ValueKind);

        using var replaced = await member.PutAsJsonAsync($"{path}/{first.Id()}", new { leg_type = "flight", to_location = "Hamburg", booked_cost = 99m, booking_status = "cancelled", sequence = 5 });
        var changed = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal("Hamburg", changed.GetProperty("to_location").GetString());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("from_location").ValueKind);
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("provider").ValueKind);
        Assert.Equal(5, changed.GetProperty("sequence").GetInt32());
        Assert.Equal("cancelled", changed.GetProperty("booking_status").GetString());
        using var keeps = await member.PutAsJsonAsync($"{path}/{first.Id()}", new { leg_type = "car", to_location = "Hamburg" });
        var kept = (await keeps.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5, kept.GetProperty("sequence").GetInt32());
        Assert.Equal(99m, kept.GetProperty("booked_cost").AsDecimal());
        Assert.Equal("cancelled", kept.GetProperty("booking_status").GetString());

        using var shown = await member.GetAsync($"{Trips}/{trip.Id()}");
        var legs = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("legs").EnumerateArray().ToArray();
        Assert.Equal(["Home", "Berlin Mitte", "Hamburg"], legs.Select(l => l.GetProperty("to_location").GetString()));

        using var noHotelDates = await member.PostAsJsonAsync(path, new { leg_type = "hotel", to_location = "Berlin", departs_at = "2027-09-01T15:00:00Z" });
        using var wrongCurrency = await member.PostAsJsonAsync(path, new { leg_type = "car", to_location = "Berlin", currency = "CHF" });
        using var empty = await member.PostAsJsonAsync(path, new { });
        using var invalid = await member.PostAsJsonAsync(path, new { leg_type = "boat", to_location = "x", sequence = 0, arrives_at = "2027-09-01T07:00:00Z", departs_at = "2027-09-01T08:00:00Z", booked_cost = -1, booking_status = "lost", currency = "USD" });
        using var wrongTypes = await member.PostAsJsonAsync(path, new { leg_type = "car", to_location = "x", departs_at = "tomorrow", booked_cost = "free" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noHotelDates.StatusCode);
        Assert.True((await noHotelDates.ReadJsonAsync()).HasError("departs_at"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongCurrency.StatusCode);
        Assert.True((await wrongCurrency.ReadJsonAsync()).HasError("currency"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var broken = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "leg_type", "sequence", "arrives_at", "booked_cost", "booking_status", "currency" })
        {
            Assert.True(broken.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);

        using var byReader = await reader.PostAsJsonAsync(path, new { leg_type = "car", to_location = "x" });
        using var foreignTrip = await stranger.PostAsJsonAsync(path, new { leg_type = "car", to_location = "x" });
        using var missingTrip = await member.PostAsJsonAsync($"{Trips}/{Guid.NewGuid()}/legs", new { leg_type = "car", to_location = "x" });
        using var otherTripLeg = await member.PutAsJsonAsync($"{Trips}/{other.Id()}/legs/{first.Id()}", new { leg_type = "car", to_location = "x" });
        using var missingLeg = await member.PutAsJsonAsync($"{path}/{Guid.NewGuid()}", new { leg_type = "car", to_location = "x" });
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherTripLeg.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingLeg.StatusCode);

        using var notYours = await member.DeleteAsync($"{Trips}/{other.Id()}/legs/{first.Id()}");
        using var removed = await member.DeleteAsync($"{path}/{first.Id()}");
        using var again = await member.DeleteAsync($"{path}/{first.Id()}");
        using var byReaderDelete = await reader.DeleteAsync($"{path}/{second.Id()}");
        Assert.Equal(HttpStatusCode.NotFound, notYours.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReaderDelete.StatusCode);

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Submitted);
        using var submittedAdd = await member.PostAsJsonAsync(path, new { leg_type = "car", to_location = "x" });
        using var submittedUpdate = await member.PutAsJsonAsync($"{path}/{second.Id()}", new { leg_type = "car", to_location = "x" });
        using var submittedDelete = await member.DeleteAsync($"{path}/{second.Id()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submittedAdd.StatusCode);
        Assert.True((await submittedAdd.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submittedUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submittedDelete.StatusCode);
    }

    /// <summary>A mileage claim snapshots the rate of the latest year not after the journey and doubles a round trip.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageClaims_SnapshotTheRate()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelMileage");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelMileageForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var plain = await factory.CreateBearerClientAsync(plainEmail);
        using var older = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2026, vehicle_type = "car", currency = "EUR", rate_per_km = 0.35m });
        using var current = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "car", currency = "EUR", rate_per_km = 0.4m });
        using var swiss = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "bicycle", currency = "CHF", rate_per_km = 0.1m });
        using var earlier = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2026, vehicle_type = "motorcycle", currency = "EUR", rate_per_km = 0.2m });
        Assert.Equal(HttpStatusCode.Created, older.StatusCode);
        Assert.Equal(HttpStatusCode.Created, current.StatusCode);
        Assert.Equal(HttpStatusCode.Created, swiss.StatusCode);
        Assert.Equal(HttpStatusCode.Created, earlier.StatusCode);

        var trip = await member.CreateAsync(Trips, TripBody("Drive", "2027-01-01", "2028-01-05"));
        var path = $"{Trips}/{trip.Id()}/mileage-claims";

        var oneWay = await member.CreateAsync(path, new { travel_date = "2027-03-10", from_location = " Milan ", to_location = "Turin", vehicle_type = "car", distance_km = 10.55m, notes = " Customer " });
        var roundTrip = await member.CreateAsync(path, new { travel_date = "2027-03-11", from_location = "Turin", to_location = "Milan", vehicle_type = "car", round_trip = true, distance_km = 10.55m });
        var fallback = await member.CreateAsync(path, new { travel_date = "2028-01-02", from_location = "A", to_location = "B", vehicle_type = "motorcycle", distance_km = 100 });

        Assert.Equal(4.22m, oneWay.GetProperty("amount").AsDecimal());
        Assert.Equal(0.4m, oneWay.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal("EUR", oneWay.GetProperty("currency").GetString());
        Assert.Equal("Milan", oneWay.GetProperty("from_location").GetString());
        Assert.Equal("Customer", oneWay.GetProperty("notes").GetString());
        Assert.False(oneWay.GetProperty("round_trip").GetBoolean());
        Assert.Equal("2027-03-10", oneWay.GetProperty("travel_date").GetString());
        Assert.Equal(trip.Id(), oneWay.GetProperty("trip_id").GetString());
        Assert.Equal(8.44m, roundTrip.GetProperty("amount").AsDecimal());
        Assert.True(roundTrip.GetProperty("round_trip").GetBoolean());
        Assert.Equal(JsonValueKind.Null, roundTrip.GetProperty("notes").ValueKind);
        Assert.Equal(0.2m, fallback.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(20m, fallback.GetProperty("amount").AsDecimal());

        using var raised = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "car", currency = "EUR", rate_per_km = 0.9m });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, raised.StatusCode);
        using var shown = await member.GetAsync($"{Trips}/{trip.Id()}");
        var claims = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("mileage_claims").EnumerateArray().ToArray();
        Assert.Equal([oneWay.Id(), roundTrip.Id(), fallback.Id()], claims.Select(c => c.Id()));
        Assert.Equal(0.4m, claims[0].GetProperty("rate_per_km").AsDecimal());

        var valid = new { travel_date = "2027-03-10", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 5 };
        using var outside = await member.PostAsJsonAsync(path, new { travel_date = "2028-01-06", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 5 });
        using var otherCurrency = await member.PostAsJsonAsync(path, new { travel_date = "2027-03-10", from_location = "A", to_location = "B", vehicle_type = "bicycle", distance_km = 5 });
        using var empty = await member.PostAsJsonAsync(path, new { });
        using var invalid = await member.PostAsJsonAsync(path, new { travel_date = "2027-03-10", from_location = "A", to_location = "B", vehicle_type = "tank", distance_km = 0, notes = new string('n', 501) });
        using var wrongTypes = await member.PostAsJsonAsync(path, new { travel_date = "10/03/2027", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = "far", round_trip = "yes" });
        using var byReader = await reader.PostAsJsonAsync(path, valid);
        using var notYours = await plain.PostAsJsonAsync(path, valid);
        using var foreignTrip = await stranger.PostAsJsonAsync(path, valid);
        using var missing = await member.PostAsJsonAsync($"{Trips}/{Guid.NewGuid()}/mileage-claims", valid);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        Assert.True((await outside.ReadJsonAsync()).HasError("travel_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherCurrency.StatusCode);
        Assert.True((await otherCurrency.ReadJsonAsync()).HasError("currency"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var broken = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "vehicle_type", "distance_km", "notes" })
        {
            Assert.True(broken.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notYours.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Rejected);
        using var rejected = await member.PostAsJsonAsync(path, valid);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.True((await rejected.ReadJsonAsync()).HasError("status"));
    }

    /// <summary>A trip with no rate for its jurisdiction cannot claim mileage, and a rate in another currency is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageClaims_NeedARateInTheCurrencyOfTheTrip()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelMileageRate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var rate = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "car", currency = "CHF", rate_per_km = 0.4m });
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);
        var trip = await owner.CreateAsync(Trips, TripBody("Drive", "2027-03-01", "2027-03-05"));
        var path = $"{Trips}/{trip.Id()}/mileage-claims";

        using var mismatch = await owner.PostAsJsonAsync(path, new { travel_date = "2027-03-02", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 5 });
        using var none = await owner.PostAsJsonAsync(path, new { travel_date = "2027-03-02", from_location = "A", to_location = "B", vehicle_type = "motorcycle", distance_km = 5 });
        using var tooOld = await owner.PostAsJsonAsync(path, new { travel_date = "2025-01-02", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.True((await mismatch.ReadJsonAsync()).HasError("currency"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await none.ReadJsonAsync()).HasError("vehicle_type"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooOld.StatusCode);
    }

    /// <summary>While the expenses feature is not migrated no expense can be linked and a trip lists none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Expenses_AreUnavailable_UntilTheExpensesFeatureArrives()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelNoExpenses");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var trip = await member.CreateAsync(Trips, TripBody("Expenses", "2027-09-01", "2027-09-02"));
        var path = $"{Trips}/{trip.Id()}/expenses";

        using var listed = await member.GetAsync(path);
        using var linked = await member.PostAsJsonAsync(path, new { expense_id = Guid.NewGuid() });
        using var unlinked = await member.DeleteAsync($"{path}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Empty((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, linked.StatusCode);
        Assert.True((await linked.ReadJsonAsync()).HasError("expense_id"));
        Assert.Equal(HttpStatusCode.NotFound, unlinked.StatusCode);
    }
}

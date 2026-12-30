// <copyright file="TravelTripsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The business trip requests of travel expense over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TravelTripsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Trips = "/api/v1/travel/trips";

    /// <summary>A trip starts as a draft with the next number; the defaults come from the company and the advance cannot exceed the budget.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trips_AreRequested_AsDrafts_WithProgressiveNumbers()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelCreate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);

        var first = await owner.CreateAsync(Trips, TripWithMoney("Customer visit", "Zurich", "ch", "2027-09-14", "2027-09-14", (300m, 100m, "CH")));
        Assert.Equal($"TR-{year}-0001", first.GetProperty("number").GetString());
        Assert.Equal("draft", first.GetProperty("status").GetString());
        Assert.Equal("CH", first.GetProperty("destination_country").GetString());
        Assert.Equal("CHF", first.GetProperty("currency").GetString());
        Assert.Equal("CH", first.GetProperty("rate_jurisdiction").GetString());
        Assert.Equal(300m, first.GetProperty("estimated_budget").AsDecimal());
        Assert.Equal(100m, first.GetProperty("advance_amount").AsDecimal());
        Assert.Equal(world.Owner.ToString(), first.GetProperty("user_id").GetString());
        Assert.Equal(world.Owner.ToString(), first.GetProperty("employee").GetProperty("id").GetString());
        Assert.False(string.IsNullOrEmpty(first.GetProperty("employee").GetProperty("name").GetString()));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("advance_paid_at").ValueKind);
        Assert.False(first.TryGetProperty("legs", out _));

        var second = await member.CreateAsync(Trips, new
        {
            purpose = "Trade fair",
            destination_city = "Berlin",
            destination_country = "DE",
            start_date = "2027-10-01",
            end_date = "2027-10-03",
            departure_time = "07:30",
            return_time = "19:00",
        });
        Assert.Equal($"TR-{year}-0002", second.GetProperty("number").GetString());
        Assert.Equal(memberId.ToString(), second.GetProperty("user_id").GetString());
        Assert.Equal(0m, second.GetProperty("estimated_budget").AsDecimal());
        Assert.Equal(0m, second.GetProperty("advance_amount").AsDecimal());
        Assert.False(string.IsNullOrEmpty(second.GetProperty("currency").GetString()));
        Assert.Contains(second.GetProperty("rate_jurisdiction").GetString(), new[] { "IT", "CH" });
        Assert.Equal("07:30", second.GetProperty("departure_time").GetString());

        var forMember = await owner.CreateAsync(Trips, TripFor("Training", "Rome", "IT", "2027-11-02", "2027-11-04", memberId));
        Assert.Equal(memberId.ToString(), forMember.GetProperty("user_id").GetString());
        Assert.Equal($"TR-{year}-0003", forMember.GetProperty("number").GetString());

        using var idempotentOne = await owner.PostIdempotentAsync(Trips, Trip("Retry", "Paris", "FR", "2027-12-01", "2027-12-02"), "travel-trip-key-0001");
        using var idempotentTwo = await owner.PostIdempotentAsync(Trips, Trip("Retry", "Paris", "FR", "2027-12-01", "2027-12-02"), "travel-trip-key-0001");
        Assert.Equal(HttpStatusCode.Created, idempotentOne.StatusCode);
        Assert.Equal(HttpStatusCode.Created, idempotentTwo.StatusCode);
        Assert.Equal(
            (await idempotentOne.ReadJsonAsync()).GetProperty("data").Id(),
            (await idempotentTwo.ReadJsonAsync()).GetProperty("data").Id());

        using var ownerForOther = await member.PostAsJsonAsync(Trips, TripFor("Not mine", "Rome", "IT", "2027-11-02", "2027-11-04", world.Owner));
        using var stranger = await owner.PostAsJsonAsync(Trips, TripFor("Stranger", "Rome", "IT", "2027-11-02", "2027-11-04", Guid.NewGuid()));
        using var overBudget = await owner.PostAsJsonAsync(Trips, TripWithMoney("Too much", "Rome", "IT", "2027-11-02", "2027-11-04", (100m, 100.01m, null)));
        using var empty = await owner.PostAsJsonAsync(Trips, new { });
        using var invalid = await owner.PostAsJsonAsync(Trips, new { purpose = new string('p', 501), destination_city = "Rome", destination_country = "ITA", start_date = "2027-11-05", end_date = "2027-11-04", departure_time = "7:00", currency = "USD", rate_jurisdiction = "FR", estimated_budget = -1 });
        using var sameDay = await owner.PostAsJsonAsync(Trips, new { purpose = "x", destination_city = "Rome", destination_country = "IT", start_date = "2027-11-05", end_date = "2027-11-05", departure_time = "10:00", return_time = "09:00" });
        using var wrongTypes = await owner.PostAsJsonAsync(Trips, new { purpose = "x", destination_city = "Rome", destination_country = "IT", start_date = "05/11/2027", end_date = "2027-11-05", user_id = "nobody", estimated_budget = "much" });
        using var byReader = await reader.PostAsJsonAsync(Trips, Trip("Reader", "Rome", "IT", "2027-11-02", "2027-11-04"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, ownerForOther.StatusCode);
        Assert.True((await ownerForOther.ReadJsonAsync()).HasError("user_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.True((await stranger.ReadJsonAsync()).HasError("user_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overBudget.StatusCode);
        Assert.True((await overBudget.ReadJsonAsync()).HasError("advance_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var broken = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "purpose", "destination_country", "end_date", "departure_time", "currency", "rate_jurisdiction", "estimated_budget" })
        {
            Assert.True(broken.HasError(key), key);
        }

        Assert.True((await sameDay.ReadJsonAsync()).HasError("return_time"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>A member lists the own trips, a manager every trip; the filters and the search narrow the list.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trips_AreListed_PerRole_WithFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelList");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);

        // Every client names its user in X-User-Id, so the "user_id" filter is not read as the identity of the caller
        owner.DefaultRequestHeaders.Add("X-User-Id", world.Owner.ToString());
        member.DefaultRequestHeaders.Add("X-User-Id", memberId.ToString());

        var early = await owner.CreateAsync(Trips, Trip("Audit of the plant", "Lugano", "CH", "2027-03-01", "2027-03-03"));
        var late = await member.CreateAsync(Trips, Trip("Supplier day", "Munich", "DE", "2027-08-10", "2027-08-12"));
        var middle = await owner.CreateAsync(Trips, TripFor("Board meeting", "Milan", "IT", "2027-05-20", "2027-05-21", memberId));
        await SetStatusAsync(middle.Id(), "approved");

        var ownerRows = await ListAsync(owner, Trips);
        Assert.Equal([late.Id(), middle.Id(), early.Id()], ownerRows.Select(x => x.Id()));
        Assert.Equal(ownerRows.Length, (await ListAsync(accountant, Trips)).Length);
        var memberRows = await ListAsync(member, Trips);
        Assert.Equal([late.Id(), middle.Id()], memberRows.Select(x => x.Id()));
        Assert.All(memberRows, x => Assert.Equal(memberId.ToString(), x.GetProperty("user_id").GetString()));
        Assert.Empty(await ListAsync(reader, Trips));

        Assert.Equal([late.Id(), middle.Id()], (await ListAsync(owner, $"{Trips}?user_id={memberId}")).Select(x => x.Id()));
        Assert.Equal([late.Id(), middle.Id()], (await ListAsync(member, $"{Trips}?user_id={world.Owner}")).Select(x => x.Id()));
        Assert.Equal([middle.Id()], (await ListAsync(owner, $"{Trips}?status=approved")).Select(x => x.Id()));
        Assert.Equal([middle.Id(), early.Id()], (await ListAsync(owner, $"{Trips}?date_to=2027-06-01")).Select(x => x.Id()));
        Assert.Equal([late.Id(), middle.Id()], (await ListAsync(owner, $"{Trips}?date_from=2027-05-21")).Select(x => x.Id()));
        Assert.Equal([middle.Id()], (await ListAsync(owner, $"{Trips}?date_from=2027-05-01&date_to=2027-06-01")).Select(x => x.Id()));
        Assert.Equal(3, (await ListAsync(owner, $"{Trips}?date_from=yesterday&user_id=")).Length);
        Assert.Equal([early.Id()], (await ListAsync(owner, $"{Trips}?search=lugano")).Select(x => x.Id()));
        Assert.Equal([middle.Id()], (await ListAsync(owner, $"{Trips}?search=BOARD")).Select(x => x.Id()));
        var number = early.GetProperty("number").GetString();
        Assert.Equal([early.Id()], (await ListAsync(owner, $"{Trips}?search={number}")).Select(x => x.Id()));
        Assert.Empty(await ListAsync(owner, $"{Trips}?search=nothing-like-this"));
        Assert.Equal(3, (await ListAsync(owner, $"{Trips}?search=%20")).Length);

        using var page = await owner.GetAsync($"{Trips}?per_page=2&page=2");
        var paged = await page.ReadJsonAsync();
        Assert.Single(paged.GetProperty("data").EnumerateArray());
        Assert.Equal(3, paged.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("Munich", ownerRows[0].GetProperty("destination_city").GetString());
        Assert.Equal(memberId.ToString(), ownerRows[1].GetProperty("employee").GetProperty("id").GetString());
    }

    /// <summary>A trip is shown to its employee and to a manager, with the empty detail lists; other members and other companies get 403 and 404.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsShown_ToTheEmployeeAndToManagers()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelShow");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelShowForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        var ownTrip = await member.CreateAsync(Trips, Trip("Own trip", "Bern", "CH", "2027-04-05", "2027-04-06"));
        var ownerTrip = await owner.CreateAsync(Trips, Trip("Owner trip", "Basel", "CH", "2027-04-07", "2027-04-08"));

        using var byMember = await member.GetAsync($"{Trips}/{ownTrip.Id()}");
        var shown = (await byMember.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, byMember.StatusCode);
        Assert.Equal(ownTrip.Id(), shown.Id());
        Assert.Equal("2027-04-05", shown.GetProperty("start_date").GetString());
        Assert.Equal(JsonValueKind.Array, shown.GetProperty("legs").ValueKind);
        Assert.Empty(shown.GetProperty("legs").EnumerateArray());
        Assert.Empty(shown.GetProperty("per_diem_days").EnumerateArray());
        Assert.Empty(shown.GetProperty("mileage_claims").EnumerateArray());

        using var byOwner = await owner.GetAsync($"{Trips}/{ownTrip.Id()}");
        using var byMemberOther = await member.GetAsync($"{Trips}/{ownerTrip.Id()}");
        using var byReader = await reader.GetAsync($"{Trips}/{ownTrip.Id()}");
        using var missing = await owner.GetAsync($"{Trips}/{Guid.NewGuid()}");
        using var foreignTrip = await stranger.GetAsync($"{Trips}/{ownTrip.Id()}");
        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMemberOther.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
    }

    private static object Trip(string purpose, string city, string country, string start, string end) =>
        TripWithMoney(purpose, city, country, start, end, (null, null, null));

    private static object TripFor(string purpose, string city, string country, string start, string end, Guid userId) => new
    {
        purpose,
        destination_city = city,
        destination_country = country,
        start_date = start,
        end_date = end,
        user_id = userId,
    };

    private static object TripWithMoney(string purpose, string city, string country, string start, string end, (decimal? Budget, decimal? Advance, string? Jurisdiction) money) => new
    {
        purpose,
        destination_city = city,
        destination_country = country,
        start_date = start,
        end_date = end,
        estimated_budget = money.Budget,
        advance_amount = money.Advance,
        rate_jurisdiction = money.Jurisdiction,
    };

    private static async Task<JsonElement[]> ListAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);

    private Task SetStatusAsync(string id, string status) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var trip = await db.Set<Domain.Travel.TravelTrip>().IgnoreQueryFilters().FirstAsync(x => x.Id == Guid.Parse(id));
            trip.Status = status;
            return await db.SaveChangesAsync();
        });
}

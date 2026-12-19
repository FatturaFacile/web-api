// <copyright file="TravelTripChangesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Travel;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.TravelTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Changing, deleting, approving, completing and settling the advance of a business trip over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TravelTripChangesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>A draft trip is replaced; the unsent optional values stay, the times are cleared and the employee never changes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsUpdated_WhileItIsADraft()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelUpdate");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelUpdateForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var other = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);

        var trip = await member.CreateAsync(Trips, new
        {
            purpose = "Fair",
            destination_city = "Milan",
            destination_country = "IT",
            start_date = "2027-09-01",
            end_date = "2027-09-02",
            departure_time = "07:00",
            return_time = "20:00",
            rate_jurisdiction = "IT",
            currency = "EUR",
            estimated_budget = 500m,
            advance_amount = 100m,
        });
        var path = $"{Trips}/{trip.Id()}";

        using var updated = await member.PutAsJsonAsync(path, new
        {
            purpose = "  Trade fair  ",
            destination_city = "Zurich",
            destination_country = "ch",
            start_date = "2027-09-03",
            end_date = "2027-09-05",
            user_id = world.Owner,
            estimated_budget = 800m,
        });
        var data = (await updated.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Trade fair", data.GetProperty("purpose").GetString());
        Assert.Equal("CH", data.GetProperty("destination_country").GetString());
        Assert.Equal("2027-09-03", data.GetProperty("start_date").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("departure_time").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("return_time").ValueKind);
        Assert.Equal("EUR", data.GetProperty("currency").GetString());
        Assert.Equal("IT", data.GetProperty("rate_jurisdiction").GetString());
        Assert.Equal(800m, data.GetProperty("estimated_budget").AsDecimal());
        Assert.Equal(100m, data.GetProperty("advance_amount").AsDecimal());
        Assert.Equal(memberId.ToString(), data.GetProperty("user_id").GetString());
        Assert.False(data.TryGetProperty("legs", out _));

        using var full = await owner.PutAsJsonAsync(path, new
        {
            purpose = "Managed",
            destination_city = "Bern",
            destination_country = "CH",
            start_date = "2027-09-03",
            end_date = "2027-09-03",
            departure_time = "08:00",
            return_time = "18:00",
            currency = "CHF",
            rate_jurisdiction = "CH",
            estimated_budget = 50m,
            advance_amount = 50m,
        });
        var changed = (await full.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, full.StatusCode);
        Assert.Equal("CHF", changed.GetProperty("currency").GetString());
        Assert.Equal("CH", changed.GetProperty("rate_jurisdiction").GetString());
        Assert.Equal("08:00", changed.GetProperty("departure_time").GetString());
        Assert.Equal(50m, changed.GetProperty("advance_amount").AsDecimal());

        var valid = TripBody("Valid", "2027-09-03", "2027-09-04");
        using var overBudget = await member.PutAsJsonAsync(path, TripBody("Over", "2027-09-03", "2027-09-04", budget: 10m, advance: 11m));
        using var advanceOnly = await member.PutAsJsonAsync(path, TripBody("Advance", "2027-09-03", "2027-09-04", advance: 51m));
        using var empty = await member.PutAsJsonAsync(path, new { });
        using var wrongTypes = await member.PutAsJsonAsync(path, new { purpose = "x", destination_city = "Rome", destination_country = "IT", start_date = "03/09/2027", end_date = "2027-09-05", user_id = "nobody" });
        using var byOther = await other.PutAsJsonAsync(path, valid);
        using var byReader = await reader.PutAsJsonAsync(path, valid);
        using var missing = await owner.PutAsJsonAsync($"{Trips}/{Guid.NewGuid()}", valid);
        using var foreignTrip = await stranger.PutAsJsonAsync(path, valid);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, overBudget.StatusCode);
        Assert.True((await overBudget.ReadJsonAsync()).HasError("advance_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, advanceOnly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byOther.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);

        var plain = await owner.CreateAsync(Trips, TripBody("Plain", "2027-10-01", "2027-10-01"));
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var otherMember = await factory.CreateBearerClientAsync(plainEmail);
        using var notMine = await otherMember.PutAsJsonAsync($"{Trips}/{plain.Id()}", valid);
        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Submitted);
        using var notDraft = await member.PutAsJsonAsync(path, valid);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notDraft.StatusCode);
        Assert.True((await notDraft.ReadJsonAsync()).HasError("status"));
    }

    /// <summary>A draft trip is deleted with its items; the others stay.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsDeleted_OnlyWhileItIsADraft()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelDelete");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelDeleteForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        var trip = await member.CreateAsync(Trips, TripBody("Delete me", "2027-09-01", "2027-09-02"));
        var path = $"{Trips}/{trip.Id()}";
        using var leg = await member.PostAsJsonAsync($"{path}/legs", new { leg_type = "train", to_location = "Rome" });
        Assert.Equal(HttpStatusCode.Created, leg.StatusCode);
        using var rate = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "car", currency = "EUR", rate_per_km = 0.4m });
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);
        using var claim = await member.PostAsJsonAsync($"{path}/mileage-claims", new { travel_date = "2027-09-01", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 10 });
        Assert.Equal(HttpStatusCode.Created, claim.StatusCode);

        using var byReader = await reader.DeleteAsync(path);
        using var foreignDelete = await stranger.DeleteAsync(path);
        using var missing = await owner.DeleteAsync($"{Trips}/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var deleted = await member.DeleteAsync(path);
        using var gone = await member.GetAsync(path);
        using var again = await member.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, await factory.CountTripRowsAsync<TravelLeg>(trip.Id(), deleted: false));
        Assert.Equal(1, await factory.CountTripRowsAsync<TravelLeg>(trip.Id(), deleted: true));
        Assert.Equal(0, await factory.CountTripRowsAsync<TravelMileageClaim>(trip.Id(), deleted: false));
        Assert.Equal(1, await factory.CountTripRowsAsync<TravelMileageClaim>(trip.Id(), deleted: true));

        var approved = await member.CreateAsync(Trips, TripBody("Approved", "2027-10-01", "2027-10-02"));
        await factory.SetTripStatusAsync(approved.Id(), TravelTripStatuses.Approved);
        using var notDraft = await member.DeleteAsync($"{Trips}/{approved.Id()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notDraft.StatusCode);
        Assert.True((await notDraft.ReadJsonAsync()).HasError("status"));
    }

    /// <summary>A submitted trip is approved by a manager, never by its own employee, unless the employee owns the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsApproved_ByAnApprover()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelApprove");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelApproveForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, approverEmail) = await factory.AddMemberAsync(world.Tenant, "travel-approver", TenantRoles.Member, "travel.approve");
        using var approver = await factory.CreateBearerClientAsync(approverEmail);

        var memberTrip = await member.CreateAsync(Trips, TripBody("Member trip", "2027-09-01", "2027-09-02", budget: 400m, advance: 200m));
        var path = $"{Trips}/{memberTrip.Id()}";

        using var draft = await owner.PostAsync($"{path}/approve", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draft.StatusCode);
        Assert.True((await draft.ReadJsonAsync()).HasError("status"));

        await factory.SetTripStatusAsync(memberTrip.Id(), TravelTripStatuses.Submitted);
        using var own = await member.PostAsync($"{path}/approve", content: null);
        using var byReader = await reader.PostAsync($"{path}/approve", content: null);
        using var foreignTrip = await stranger.PostAsync($"{path}/approve", content: null);
        using var missing = await owner.PostAsync($"{Trips}/{Guid.NewGuid()}/approve", content: null);
        using var tooMuch = await owner.PostAsJsonAsync($"{path}/approve", new { advance_amount = 400.01m });
        using var negative = await owner.PostAsJsonAsync($"{path}/approve", new { advance_amount = -1 });
        using var text = await owner.PostAsJsonAsync($"{path}/approve", new { advance_amount = "lots" });
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("advance_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);

        using var approved = await owner.PostAsJsonAsync($"{path}/approve", new { advance_amount = 150m });
        var data = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.Equal(world.Owner.ToString(), data.GetProperty("approved_by").GetString());
        Assert.Equal(150m, data.GetProperty("advance_amount").AsDecimal());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        using var twice = await owner.PostAsync($"{path}/approve", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);

        var accountantTrip = await accountant.CreateAsync(Trips, TripBody("Accountant trip", "2027-11-01", "2027-11-02", budget: 100m, advance: 80m));
        await factory.SetTripStatusAsync(accountantTrip.Id(), TravelTripStatuses.Submitted);
        using var selfApproval = await accountant.PostAsync($"{Trips}/{accountantTrip.Id()}/approve", content: null);
        using var byOwner = await owner.PostAsync($"{Trips}/{accountantTrip.Id()}/approve", content: null);
        var kept = (await byOwner.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Forbidden, selfApproval.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal(80m, kept.GetProperty("advance_amount").AsDecimal());

        var ownerTrip = await owner.CreateAsync(Trips, TripBody("Owner trip", "2027-12-01", "2027-12-02"));
        await factory.SetTripStatusAsync(ownerTrip.Id(), TravelTripStatuses.Submitted);
        using var ownerSelf = await owner.PostAsync($"{Trips}/{ownerTrip.Id()}/approve", content: null);
        Assert.Equal(HttpStatusCode.OK, ownerSelf.StatusCode);

        var grantedTrip = await member.CreateAsync(Trips, TripBody("Granted", "2028-01-10", "2028-01-11"));
        await factory.SetTripStatusAsync(grantedTrip.Id(), TravelTripStatuses.Submitted);
        using var granted = await approver.PostAsync($"{Trips}/{grantedTrip.Id()}/approve", content: null);
        Assert.Equal(HttpStatusCode.OK, granted.StatusCode);
    }

    /// <summary>An approved trip is completed once it has started.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsCompleted_OnceItHasStarted()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelComplete");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelCompleteForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var other = await factory.CreateBearerClientAsync(plainEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        var future = await member.CreateAsync(Trips, TripBody("Future", "2099-01-01", "2099-01-02"));
        var past = await member.CreateAsync(Trips, TripBody("Past", "2024-01-01", "2024-01-02"));
        await factory.SetTripStatusAsync(future.Id(), TravelTripStatuses.Approved);
        await factory.SetTripStatusAsync(past.Id(), TravelTripStatuses.Approved);

        using var notStarted = await member.PostAsync($"{Trips}/{future.Id()}/complete", content: null);
        using var notMine = await other.PostAsync($"{Trips}/{past.Id()}/complete", content: null);
        using var foreignTrip = await stranger.PostAsync($"{Trips}/{past.Id()}/complete", content: null);
        using var missing = await member.PostAsync($"{Trips}/{Guid.NewGuid()}/complete", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notStarted.StatusCode);
        Assert.True((await notStarted.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var completed = await member.PostAsync($"{Trips}/{past.Id()}/complete", content: null);
        var data = (await completed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        Assert.Equal("completed", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("completed_at").ValueKind);

        using var twice = await owner.PostAsync($"{Trips}/{past.Id()}/complete", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        var draft = await member.CreateAsync(Trips, TripBody("Draft", "2024-02-01", "2024-02-02"));
        using var fromDraft = await member.PostAsync($"{Trips}/{draft.Id()}/complete", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, fromDraft.StatusCode);
    }

    /// <summary>The payment of the advance is recorded once, by finance, for an approved or completed trip that has an advance.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Advance_IsRecordedAsPaid_ByFinance()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelAdvance");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelAdvanceForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, financeEmail) = await factory.AddMemberAsync(world.Tenant, "travel-finance", TenantRoles.Member, "travel.reconcile");
        using var finance = await factory.CreateBearerClientAsync(financeEmail);

        var trip = await member.CreateAsync(Trips, TripBody("Advance", "2027-09-01", "2027-09-02", budget: 300m, advance: 120m));
        var path = $"{Trips}/{trip.Id()}/advance-paid";
        var body = new { paid_at = "2027-09-01" };

        using var draft = await owner.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draft.StatusCode);
        Assert.True((await draft.ReadJsonAsync()).HasError("status"));

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Approved);
        using var byMember = await member.PostAsJsonAsync(path, body);
        using var foreignTrip = await stranger.PostAsJsonAsync(path, body);
        using var missing = await owner.PostAsJsonAsync($"{Trips}/{Guid.NewGuid()}/advance-paid", body);
        using var noDay = await owner.PostAsJsonAsync(path, new { });
        using var badDay = await owner.PostAsJsonAsync(path, new { paid_at = "01/09/2027" });
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDay.StatusCode);
        Assert.True((await noDay.ReadJsonAsync()).HasError("paid_at"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDay.StatusCode);

        using var paid = await owner.PostAsJsonAsync(path, body);
        var data = (await paid.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        Assert.Equal("2027-09-01", data.GetProperty("advance_paid_at").GetString());
        using var again = await finance.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("paid_at"));

        var none = await member.CreateAsync(Trips, TripBody("No advance", "2027-10-01", "2027-10-02"));
        await factory.SetTripStatusAsync(none.Id(), TravelTripStatuses.Completed);
        using var noAdvance = await finance.PostAsJsonAsync($"{Trips}/{none.Id()}/advance-paid", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAdvance.StatusCode);
        Assert.True((await noAdvance.ReadJsonAsync()).HasError("advance_amount"));

        var completed = await member.CreateAsync(Trips, TripBody("Completed", "2027-11-01", "2027-11-02", budget: 90m, advance: 90m));
        await factory.SetTripStatusAsync(completed.Id(), TravelTripStatuses.Completed);
        using var late = await finance.PostAsJsonAsync($"{Trips}/{completed.Id()}/advance-paid", body);
        Assert.Equal(HttpStatusCode.OK, late.StatusCode);
    }
}

// <copyright file="TravelTripWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Travel;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.TravelTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The submission, decision, reconciliation and report of a business trip over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TravelTripWorkflowTests(TravelTripExpensesTests.ExpensesFactory factory) : IClassFixture<TravelTripExpensesTests.ExpensesFactory>
{
    /// <summary>A draft trip is submitted once, never over another active trip of the employee, and withdrawn while it waits.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsSubmittedAndWithdrawn()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelSubmit");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelSubmitForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var plain = await factory.CreateBearerClientAsync(plainEmail);

        var trip = await member.CreateAsync(Trips, TripBody("Submit", "2027-09-01", "2027-09-05", budget: 500m, advance: 100m));
        var overlapping = await member.CreateAsync(Trips, TripBody("Overlap", "2027-09-05", "2027-09-07"));
        var path = $"{Trips}/{trip.Id()}";

        using var withdrawDraft = await member.PostAsync($"{path}/withdraw", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withdrawDraft.StatusCode);
        Assert.True((await withdrawDraft.ReadJsonAsync()).HasError("status"));

        using var byReader = await reader.PostAsync($"{path}/submit", content: null);
        using var notYours = await plain.PostAsync($"{path}/submit", content: null);
        using var foreignTrip = await stranger.PostAsync($"{path}/submit", content: null);
        using var missing = await member.PostAsync($"{Trips}/{Guid.NewGuid()}/submit", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notYours.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        await factory.SetTripAdvanceAsync(trip.Id(), 600m);
        using var tooMuch = await member.PostAsync($"{path}/submit", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("advance_amount"));
        await factory.SetTripAdvanceAsync(trip.Id(), 100m);

        using var submitted = await member.PostAsync($"{path}/submit", content: null);
        var data = (await submitted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal("submitted", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("submitted_at").ValueKind);
        using var twice = await member.PostAsync($"{path}/submit", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.True((await twice.ReadJsonAsync()).HasError("status"));

        using var overlap = await member.PostAsync($"{Trips}/{overlapping.Id()}/submit", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlap.StatusCode);
        Assert.True((await overlap.ReadJsonAsync()).HasError("start_date"));

        using var notWithdrawable = await plain.PostAsync($"{path}/withdraw", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, notWithdrawable.StatusCode);
        using var withdrawn = await member.PostAsync($"{path}/withdraw", content: null);
        var back = (await withdrawn.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, withdrawn.StatusCode);
        Assert.Equal("draft", back.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, back.GetProperty("submitted_at").ValueKind);

        using var free = await member.PostAsync($"{Trips}/{overlapping.Id()}/submit", content: null);
        Assert.Equal(HttpStatusCode.OK, free.StatusCode);
        using var byManager = await owner.PostAsync($"{path}/submit", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, byManager.StatusCode);
    }

    /// <summary>An approver rejects a submitted trip with a reason and the employee reopens it as a draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsRejectedAndReopened()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelReject");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelRejectForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var plain = await factory.CreateBearerClientAsync(plainEmail);

        var trip = await member.CreateAsync(Trips, TripBody("Reject", "2027-09-01", "2027-09-02"));
        var path = $"{Trips}/{trip.Id()}";
        var body = new { reason = "  Not budgeted  " };

        using var draft = await owner.PostAsJsonAsync($"{path}/reject", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draft.StatusCode);
        Assert.True((await draft.ReadJsonAsync()).HasError("status"));

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Submitted);
        using var empty = await owner.PostAsJsonAsync($"{path}/reject", new { });
        using var blank = await owner.PostAsJsonAsync($"{path}/reject", new { reason = "  " });
        using var tooLong = await owner.PostAsJsonAsync($"{path}/reject", new { reason = new string('r', 2001) });
        using var wrongType = await owner.PostAsJsonAsync($"{path}/reject", new { reason = 12 });
        using var byOwnerEmployee = await member.PostAsJsonAsync($"{path}/reject", body);
        using var byReader = await reader.PostAsJsonAsync($"{path}/reject", body);
        using var byPlain = await plain.PostAsJsonAsync($"{path}/reject", body);
        using var foreignTrip = await stranger.PostAsJsonAsync($"{path}/reject", body);
        using var missing = await owner.PostAsJsonAsync($"{Trips}/{Guid.NewGuid()}/reject", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byOwnerEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byPlain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var own = await accountant.CreateAsync(Trips, TripBody("Own", "2027-11-01", "2027-11-02"));
        await factory.SetTripStatusAsync(own.Id(), TravelTripStatuses.Submitted);
        using var selfRejection = await accountant.PostAsJsonAsync($"{Trips}/{own.Id()}/reject", body);
        Assert.Equal(HttpStatusCode.Forbidden, selfRejection.StatusCode);

        using var rejected = await accountant.PostAsJsonAsync($"{path}/reject", body);
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal("Not budgeted", data.GetProperty("rejection_reason").GetString());
        Assert.Equal((await factory.TravelUserIdAsync(world.DeniedLedgerEmail)).ToString(), data.GetProperty("rejected_by").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("rejected_at").ValueKind);
        using var twice = await owner.PostAsJsonAsync($"{path}/reject", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);

        using var reopenForeignTrip = await member.PostAsync($"{Trips}/{own.Id()}/reopen", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, reopenForeignTrip.StatusCode);
        using var notYours = await plain.PostAsync($"{path}/reopen", content: null);
        using var foreignReopen = await stranger.PostAsync($"{path}/reopen", content: null);
        using var missingReopen = await member.PostAsync($"{Trips}/{Guid.NewGuid()}/reopen", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, notYours.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignReopen.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingReopen.StatusCode);

        using var reopened = await member.PostAsync($"{path}/reopen", content: null);
        var back = (await reopened.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        Assert.Equal("draft", back.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, back.GetProperty("rejection_reason").ValueKind);
        Assert.Equal(JsonValueKind.Null, back.GetProperty("rejected_by").ValueKind);
        Assert.Equal(JsonValueKind.Null, back.GetProperty("rejected_at").ValueKind);
        using var reopenedTwice = await member.PostAsync($"{path}/reopen", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reopenedTwice.StatusCode);
        Assert.True((await reopenedTwice.ReadJsonAsync()).HasError("status"));
    }

    /// <summary>A completed trip is reconciled by finance: per diem, mileage and approved expenses against the advance paid, with the figures frozen.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsReconciled_AgainstTheAdvance()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelReconcile");
        var foreign = await factory.SeedPurchasesWorldAsync("TravelReconcileForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var plain = await factory.CreateBearerClientAsync(plainEmail);
        var (_, financeEmail) = await factory.AddMemberAsync(world.Tenant, "travel-finance", TenantRoles.Member, "travel.reconcile");
        using var finance = await factory.CreateBearerClientAsync(financeEmail);
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        using var perDiemRate = await owner.PostAsJsonAsync("/api/v1/travel/rates/per-diem", new { jurisdiction = "IT", year = 2027, scope = "domestic", currency = "EUR", daily_amount = 100m });
        using var mileageRate = await owner.PostAsJsonAsync(MileageRates, new { jurisdiction = "IT", year = 2027, vehicle_type = "car", currency = "EUR", rate_per_km = 0.4m });
        Assert.Equal(HttpStatusCode.Created, perDiemRate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, mileageRate.StatusCode);

        var trip = await member.CreateAsync(Trips, new { purpose = "Reconcile", destination_city = "Milan", destination_country = "IT", start_date = "2027-09-01", end_date = "2027-09-03", departure_time = "08:00", return_time = "20:00", rate_jurisdiction = "IT", estimated_budget = 500m, advance_amount = 100m });
        var path = $"{Trips}/{trip.Id()}";
        using var flight = await member.PostAsJsonAsync($"{path}/legs", new { leg_type = "flight", to_location = "Milan", booked_cost = 120m });
        using var hotel = await member.PostAsJsonAsync($"{path}/legs", new { leg_type = "hotel", to_location = "Milan", departs_at = "2027-09-01T15:00:00Z", arrives_at = "2027-09-03T10:00:00Z", booked_cost = 80m });
        using var cancelled = await member.PostAsJsonAsync($"{path}/legs", new { leg_type = "train", to_location = "Milan", booked_cost = 50m, booking_status = "cancelled" });
        using var claim = await member.PostAsJsonAsync($"{path}/mileage-claims", new { travel_date = "2027-09-02", from_location = "A", to_location = "B", vehicle_type = "car", distance_km = 10m });
        Assert.Equal(HttpStatusCode.Created, flight.StatusCode);
        Assert.Equal(HttpStatusCode.Created, hotel.StatusCode);
        Assert.Equal(HttpStatusCode.Created, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.Created, claim.StatusCode);

        var approvedExpense = Guid.NewGuid();
        _ = factory.Expenses.Add(Expense(approvedExpense, memberId, "EXP-OK", "approved", 30m, reimbursable: true));
        using var linked = await member.PostAsJsonAsync($"{path}/expenses", new { expense_id = approvedExpense });
        Assert.Equal(HttpStatusCode.Created, linked.StatusCode);
        var pendingExpense = Guid.NewGuid();
        _ = factory.Expenses.Add(Expense(pendingExpense, memberId, "EXP-WAIT", "approved", 12m, reimbursable: true));
        using var linkedPending = await member.PostAsJsonAsync($"{path}/expenses", new { expense_id = pendingExpense });
        Assert.Equal(HttpStatusCode.Created, linkedPending.StatusCode);
        _ = factory.Expenses.Add(Expense(pendingExpense, memberId, "EXP-WAIT", "submitted", 12m, reimbursable: true));

        using var draft = await owner.PostAsync($"{path}/reconcile", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draft.StatusCode);
        Assert.True((await draft.ReadJsonAsync()).HasError("status"));

        await factory.SetTripStatusAsync(trip.Id(), TravelTripStatuses.Completed);
        using var paid = await owner.PostAsJsonAsync($"{path}/advance-paid", new { paid_at = "2027-09-01" });
        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);

        using var byMember = await member.PostAsync($"{path}/reconcile", content: null);
        using var byReader = await reader.PostAsync($"{path}/reconcile", content: null);
        using var byPlain = await plain.PostAsync($"{path}/reconcile", content: null);
        using var foreignTrip = await stranger.PostAsync($"{path}/reconcile", content: null);
        using var missing = await owner.PostAsync($"{Trips}/{Guid.NewGuid()}/reconcile", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byPlain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTrip.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var live = await member.GetAsync($"{path}/reconciliation");
        var summary = (await live.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(1, summary.GetProperty("pending_expenses").GetInt32());
        Assert.Equal(0, summary.GetProperty("rejected_expenses").GetInt32());
        Assert.Equal(30m, summary.GetProperty("expenses_total").AsDecimal());
        Assert.Equal(0m, summary.GetProperty("per_diem_total").AsDecimal());
        Assert.Equal(4m, summary.GetProperty("mileage_total").AsDecimal());
        Assert.Equal(2, summary.GetProperty("expenses").GetArrayLength());

        using var blocked = await finance.PostAsync($"{path}/reconcile", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.True((await blocked.ReadJsonAsync()).HasError("expenses"));

        _ = factory.Expenses.Add(Expense(pendingExpense, memberId, "EXP-WAIT", "rejected", 12m, reimbursable: true));
        using var reconciled = await finance.PostAsync($"{path}/reconcile", content: null);
        var data = (await reconciled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, reconciled.StatusCode);
        Assert.Equal("reconciled", data.GetProperty("status").GetString());
        Assert.Equal(300m, data.GetProperty("reconciled_per_diem_total").AsDecimal());
        Assert.Equal(4m, data.GetProperty("reconciled_mileage_total").AsDecimal());
        Assert.Equal(30m, data.GetProperty("reconciled_expenses_total").AsDecimal());
        Assert.Equal(100m, data.GetProperty("reconciled_advance_total").AsDecimal());
        Assert.Equal(234m, data.GetProperty("reconciled_balance").AsDecimal());
        Assert.Equal("owed_to_employee", data.GetProperty("reconciled_direction").GetString());
        Assert.Equal((await factory.TravelUserIdAsync(financeEmail)).ToString(), data.GetProperty("reconciled_by").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reconciled_at").ValueKind);
        using var twice = await owner.PostAsync($"{path}/reconcile", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);

        using var shown = await member.GetAsync(path);
        Assert.Equal(3, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("per_diem_days").GetArrayLength());

        using var report = await member.GetAsync($"{path}/report");
        var body = (await report.ReadJsonAsync()).GetProperty("data");
        var budget = body.GetProperty("budget");
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.True(body.GetProperty("frozen").GetBoolean());
        Assert.Equal("reconciled", body.GetProperty("trip").GetProperty("status").GetString());
        Assert.Equal(500m, budget.GetProperty("estimated").AsDecimal());
        Assert.Equal(200m, budget.GetProperty("booked_itinerary").AsDecimal());
        Assert.Equal(120m, budget.GetProperty("booked_by_type").GetProperty("flight").AsDecimal());
        Assert.Equal(80m, budget.GetProperty("booked_by_type").GetProperty("hotel").AsDecimal());
        Assert.False(budget.GetProperty("booked_by_type").TryGetProperty("train", out _));
        Assert.Equal(334m, budget.GetProperty("actual").AsDecimal());
        Assert.Equal(-166m, budget.GetProperty("variance").AsDecimal());
        Assert.Equal(66.8m, budget.GetProperty("utilization_percent").AsDecimal());
        Assert.True(budget.GetProperty("within_budget").GetBoolean());
        Assert.Equal(234m, body.GetProperty("reconciliation").GetProperty("balance").AsDecimal());
        Assert.Equal(1, body.GetProperty("reconciliation").GetProperty("rejected_expenses").GetInt32());
    }

    /// <summary>A trip without rates or expenses settles the advance back, a settled trip is flagged and the live report is not frozen.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Trip_IsReconciled_WithoutRatesAndWithoutAdvance()
    {
        var world = await factory.SeedPurchasesWorldAsync("TravelReconcileEdge");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (_, plainEmail) = await factory.AddMemberAsync(world.Tenant, "travel-plain", TenantRoles.Member);
        using var plain = await factory.CreateBearerClientAsync(plainEmail);

        var owed = await member.CreateAsync(Trips, TripBody("Owed back", "2027-09-01", "2027-09-02", jurisdiction: "CH", budget: 100m, advance: 50m));
        await factory.SetTripStatusAsync(owed.Id(), TravelTripStatuses.Completed);
        using var paid = await owner.PostAsJsonAsync($"{Trips}/{owed.Id()}/advance-paid", new { paid_at = "2027-09-01" });
        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        using var reconciled = await owner.PostAsync($"{Trips}/{owed.Id()}/reconcile", content: null);
        var data = (await reconciled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, reconciled.StatusCode);
        Assert.Equal(-50m, data.GetProperty("reconciled_balance").AsDecimal());
        Assert.Equal("owed_by_employee", data.GetProperty("reconciled_direction").GetString());
        Assert.Equal(0m, data.GetProperty("reconciled_per_diem_total").AsDecimal());
        using var days = await member.GetAsync($"{Trips}/{owed.Id()}/per-diem");
        Assert.Empty((await days.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var frozen = await member.GetAsync($"{Trips}/{owed.Id()}/report");
        var frozenReconciliation = (await frozen.ReadJsonAsync()).GetProperty("data").GetProperty("reconciliation");
        Assert.Equal(50m, frozenReconciliation.GetProperty("balance_amount").AsDecimal());
        Assert.Equal("owed_by_employee", frozenReconciliation.GetProperty("direction").GetString());

        var settled = await member.CreateAsync(Trips, TripBody("Settled", "2027-10-01", "2027-10-02", jurisdiction: "CH"));
        await factory.SetTripStatusAsync(settled.Id(), TravelTripStatuses.Completed);
        using var settledResult = await owner.PostAsync($"{Trips}/{settled.Id()}/reconcile", content: null);
        var settledData = (await settledResult.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0m, settledData.GetProperty("reconciled_balance").AsDecimal());
        Assert.Equal("settled", settledData.GetProperty("reconciled_direction").GetString());

        var live = await member.CreateAsync(Trips, TripBody("Live", "2027-11-01", "2027-11-02", jurisdiction: "CH"));
        using var liveReport = await member.GetAsync($"{Trips}/{live.Id()}/report");
        var liveBody = (await liveReport.ReadJsonAsync()).GetProperty("data");
        Assert.False(liveBody.GetProperty("frozen").GetBoolean());
        Assert.Equal(JsonValueKind.Null, liveBody.GetProperty("budget").GetProperty("utilization_percent").ValueKind);
        Assert.True(liveBody.GetProperty("budget").GetProperty("within_budget").GetBoolean());
        Assert.Equal("settled", liveBody.GetProperty("reconciliation").GetProperty("direction").GetString());

        var failing = await member.CreateAsync(Trips, TripBody("No Swiss rate for later year", "2027-12-01", "2027-12-02"));
        using var perDiemRate = await owner.PostAsJsonAsync("/api/v1/travel/rates/per-diem", new { jurisdiction = "IT", year = 2027, scope = "domestic", currency = "CHF", daily_amount = 10m });
        Assert.Equal(HttpStatusCode.Created, perDiemRate.StatusCode);
        await factory.SetTripStatusAsync(failing.Id(), TravelTripStatuses.Completed);
        using var currency = await owner.PostAsync($"{Trips}/{failing.Id()}/reconcile", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, currency.StatusCode);
        Assert.True((await currency.ReadJsonAsync()).HasError("currency"));
        using var untouched = await member.GetAsync($"{Trips}/{failing.Id()}");
        Assert.Equal("completed", (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());

        using var readerReport = await reader.GetAsync($"{Trips}/{live.Id()}/report");
        using var plainReport = await plain.GetAsync($"{Trips}/{live.Id()}/report");
        using var plainReconciliation = await plain.GetAsync($"{Trips}/{live.Id()}/reconciliation");
        using var missingReport = await member.GetAsync($"{Trips}/{Guid.NewGuid()}/report");
        using var missingReconciliation = await member.GetAsync($"{Trips}/{Guid.NewGuid()}/reconciliation");
        Assert.Equal(HttpStatusCode.Forbidden, readerReport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, plainReport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, plainReconciliation.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingReport.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingReconciliation.StatusCode);
    }

    private static TravelExpenseInfo Expense(Guid id, Guid userId, string number, string status, decimal amount, bool reimbursable) =>
        new(id, userId, number, new DateOnly(2027, 9, 2), "Merchant", amount, "EUR", status, reimbursable);
}

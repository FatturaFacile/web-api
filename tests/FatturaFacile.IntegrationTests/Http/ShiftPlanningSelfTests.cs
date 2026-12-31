// <copyright file="ShiftPlanningSelfTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ShiftPlanning;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ShiftPlanningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The self-service of shift planning over HTTP: own shifts, open shifts, claims, swaps and the team calendar.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ShiftPlanningSelfTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Window = "from=2098-03-01&to=2098-03-31";

    /// <summary>The employee sees the published and locked shifts in the window, with the tags and without the cost.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MyShifts_ListsPublishedShifts_WithoutTheCost()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfShifts");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var first = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var second = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Ada);
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, seed.Ada);
        var locked = await factory.AddShiftAsync(seed, seed.Locked, seed.Early, LockedMonday, seed.Ada);
        var other = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Bob);
        var past = await factory.AddShiftAsync(seed, seed.Past, seed.Early, PastMonday, seed.Ada);

        using var mine = await owner.GetAtAsync($"{My}/shifts?{Window}");
        var rows = (await mine.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        Assert.Equal([first.ToString(), second.ToString(), locked.ToString()], [.. rows.Select(r => r.Id())]);
        var row = rows[0];
        Assert.False(row.TryGetProperty("estimated_labor_cost", out _));
        Assert.False(row.TryGetProperty("claim_warnings", out _));
        Assert.False(row.GetProperty("is_open").GetBoolean());
        Assert.Equal("EARLY", row.GetProperty("template").GetProperty("code").GetString());
        Assert.Equal("night", row.GetProperty("surcharge_breakdown").GetProperty("tags")[0].GetString());
        Assert.Equal(1, row.GetProperty("compliance_warnings").GetArrayLength());
        Assert.False(row.GetProperty("has_blocking_issue").GetBoolean());

        using var old = await owner.GetAtAsync($"{My}/shifts?from=2020-01-01&to=2020-01-31");
        Assert.Equal([past.ToString()], [.. (await old.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.Id())]);
        using var none = await owner.GetAtAsync($"{My}/shifts");
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        using var bobs = await member.GetAtAsync($"{My}/shifts?{Window}");
        Assert.Equal([other.ToString()], [.. (await bobs.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.Id())]);
        using var reversed = await owner.GetAtAsync($"{My}/shifts?to=2020-12-31");
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        using var noEmployee = await reader.GetAtAsync($"{My}/shifts");
        Assert.Equal(HttpStatusCode.Forbidden, noEmployee.StatusCode);
    }

    /// <summary>The query string of every list is validated, and a caller without an employee record is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lists_ValidateTheQuery_AndNeedAnEmployeeRecord()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfQuery");
        _ = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { "open-shifts", "shifts", "team-shifts", "swaps" })
        {
            using var badDate = await owner.GetAtAsync($"{My}/{path}?from=03-01-2098&to=nope");
            using var reversed = await owner.GetAtAsync($"{My}/{path}?from=2098-03-10&to=2098-03-01");
            using var badStatus = await owner.GetAtAsync($"{My}/{path}?status=weird&group_by=team&period_type=daily");
            using var denied = await reader.GetAtAsync($"{My}/{path}");
            var dates = await badDate.ReadJsonAsync();
            Assert.True(dates.HasError("from"), path);
            Assert.True(dates.HasError("to"), path);
            Assert.True((await reversed.ReadJsonAsync()).HasError("to"), path);
            var statuses = await badStatus.ReadJsonAsync();
            Assert.True(statuses.HasError("status"), path);
            Assert.True(statuses.HasError("group_by"), path);
            Assert.True(statuses.HasError("period_type"), path);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        }

        using var peers = await reader.GetAtAsync($"{My}/shifts/{Guid.NewGuid()}/eligible-peers");
        using var claim = await reader.PostAtAsync($"{My}/open-shifts/{Guid.NewGuid()}/claim");
        Assert.Equal(HttpStatusCode.Forbidden, peers.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, claim.StatusCode);
    }

    /// <summary>Only the open shifts of published rosters that pass the rules are offered, with the warnings and the cost of claiming them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OpenShifts_AreFilteredByTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfOpen");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var first = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, null);
        var second = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), null);
        var skilled = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(2), null, seed.Cook);
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, null);
        _ = await factory.AddShiftAsync(seed, seed.Locked, seed.Early, LockedMonday, null);
        _ = await factory.AddShiftAsync(seed, seed.Past, seed.Early, PastMonday, null);
        _ = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(3), seed.Bob);
        await factory.AddLeaveAsync(seed, seed.Ada, PublishedMonday, PublishedMonday, LeaveRequestStatuses.Pending);
        await factory.AddLeaveAsync(seed, seed.Ada, PublishedMonday.AddDays(1), PublishedMonday.AddDays(1), LeaveRequestStatuses.Approved);
        const string wide = "from=2020-01-01&to=2098-12-31";

        using var adas = await owner.GetAtAsync($"{My}/open-shifts?{wide}");
        var rows = (await adas.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([first.ToString()], [.. rows.Select(r => r.Id())]);
        Assert.Equal(150m, rows[0].GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal("LEAVE.PENDING_CONFLICT", rows[0].GetProperty("claim_warnings")[0].GetProperty("rule_code").GetString());
        Assert.True(rows[0].GetProperty("is_open").GetBoolean());

        using var bobs = await member.GetAtAsync($"{My}/open-shifts?{wide}");
        var bobRows = (await bobs.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([first.ToString(), second.ToString(), skilled.ToString()], [.. bobRows.Select(r => r.Id())]);
        Assert.Equal(0, bobRows[0].GetProperty("claim_warnings").GetArrayLength());
    }

    /// <summary>Claiming an open shift assigns it; taken, blocked, unpublished and started shifts are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Claim_AssignsTheShift_OrRefusesIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfClaim");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var first = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, null);
        var onLeave = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), null);
        var skilled = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(2), null, seed.Cook);
        var clash = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, null);
        var draft = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, null);
        var locked = await factory.AddShiftAsync(seed, seed.Locked, seed.Early, LockedMonday, null);
        var started = await factory.AddShiftAsync(seed, seed.Past, seed.Early, PastMonday, null);
        await factory.AddLeaveAsync(seed, seed.Ada, PublishedMonday.AddDays(1), PublishedMonday.AddDays(1), LeaveRequestStatuses.Approved);

        using var claimed = await owner.PostAtAsync($"{My}/open-shifts/{first}/claim");
        var data = (await claimed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, claimed.StatusCode);
        Assert.Equal(seed.Ada.ToString(), data.GetProperty("assignment").GetProperty("employee_id").GetString());
        Assert.False(data.GetProperty("assignment").GetProperty("is_open").GetBoolean());
        Assert.Equal(150m, data.GetProperty("assignment").GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal(seed.Ada, (await factory.ReadShiftAsync(first)).EmployeeId);

        using var taken = await member.PostAtAsync($"{My}/open-shifts/{first}/claim");
        using var leave = await owner.PostAtAsync($"{My}/open-shifts/{onLeave}/claim");
        using var noSkill = await owner.PostAtAsync($"{My}/open-shifts/{skilled}/claim");
        using var overlap = await owner.PostAtAsync($"{My}/open-shifts/{clash}/claim");
        using var inDraft = await owner.PostAtAsync($"{My}/open-shifts/{draft}/claim");
        using var inLocked = await owner.PostAtAsync($"{My}/open-shifts/{locked}/claim");
        using var begun = await owner.PostAtAsync($"{My}/open-shifts/{started}/claim");
        using var unknown = await owner.PostAtAsync($"{My}/open-shifts/{Guid.NewGuid()}/claim");
        Assert.Equal(HttpStatusCode.Conflict, taken.StatusCode);
        Assert.Equal(["LEAVE.APPROVED_CONFLICT"], Rules(await leave.ReadJsonAsync()));
        Assert.Equal(["SKILL.MISSING"], Rules(await noSkill.ReadJsonAsync()));
        Assert.Contains("SCHEDULE.OVERLAP", Rules(await overlap.ReadJsonAsync()));
        Assert.Equal("roster_claim_needs_published", (await inDraft.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("roster_claim_needs_published", (await inLocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("roster_shift_started", (await begun.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Null((await factory.ReadShiftAsync(onLeave)).EmployeeId);

        using var bobClaims = await member.PostAtAsync($"{My}/open-shifts/{skilled}/claim");
        Assert.Equal(HttpStatusCode.OK, bobClaims.StatusCode);
        Assert.Equal(seed.Bob, (await factory.ReadShiftAsync(skilled)).EmployeeId);
    }

    /// <summary>The colleagues who can take a shift are listed with their warnings and upcoming shifts, those who cannot are left out.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EligiblePeers_AreListed_WithTheirShifts()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfPeers");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var first = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var second = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(2), seed.Ada);
        var skilled = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(3), seed.Ada, seed.Cook);
        var draft = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, seed.Ada);
        // The shifts of a colleague are listed for the two months ahead
        var soon = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(7);
        var soonWeek = await factory.AddPublishedWeekAsync(seed, soon);
        var bobsLate = await factory.AddShiftAsync(seed, soonWeek, seed.Late, soon.AddDays(1), seed.Bob);
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday.AddDays(1), seed.Bob);

        // Bob closes on the Tuesday: an early shift the next morning leaves him the reduced daily rest
        _ = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Bob);
        _ = await factory.AddShiftAsync(seed, seed.Locked, seed.Early, LockedMonday, seed.Bob);
        await factory.AddLeaveAsync(seed, seed.Bob, PublishedMonday, PublishedMonday, LeaveRequestStatuses.Pending);
        await factory.AddLeaveAsync(seed, seed.Cleo, PublishedMonday.AddDays(2), PublishedMonday.AddDays(2), LeaveRequestStatuses.Approved);

        using var all = await owner.GetAtAsync($"{My}/shifts/{first}/eligible-peers");
        var peers = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal([seed.Cleo.ToString(), seed.Bob.ToString()], [.. peers.Select(p => p.GetProperty("employee_id").GetString()!)]);
        Assert.Equal("Cleo Bianchi", peers[0].GetProperty("name").GetString());
        Assert.Equal(0, peers[0].GetProperty("warnings").GetArrayLength());
        Assert.Equal(0, peers[0].GetProperty("shifts").GetArrayLength());
        Assert.Equal("LEAVE.PENDING_CONFLICT", peers[1].GetProperty("warnings")[0].GetProperty("rule_code").GetString());
        var bobShift = Assert.Single(peers[1].GetProperty("shifts").EnumerateArray());
        Assert.Equal(bobsLate.ToString(), bobShift.Id());
        Assert.Equal("LATE", bobShift.GetProperty("template_code").GetString());

        using var withoutCleo = await owner.GetAtAsync($"{My}/shifts/{second}/eligible-peers");
        var remaining = (await withoutCleo.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([seed.Bob.ToString()], [.. remaining.Select(p => p.GetProperty("employee_id").GetString()!)]);
        Assert.Equal("CH.DAILY_REST_REDUCED", remaining[0].GetProperty("warnings")[0].GetProperty("rule_code").GetString());

        using var bySkill = await owner.GetAtAsync($"{My}/shifts/{skilled}/eligible-peers");
        Assert.Equal([seed.Bob.ToString()], [.. (await bySkill.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("employee_id").GetString()!)]);

        using var notYours = await member.GetAtAsync($"{My}/shifts/{first}/eligible-peers");
        using var unknown = await owner.GetAtAsync($"{My}/shifts/{Guid.NewGuid()}/eligible-peers");
        using var unpublished = await owner.GetAtAsync($"{My}/shifts/{draft}/eligible-peers");
        Assert.Equal(HttpStatusCode.Forbidden, notYours.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("roster_swap_needs_published", (await unpublished.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>A swap request is validated against the shifts and the colleagues it names.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Swaps_RequestIsValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfSwapRequest");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var mine = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var bobs = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Bob);
        var draft = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, seed.Ada);
        var past = await factory.AddShiftAsync(seed, seed.Past, seed.Early, PastMonday, seed.Ada);
        var bobsPast = await factory.AddShiftAsync(seed, seed.Past, seed.Late, PastMonday, seed.Bob);
        var path = $"{My}/swaps";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var wrongTypes = await owner.PostAsJsonAsync(path, new { shift_assignment_id = "x", target_peer_employee_id = 5, target_shift_assignment_id = false });
        using var unknownShift = await owner.PostAsJsonAsync(path, new { shift_assignment_id = Guid.NewGuid() });
        using var unknownPeer = await owner.PostAsJsonAsync(path, new { shift_assignment_id = mine, target_peer_employee_id = Guid.NewGuid() });
        using var unknownTarget = await owner.PostAsJsonAsync(path, new { shift_assignment_id = mine, target_shift_assignment_id = Guid.NewGuid() });
        using var notYours = await owner.PostAsJsonAsync(path, new { shift_assignment_id = bobs });
        using var inDraft = await owner.PostAsJsonAsync(path, new { shift_assignment_id = draft });
        using var begun = await owner.PostAsJsonAsync(path, new { shift_assignment_id = past });
        using var withSelf = await owner.PostAsJsonAsync(path, new { shift_assignment_id = mine, target_peer_employee_id = seed.Ada });
        using var noPeer = await owner.PostAsJsonAsync(path, new { shift_assignment_id = mine, target_shift_assignment_id = bobs });
        using var wrongOwner = await owner.PostAsJsonAsync(path, new { shift_assignment_id = mine, target_peer_employee_id = seed.Cleo, target_shift_assignment_id = bobs });
        using var counterStarted = await owner.PostAsJsonAsync(path, new { shift_assignment_id = mine, target_peer_employee_id = seed.Bob, target_shift_assignment_id = bobsPast });
        using var byBob = await member.PostAsJsonAsync(path, new { shift_assignment_id = mine });

        Assert.True((await empty.ReadJsonAsync()).HasError("shift_assignment_id"));
        var types = await wrongTypes.ReadJsonAsync();
        Assert.True(types.HasError("shift_assignment_id"));
        Assert.True(types.HasError("target_peer_employee_id"));
        Assert.True(types.HasError("target_shift_assignment_id"));
        Assert.True((await unknownShift.ReadJsonAsync()).HasError("shift_assignment_id"));
        Assert.True((await unknownPeer.ReadJsonAsync()).HasError("target_peer_employee_id"));
        Assert.True((await unknownTarget.ReadJsonAsync()).HasError("target_shift_assignment_id"));
        Assert.Equal(HttpStatusCode.Forbidden, notYours.StatusCode);
        Assert.Equal("roster_swap_needs_published", (await inDraft.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("roster_shift_started", (await begun.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("roster_swap_with_self", (await withSelf.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("roster_counter_shift_not_peers", (await noPeer.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("roster_counter_shift_not_peers", (await wrongOwner.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("roster_shift_started", (await counterStarted.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, byBob.StatusCode);
    }

    /// <summary>A swap is requested, listed, accepted or declined by the colleague, and checked again when it is accepted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Swaps_AreRequested_Listed_AndAnswered()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfSwaps");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var broadcastShift = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var directShift = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(2), seed.Ada);
        var bobsCounter = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Bob);
        var declinedShift = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(4), seed.Ada);
        var clashShift = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(5), seed.Ada);
        _ = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(5), seed.Bob);
        var path = $"{My}/swaps";

        using var broadcast = await owner.PostAsJsonAsync(path, new { shift_assignment_id = broadcastShift });
        var broadcastData = (await broadcast.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, broadcast.StatusCode);
        Assert.True(broadcastData.GetProperty("is_broadcast").GetBoolean());
        Assert.Equal("pending_peer_acceptance", broadcastData.GetProperty("status").GetString());
        Assert.Equal(seed.Ada.ToString(), broadcastData.GetProperty("requester_employee_id").GetString());
        Assert.Equal(broadcastShift.ToString(), broadcastData.GetProperty("assignment").Id());
        Assert.False(broadcastData.GetProperty("assignment").TryGetProperty("estimated_labor_cost", out _));
        Assert.Equal(JsonValueKind.Null, broadcastData.GetProperty("target_assignment").ValueKind);
        using var again = await owner.PostAsJsonAsync(path, new { shift_assignment_id = broadcastShift, target_peer_employee_id = seed.Bob });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var direct = await owner.PostAsJsonAsync(path, new { shift_assignment_id = directShift, target_peer_employee_id = seed.Bob, target_shift_assignment_id = bobsCounter });
        var directData = (await direct.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, direct.StatusCode);
        Assert.False(directData.GetProperty("is_broadcast").GetBoolean());
        Assert.Equal(bobsCounter.ToString(), directData.GetProperty("target_assignment").Id());
        var declined = (await (await owner.PostAsJsonAsync(path, new { shift_assignment_id = declinedShift, target_peer_employee_id = seed.Bob })).ReadJsonAsync()).GetProperty("data").Id();
        var clashing = (await (await owner.PostAsJsonAsync(path, new { shift_assignment_id = clashShift })).ReadJsonAsync()).GetProperty("data").Id();

        using var adas = await owner.GetAtAsync(path);
        using var bobs = await member.GetAtAsync(path);
        using var pending = await member.GetAtAsync($"{path}?status=pending_peer_acceptance");
        using var none = await member.GetAtAsync($"{path}?status=approved");
        using var denied = await reader.GetAtAsync(path);
        Assert.Equal(4, (await adas.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(4, (await bobs.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(4, (await pending.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        var broadcastId = broadcastData.Id();
        var directId = directData.Id();
        using var noDecision = await member.PostAsJsonAsync($"{path}/{directId}/respond", new { });
        using var badDecision = await member.PostAsJsonAsync($"{path}/{directId}/respond", new { decision = "maybe" });
        using var unknown = await member.PostAsJsonAsync($"{path}/{Guid.NewGuid()}/respond", new { decision = "approve" });
        using var ownRequest = await owner.PostAsJsonAsync($"{path}/{broadcastId}/respond", new { decision = "approve" });
        Assert.True((await noDecision.ReadJsonAsync()).HasError("decision"));
        Assert.True((await badDecision.ReadJsonAsync()).HasError("decision"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ownRequest.StatusCode);

        using var declineBroadcast = await member.PostAsJsonAsync($"{path}/{broadcastId}/respond", new { decision = "reject" });
        Assert.Equal(HttpStatusCode.OK, declineBroadcast.StatusCode);
        Assert.Equal("pending_peer_acceptance", (await factory.ReadSwapAsync(Guid.Parse(broadcastId))).Status);

        using var acceptDirect = await member.PostAsJsonAsync($"{path}/{directId}/respond", new { decision = "approve" });
        var accepted = (await acceptDirect.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, acceptDirect.StatusCode);
        Assert.Equal("pending_manager_approval", accepted.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, accepted.GetProperty("peer_responded_at").ValueKind);
        using var late = await member.PostAsJsonAsync($"{path}/{directId}/respond", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);

        using var acceptBroadcast = await member.PostAsJsonAsync($"{path}/{broadcastId}/respond", new { decision = "approve" });
        var taken = (await acceptBroadcast.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("pending_manager_approval", taken.GetProperty("status").GetString());
        Assert.Equal(seed.Bob.ToString(), taken.GetProperty("target_peer_employee_id").GetString());
        Assert.False(taken.GetProperty("is_broadcast").GetBoolean());

        using var declineDirect = await member.PostAsJsonAsync($"{path}/{declined}/respond", new { decision = "reject" });
        var rejected = (await declineDirect.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", rejected.GetProperty("status").GetString());
        Assert.Equal("peer_declined", rejected.GetProperty("rejection_reason").GetString());

        using var overlapping = await member.PostAsJsonAsync($"{path}/{clashing}/respond", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlapping.StatusCode);
        Assert.Contains("SCHEDULE.OVERLAP", Rules(await overlapping.ReadJsonAsync()));
        Assert.Equal("pending_peer_acceptance", (await factory.ReadSwapAsync(Guid.Parse(clashing))).Status);
    }

    /// <summary>The colleague cannot accept a swap whose shifts are gone or whose roster is no longer published.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Swaps_CannotBeAccepted_WhenTheShiftsChanged()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfSwapGone");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var offered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var counterOffered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(1), seed.Ada);
        var counter = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(2), seed.Bob);
        var wholeRoster = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(4), seed.Ada);
        var path = $"{My}/swaps";
        var goneOffered = (await (await owner.PostAsJsonAsync(path, new { shift_assignment_id = offered, target_peer_employee_id = seed.Bob })).ReadJsonAsync()).GetProperty("data").Id();
        var goneCounter = (await (await owner.PostAsJsonAsync(path, new { shift_assignment_id = counterOffered, target_peer_employee_id = seed.Bob, target_shift_assignment_id = counter })).ReadJsonAsync()).GetProperty("data").Id();
        var unpublished = (await (await owner.PostAsJsonAsync(path, new { shift_assignment_id = wholeRoster, target_peer_employee_id = seed.Bob })).ReadJsonAsync()).GetProperty("data").Id();

        await factory.DeleteShiftAsync(offered);
        using var offeredGone = await member.PostAsJsonAsync($"{path}/{goneOffered}/respond", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.NotFound, offeredGone.StatusCode);
        await factory.DeleteShiftAsync(counter);
        using var counterGone = await member.PostAsJsonAsync($"{path}/{goneCounter}/respond", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.NotFound, counterGone.StatusCode);
        await factory.SetPeriodStatusAsync(seed.Published, RosterStatuses.Draft);
        using var notPublished = await member.PostAsJsonAsync($"{path}/{unpublished}/respond", new { decision = "approve" });
        Assert.Equal("roster_swap_needs_published", (await notPublished.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The team calendar shows the published shifts of the colleagues who share a roster, with their names and tags.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TeamShifts_ShowTheColleaguesOfTheSameRoster()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfTeam");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        _ = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var bobs = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday, seed.Bob);
        var cleos = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(1), seed.Cleo);
        _ = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(2), null);
        _ = await factory.AddShiftAsync(seed, seed.Draft, seed.Early, DraftMonday, seed.Bob);
        _ = await factory.AddShiftAsync(seed, seed.Locked, seed.Early, LockedMonday, seed.Ada);
        var lockedBob = await factory.AddShiftAsync(seed, seed.Locked, seed.Early, LockedMonday, seed.Bob);
        _ = await factory.AddShiftAsync(seed, seed.Past, seed.Early, PastMonday, seed.Cleo);

        using var team = await owner.GetAtAsync($"{My}/team-shifts?{Window}");
        var rows = (await team.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, team.StatusCode);
        Assert.Equal([bobs.ToString(), cleos.ToString(), lockedBob.ToString()], [.. rows.Select(r => r.Id())]);
        Assert.Equal("Bob Verdi", rows[0].GetProperty("employee_name").GetString());
        Assert.Equal(seed.Bob.ToString(), rows[0].GetProperty("employee_id").GetString());
        Assert.Equal("LATE", rows[0].GetProperty("template").GetProperty("code").GetString());
        Assert.Equal("LATE it", rows[0].GetProperty("template").GetProperty("name").GetProperty("it").GetString());
        Assert.Equal("night", rows[0].GetProperty("tags")[0].GetString());
        Assert.False(rows[0].TryGetProperty("estimated_labor_cost", out _));

        using var nobody = await member.GetAtAsync($"{My}/team-shifts?from=2098-04-01&to=2098-04-30");
        Assert.Equal(0, (await nobody.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        using var elsewhere = await owner.GetAtAsync($"{My}/team-shifts?from=2020-01-01&to=2020-01-31");
        Assert.Equal(0, (await elsewhere.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static string[] Rules(JsonElement problem) =>
        problem.TryGetProperty("issues", out var issues) ? [.. issues.EnumerateArray().Select(i => i.GetProperty("rule_code").GetString()!)] : [];
}

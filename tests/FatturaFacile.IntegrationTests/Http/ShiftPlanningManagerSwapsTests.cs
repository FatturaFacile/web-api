// <copyright file="ShiftPlanningManagerSwapsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Domain.ShiftPlanning;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ShiftPlanningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The swap inbox and the decision of the manager over HTTP: the second step of the swap approval.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ShiftPlanningManagerSwapsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Swaps = Roster + "/swaps";

    /// <summary>The inbox shows every swap with the shifts and their cost; a swap waiting for the manager carries its compliance impact.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbox_ListsTheSwaps_WithTheComplianceImpact()
    {
        var world = await factory.SeedPurchasesWorldAsync("ManagerInbox");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var offered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var counter = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Bob);
        var wednesday = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(2), seed.Ada);
        var waiting = await RequestAsync(owner, new { shift_assignment_id = offered, target_peer_employee_id = seed.Bob, target_shift_assignment_id = counter });
        await AcceptAsync(member, waiting);
        var broadcast = await RequestAsync(owner, new { shift_assignment_id = wednesday });

        using var response = await owner.GetAtAsync(Swaps);
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, rows.Count);
        var accepted = rows.First(r => string.Equals(r.Id(), waiting, StringComparison.Ordinal));
        Assert.Equal("pending_manager_approval", accepted.GetProperty("status").GetString());
        Assert.Equal(150m, accepted.GetProperty("assignment").GetProperty("estimated_labor_cost").GetDecimal());
        var impact = accepted.GetProperty("compliance_impact");
        var peerSide = impact.GetProperty("peer_takes_offered_shift");
        Assert.Equal(offered.ToString(), peerSide.GetProperty("assignment_id").GetString());
        Assert.Equal(seed.Ada.ToString(), peerSide.GetProperty("current_employee_id").GetString());
        Assert.Equal(seed.Bob.ToString(), peerSide.GetProperty("new_employee_id").GetString());
        Assert.Equal(150m, peerSide.GetProperty("current").GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal(1, peerSide.GetProperty("current").GetProperty("compliance_warnings").GetArrayLength());
        Assert.Equal(150m, peerSide.GetProperty("after").GetProperty("estimated_labor_cost").GetDecimal());
        Assert.Equal(0, peerSide.GetProperty("after").GetProperty("compliance_warnings").GetArrayLength());
        Assert.False(peerSide.GetProperty("has_blocking").GetBoolean());
        var requesterSide = impact.GetProperty("requester_takes_counter_shift");
        Assert.Equal(counter.ToString(), requesterSide.GetProperty("assignment_id").GetString());
        Assert.Equal(seed.Ada.ToString(), requesterSide.GetProperty("new_employee_id").GetString());
        Assert.True(impact.GetProperty("can_approve").GetBoolean());
        var open = rows.First(r => string.Equals(r.Id(), broadcast, StringComparison.Ordinal));
        Assert.Equal("pending_peer_acceptance", open.GetProperty("status").GetString());
        Assert.False(open.TryGetProperty("compliance_impact", out _));

        using var pending = await owner.GetAtAsync($"{Swaps}?status=pending_manager_approval");
        using var none = await owner.GetAtAsync($"{Swaps}?status=approved");
        using var bad = await owner.GetAtAsync($"{Swaps}?status=bogus");
        using var byMember = await member.GetAtAsync(Swaps);
        using var byReader = await reader.GetAtAsync(Swaps);
        Assert.Equal(waiting, Assert.Single((await pending.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.True((await bad.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>A swap that would break a blocking rule for either employee is flagged in the inbox and refused on approval, and stays pending.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approval_IsRefused_WhenAnEmployeeWouldBreakABlockingRule()
    {
        var world = await factory.SeedPurchasesWorldAsync("ManagerBlocking");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var offered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var counter = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Bob);
        var oneWay = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(3), seed.Ada);
        var twoWay = await RequestAsync(owner, new { shift_assignment_id = offered, target_peer_employee_id = seed.Bob, target_shift_assignment_id = counter });
        var peerBlocked = await RequestAsync(owner, new { shift_assignment_id = oneWay, target_peer_employee_id = seed.Bob });
        await AcceptAsync(member, twoWay);
        await AcceptAsync(member, peerBlocked);
        _ = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Ada);
        _ = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(3), seed.Bob);

        using var list = await owner.GetAtAsync(Swaps);
        var rows = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var requesterImpact = rows.First(r => string.Equals(r.Id(), twoWay, StringComparison.Ordinal)).GetProperty("compliance_impact");
        Assert.True(requesterImpact.GetProperty("requester_takes_counter_shift").GetProperty("has_blocking").GetBoolean());
        Assert.False(requesterImpact.GetProperty("peer_takes_offered_shift").GetProperty("has_blocking").GetBoolean());
        Assert.False(requesterImpact.GetProperty("can_approve").GetBoolean());
        var after = requesterImpact.GetProperty("requester_takes_counter_shift").GetProperty("after").GetProperty("compliance_warnings");
        Assert.Equal("SCHEDULE.OVERLAP", after[0].GetProperty("rule_code").GetString());
        var peerImpact = rows.First(r => string.Equals(r.Id(), peerBlocked, StringComparison.Ordinal)).GetProperty("compliance_impact");
        Assert.True(peerImpact.GetProperty("peer_takes_offered_shift").GetProperty("has_blocking").GetBoolean());
        Assert.Equal(JsonValueKind.Null, peerImpact.GetProperty("requester_takes_counter_shift").ValueKind);
        Assert.False(peerImpact.GetProperty("can_approve").GetBoolean());

        foreach (var swap in new[] { twoWay, peerBlocked })
        {
            using var refused = await owner.PostAsJsonAsync($"{Swaps}/{swap}/decision", new { decision = "approve" });
            var problem = await refused.ReadJsonAsync();
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
            Assert.Equal("roster_compliance_violation", problem.GetProperty("code").GetString());
            Assert.Equal("SCHEDULE.OVERLAP", problem.GetProperty("issues")[0].GetProperty("rule_code").GetString());
            Assert.Equal("pending_manager_approval", (await factory.ReadSwapAsync(Guid.Parse(swap))).Status);
        }

        Assert.Equal(seed.Ada, (await factory.ReadShiftAsync(offered)).EmployeeId);
        Assert.Equal(seed.Bob, (await factory.ReadShiftAsync(counter)).EmployeeId);
        Assert.Equal(seed.Ada, (await factory.ReadShiftAsync(oneWay)).EmployeeId);
    }

    /// <summary>Approving exchanges the shifts, recalculates their cost and findings and records the manager.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approval_ExchangesTheShifts_AndRecalculatesThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("ManagerApprove");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var offered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var counter = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(1), seed.Bob);
        var single = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(2), seed.Ada);
        var twoWay = await RequestAsync(owner, new { shift_assignment_id = offered, target_peer_employee_id = seed.Bob, target_shift_assignment_id = counter });
        var oneWay = await RequestAsync(owner, new { shift_assignment_id = single });
        await AcceptAsync(member, twoWay);
        await AcceptAsync(member, oneWay);

        using var approved = await owner.PostAsJsonAsync($"{Swaps}/{twoWay}/decision", new { decision = "approve" });
        var data = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("approved", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reviewed_by_user_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reviewed_at").ValueKind);
        Assert.Equal(seed.Bob.ToString(), data.GetProperty("assignment").GetProperty("employee_id").GetString());
        Assert.Equal(seed.Ada.ToString(), data.GetProperty("target_assignment").GetProperty("employee_id").GetString());
        var movedOffered = await factory.ReadShiftAsync(offered);
        var movedCounter = await factory.ReadShiftAsync(counter);
        Assert.Equal(seed.Bob, movedOffered.EmployeeId);
        Assert.Equal(seed.Ada, movedCounter.EmployeeId);
        Assert.Equal(150m, movedOffered.EstimatedLaborCost);
        Assert.Empty(RosterJson.ReadIssues(movedOffered.ComplianceWarningsJson));
        Assert.Equal(450, RosterJson.ReadSurcharges(movedCounter.SurchargeBreakdownJson).WorkedMinutes);

        using var alone = await owner.PostAsJsonAsync($"{Swaps}/{oneWay}/decision", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.OK, alone.StatusCode);
        Assert.Equal(seed.Bob, (await factory.ReadShiftAsync(single)).EmployeeId);
        Assert.Equal("approved", (await factory.ReadSwapAsync(Guid.Parse(oneWay))).Status);
        Assert.NotNull((await factory.ReadSwapAsync(Guid.Parse(oneWay))).ReviewedByUserId);

        using var again = await owner.PostAsJsonAsync($"{Swaps}/{twoWay}/decision", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("roster_swap_not_awaiting_manager", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>Rejecting needs a reason, keeps the shifts where they are and closes the request; the body is validated and only planners decide.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rejection_NeedsAReason_AndKeepsTheShifts()
    {
        var world = await factory.SeedPurchasesWorldAsync("ManagerReject");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var offered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var waiting = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(1), seed.Ada);
        var accepted = await RequestAsync(owner, new { shift_assignment_id = offered, target_peer_employee_id = seed.Bob });
        var unanswered = await RequestAsync(owner, new { shift_assignment_id = waiting, target_peer_employee_id = seed.Bob });
        await AcceptAsync(member, accepted);
        var path = $"{Swaps}/{accepted}/decision";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var wrongType = await owner.PostAsJsonAsync(path, new { decision = 5, rejection_reason = 7 });
        using var invalid = await owner.PostAsJsonAsync(path, new { decision = "maybe" });
        using var noReason = await owner.PostAsJsonAsync(path, new { decision = "reject" });
        using var blankReason = await owner.PostAsJsonAsync(path, new { decision = "reject", rejection_reason = "  " });
        using var longReason = await owner.PostAsJsonAsync(path, new { decision = "reject", rejection_reason = new string('x', 1001) });
        using var unknown = await owner.PostAsJsonAsync($"{Swaps}/{Guid.NewGuid()}/decision", new { decision = "approve" });
        using var notAccepted = await owner.PostAsJsonAsync($"{Swaps}/{unanswered}/decision", new { decision = "approve" });
        using var byMember = await member.PostAsJsonAsync(path, new { decision = "approve" });
        Assert.True((await empty.ReadJsonAsync()).HasError("decision"));
        var wrong = await wrongType.ReadJsonAsync();
        Assert.True(wrong.HasError("decision"));
        Assert.True(wrong.HasError("rejection_reason"));
        Assert.True((await invalid.ReadJsonAsync()).HasError("decision"));
        Assert.True((await noReason.ReadJsonAsync()).HasError("rejection_reason"));
        Assert.True((await blankReason.ReadJsonAsync()).HasError("rejection_reason"));
        Assert.True((await longReason.ReadJsonAsync()).HasError("rejection_reason"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notAccepted.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);

        using var rejected = await owner.PostAsJsonAsync(path, new { decision = "reject", rejection_reason = "Not enough cover" });
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal("Not enough cover", data.GetProperty("rejection_reason").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reviewed_by_user_id").ValueKind);
        Assert.Equal(seed.Ada, (await factory.ReadShiftAsync(offered)).EmployeeId);
        using var again = await owner.PostAsJsonAsync(path, new { decision = "reject", rejection_reason = "Again" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    /// <summary>Approval is refused when a shift of the swap changed hands, is gone or no longer belongs to a published roster.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approval_IsRefused_WhenTheShiftsChanged()
    {
        var world = await factory.SeedPurchasesWorldAsync("ManagerChanged");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var movedOffered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday, seed.Ada);
        var movedCounterOffered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(1), seed.Ada);
        var movedCounter = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(2), seed.Bob);
        var goneOffered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(3), seed.Ada);
        var goneCounterOffered = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(4), seed.Ada);
        var goneCounter = await factory.AddShiftAsync(seed, seed.Published, seed.Late, PublishedMonday.AddDays(5), seed.Bob);
        var handsOne = await RequestAsync(owner, new { shift_assignment_id = movedOffered, target_peer_employee_id = seed.Bob });
        var handsTwo = await RequestAsync(owner, new { shift_assignment_id = movedCounterOffered, target_peer_employee_id = seed.Bob, target_shift_assignment_id = movedCounter });
        var goneOne = await RequestAsync(owner, new { shift_assignment_id = goneOffered, target_peer_employee_id = seed.Bob });
        var goneTwo = await RequestAsync(owner, new { shift_assignment_id = goneCounterOffered, target_peer_employee_id = seed.Bob, target_shift_assignment_id = goneCounter });
        foreach (var swap in new[] { handsOne, handsTwo, goneOne, goneTwo })
        {
            await AcceptAsync(member, swap);
        }

        using var offeredMoved = await owner.PatchAsJsonAsync($"{Roster}/assignments/{movedOffered}", new { shift_date = "2098-03-10", shift_template_id = seed.Early, employee_id = seed.Cleo });
        Assert.Equal(HttpStatusCode.OK, offeredMoved.StatusCode);
        using var counterMoved = await owner.PatchAsJsonAsync($"{Roster}/assignments/{movedCounter}", new { shift_date = "2098-03-12", shift_template_id = seed.Late, employee_id = seed.Cleo });
        Assert.Equal(HttpStatusCode.OK, counterMoved.StatusCode);
        await factory.DeleteShiftAsync(goneOffered);
        await factory.DeleteShiftAsync(goneCounter);

        using var inbox = await owner.GetAtAsync(Swaps);
        var rows = (await inbox.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, inbox.StatusCode);
        Assert.Equal(4, rows.Count);
        Assert.False(rows.First(r => string.Equals(r.Id(), goneOne, StringComparison.Ordinal)).TryGetProperty("compliance_impact", out _));
        Assert.False(rows.First(r => string.Equals(r.Id(), goneTwo, StringComparison.Ordinal)).TryGetProperty("compliance_impact", out _));

        foreach (var swap in new[] { handsOne, handsTwo })
        {
            using var response = await owner.PostAsJsonAsync($"{Swaps}/{swap}/decision", new { decision = "approve" });
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal("roster_swap_changed_hands", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }

        foreach (var swap in new[] { goneOne, goneTwo })
        {
            using var response = await owner.PostAsJsonAsync($"{Swaps}/{swap}/decision", new { decision = "approve" });
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("roster_swap_shift_gone", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }

        var unpublished = await factory.AddShiftAsync(seed, seed.Published, seed.Early, PublishedMonday.AddDays(6), seed.Ada);
        var needsPublished = await RequestAsync(owner, new { shift_assignment_id = unpublished, target_peer_employee_id = seed.Bob });
        await AcceptAsync(member, needsPublished);
        await factory.SetPeriodStatusAsync(seed.Published, RosterStatuses.Draft);
        using var refused = await owner.PostAsJsonAsync($"{Swaps}/{needsPublished}/decision", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("roster_swap_needs_published", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private static async Task<string> RequestAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync($"{My}/swaps", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task AcceptAsync(HttpClient client, string swap)
    {
        using var response = await client.PostAsJsonAsync($"{My}/swaps/{swap}/respond", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}

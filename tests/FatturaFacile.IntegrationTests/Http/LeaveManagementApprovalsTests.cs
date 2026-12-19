// <copyright file="LeaveManagementApprovalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The approval chains, the delegations of approvals and the pending approvals of leave management over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class LeaveManagementApprovalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Chains = "/api/v1/leave-management/approval-chains";
    private const string Delegations = "/api/v1/leave-management/approval-delegations";
    private const string Pending = "/api/v1/leave-management/approvals/pending";

    /// <summary>A chain is created, listed, replaced and deleted; the rules of the steps and of the active chain per leave type are enforced.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Chains_AreCreated_Listed_Replaced_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmChains");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);

        var created = await owner.CreateAsync(Chains, new
        {
            name = "Vacation CH",
            leave_type = "AnnualVacation_Ferie_Ferien",
            country = "CH",
            steps = new object[]
            {
                new { approver_kind = "line_manager", label = "Manager" },
                new { approver_kind = "role", approver_role = "hr", label = "HR" },
                new { approver_kind = "user", approver_user_id = memberId, approver_role = "admin" },
            },
        });
        var id = created.Id();
        var steps = created.GetProperty("steps").EnumerateArray().ToArray();
        Assert.Equal(3, steps.Length);
        Assert.Equal([1, 2, 3], steps.Select(x => x.GetProperty("step_order").GetInt32()));
        Assert.Equal(JsonValueKind.Null, steps[0].GetProperty("approver_role").ValueKind);
        Assert.Equal(JsonValueKind.Null, steps[2].GetProperty("approver_role").ValueKind);
        Assert.Equal(memberId.ToString(), steps[2].GetProperty("approver_user_id").GetString());
        Assert.True(created.GetProperty("is_active").GetBoolean());

        using var clash = await owner.PostAsJsonAsync(Chains, Body("Again", country: "CH"));
        using var otherCountry = await owner.PostAsJsonAsync(Chains, Body("No country", country: null));
        using var inactive = await owner.PostAsJsonAsync(Chains, Body("Inactive", country: "CH", isActive: false));
        using var empty = await owner.PostAsJsonAsync(Chains, new { });
        using var tooMany = await owner.PostAsJsonAsync(Chains, new { name = "x", leave_type = "UnpaidLeave", steps = Enumerable.Repeat(new { approver_kind = "line_manager" }, 4) });
        using var noSteps = await owner.PostAsJsonAsync(Chains, new { name = "x", leave_type = "UnpaidLeave", steps = Array.Empty<object>() });
        using var badSteps = await owner.PostAsJsonAsync(Chains, new { name = "x", leave_type = "Nope", country = "FR", steps = new object[] { new { approver_kind = "role" }, new { approver_kind = "user" }, new { approver_kind = "boss", label = new string('l', 121) }, new { approver_user_id = "not-a-uuid" } } });
        using var strangerStep = await owner.PostAsJsonAsync(Chains, new { name = "x", leave_type = "UnpaidLeave", steps = new object[] { new { approver_kind = "user", approver_user_id = Guid.NewGuid() } } });
        using var notArray = await owner.PostAsJsonAsync(Chains, new { name = "x", leave_type = "UnpaidLeave", steps = "none" });
        using var byMember = await member.PostAsJsonAsync(Chains, Body("Member", country: "IT"));
        using var byReader = await reader.PostAsJsonAsync(Chains, Body("Reader", country: "IT"));

        Assert.Equal(HttpStatusCode.Conflict, clash.StatusCode);
        Assert.Equal(HttpStatusCode.Created, otherCountry.StatusCode);
        Assert.Equal(HttpStatusCode.Created, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var invalid = await tooMany.ReadJsonAsync();
        Assert.True(invalid.HasError("steps"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.True((await noSteps.ReadJsonAsync()).HasError("steps"));
        var broken = await badSteps.ReadJsonAsync();
        foreach (var key in new[] { "leave_type", "country", "steps.0.approver_role", "steps.1.approver_user_id", "steps.2.approver_kind", "steps.2.label", "steps.3.approver_kind", "steps.3.approver_user_id" })
        {
            Assert.True(broken.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, strangerStep.StatusCode);
        Assert.True((await strangerStep.ReadJsonAsync()).HasError("steps"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);

        using var listed = await member.GetAtAsync(Chains);
        using var sorted = await owner.GetAtAsync($"{Chains}?sort_by=name");
        using var values = await owner.GetAtAsync($"{Chains}?grid_values=leave_type");
        var chains = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(3, chains.Length);
        Assert.Equal(3, chains.First(x => string.Equals(x.Id(), id, StringComparison.Ordinal)).GetProperty("steps").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        using var replaced = await owner.PutAsJsonAsync($"{Chains}/{id}", new { name = "Vacation CH v2", leave_type = "AnnualVacation_Ferie_Ferien", country = "CH", steps = new object[] { new { approver_kind = "role", approver_role = "owner" } } });
        using var ownClash = await owner.PutAsJsonAsync($"{Chains}/{id}", Body("Same slot", country: "CH"));
        using var clashWithOther = await owner.PutAsJsonAsync($"{Chains}/{id}", Body("Move", country: null));
        using var missing = await owner.PutAsJsonAsync($"{Chains}/{Guid.NewGuid()}", Body("Missing", country: "IT"));
        using var invalidPut = await owner.PutAsJsonAsync($"{Chains}/{id}", new { name = string.Empty });
        using var putByMember = await member.PutAsJsonAsync($"{Chains}/{id}", Body("Member", country: "CH"));
        var after = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Vacation CH v2", after.GetProperty("name").GetString());
        Assert.Single(after.GetProperty("steps").EnumerateArray());
        Assert.Equal("owner", after.GetProperty("steps")[0].GetProperty("approver_role").GetString());
        Assert.Equal(HttpStatusCode.OK, ownClash.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, clashWithOther.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, putByMember.StatusCode);

        using var deletedByMember = await member.DeleteAtAsync($"{Chains}/{id}");
        using var deleted = await owner.DeleteAtAsync($"{Chains}/{id}");
        using var deletedAgain = await owner.DeleteAtAsync($"{Chains}/{id}");
        using var after2 = await owner.GetAtAsync(Chains);
        Assert.Equal(HttpStatusCode.Forbidden, deletedByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(2, (await after2.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>A member delegates the own approvals, a manager anybody's; the delegator or a manager revokes; the lists are narrowed to the own delegations.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Delegations_AreCreated_Listed_AndRevoked()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmDelegations");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var third = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var thirdId = await UserIdAsync(world.DeniedLedgerEmail);
        var today = DateTime.UtcNow.Date;

        var own = await member.CreateAsync(Delegations, new { delegate_user_id = thirdId, valid_from = Day(today), valid_to = Day(today.AddDays(5)), reason = "Holiday" });
        Assert.Equal(memberId.ToString(), own.GetProperty("delegator_user_id").GetString());
        Assert.True(own.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, own.GetProperty("revoked_at").ValueKind);
        var future = await owner.CreateAsync(Delegations, new { delegator_user_id = world.Owner, delegate_user_id = memberId, valid_from = Day(today.AddDays(10)), valid_to = Day(today.AddDays(12)) });
        Assert.False(future.GetProperty("is_active").GetBoolean());

        using var forAnother = await member.PostAsJsonAsync(Delegations, new { delegator_user_id = world.Owner, delegate_user_id = thirdId, valid_from = Day(today), valid_to = Day(today) });
        using var byManager = await owner.PostAsJsonAsync(Delegations, new { delegator_user_id = memberId, delegate_user_id = thirdId, valid_from = Day(today), valid_to = Day(today) });
        using var toSelf = await member.PostAsJsonAsync(Delegations, new { delegate_user_id = memberId, valid_from = Day(today), valid_to = Day(today) });
        using var toStranger = await member.PostAsJsonAsync(Delegations, new { delegate_user_id = Guid.NewGuid(), valid_from = Day(today), valid_to = Day(today) });
        using var strangerDelegator = await owner.PostAsJsonAsync(Delegations, new { delegator_user_id = Guid.NewGuid(), delegate_user_id = memberId, valid_from = Day(today), valid_to = Day(today) });
        using var empty = await member.PostAsJsonAsync(Delegations, new { });
        using var reversed = await member.PostAsJsonAsync(Delegations, new { delegate_user_id = thirdId, valid_from = Day(today), valid_to = Day(today.AddDays(-1)), reason = new string('r', 256) });
        using var badTypes = await member.PostAsJsonAsync(Delegations, new { delegate_user_id = "x", valid_from = "01/02/2027", valid_to = 5 });
        Assert.Equal(HttpStatusCode.Forbidden, forAnother.StatusCode);
        Assert.Equal(HttpStatusCode.Created, byManager.StatusCode);
        Assert.True((await toSelf.ReadJsonAsync()).HasError("delegate_user_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, toStranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strangerDelegator.StatusCode);
        var invalid = await empty.ReadJsonAsync();
        foreach (var key in new[] { "delegate_user_id", "valid_from", "valid_to" })
        {
            Assert.True(invalid.HasError(key), key);
        }

        var wrongOrder = await reversed.ReadJsonAsync();
        Assert.True(wrongOrder.HasError("valid_to"));
        Assert.True(wrongOrder.HasError("reason"));
        var wrongTypes = await badTypes.ReadJsonAsync();
        Assert.True(wrongTypes.HasError("delegate_user_id"));
        Assert.True(wrongTypes.HasError("valid_from"));
        Assert.True(wrongTypes.HasError("valid_to"));

        using var mine = await member.GetAtAsync(Delegations);
        using var yours = await third.GetAtAsync(Delegations);
        using var everything = await owner.GetAtAsync($"{Delegations}?sort_by=valid_from");
        using var values = await owner.GetAtAsync($"{Delegations}?grid_values=delegate_user_id");
        Assert.Equal(3, (await mine.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await yours.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(3, (await everything.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        using var revokedByOther = await third.DeleteAtAsync($"{Delegations}/{own.Id()}");
        using var revoked = await member.DeleteAtAsync($"{Delegations}/{own.Id()}");
        using var revokedAgain = await member.DeleteAtAsync($"{Delegations}/{own.Id()}");
        using var revokedByManager = await owner.DeleteAtAsync($"{Delegations}/{future.Id()}");
        using var missing = await owner.DeleteAtAsync($"{Delegations}/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.Forbidden, revokedByOther.StatusCode);
        var first = (await revoked.ReadJsonAsync()).GetProperty("data");
        Assert.False(first.GetProperty("is_active").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, first.GetProperty("revoked_at").ValueKind);
        var second = (await revokedAgain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(first.GetProperty("revoked_at").GetString(), second.GetProperty("revoked_at").GetString());
        Assert.Equal(HttpStatusCode.OK, revokedByManager.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The pending approvals are the open steps of the requests that wait for a decision (not locked by a workflow, not the own request) the user decides directly or as a substitute with an active delegation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PendingApprovals_FollowTheApproverAndTheDelegations()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmPending");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var today = DateTime.UtcNow.Date;
        var ownEmployee = Guid.Parse((await owner.CreateAsync("/api/v1/hr/employees", new { first_name = "Ada", last_name = "Rossi", work_email = "ada.pending@example.test", base_annual_salary = 30000, user_id = memberId })).Id());

        var ids = await SeedRequestsAsync(
            world.Tenant,
            Request(),
            Request(),
            Request(),
            Request(),
            Request(),
            Request(),
            Request(),
            Request(status: LmRequestStatuses.Approved),
            Request(locked: true),
            Request(employee: ownEmployee),
            Request(status: LmRequestStatuses.InApproval),
            Request(status: LmRequestStatuses.Cancelled));
        var (roleHr, lineManager, named, ownerNamed, ownerRole, secondStep, lineManagerOfMember) = (ids[0], ids[1], ids[2], ids[3], ids[4], ids[5], ids[6]);
        var (decided, locked, own, inApproval, cancelled) = (ids[7], ids[8], ids[9], ids[10], ids[11]);
        await SeedStepsAsync(
            world.Tenant,
            Step(roleHr, 1, LmApproverKinds.Role, role: "hr"),
            Step(roleHr, 2, LmApproverKinds.User, user: memberId),
            Step(lineManager, 1, LmApproverKinds.LineManager),
            Step(named, 1, LmApproverKinds.User, user: memberId),
            Step(ownerNamed, 1, LmApproverKinds.User, user: world.Owner),
            Step(ownerRole, 1, LmApproverKinds.Role, role: "owner"),
            Step(secondStep, 1, LmApproverKinds.LineManager, decision: LmApprovalDecisions.Approved),
            Step(secondStep, 2, LmApproverKinds.User, user: memberId),
            Step(lineManagerOfMember, 1, LmApproverKinds.LineManager, user: memberId),
            Step(decided, 1, LmApproverKinds.User, user: memberId),
            Step(locked, 1, LmApproverKinds.User, user: memberId),
            Step(own, 1, LmApproverKinds.User, user: memberId),
            Step(inApproval, 1, LmApproverKinds.User, user: memberId),
            Step(cancelled, 1, LmApproverKinds.User, user: memberId));

        Assert.Equal(Sorted(named, secondStep, lineManagerOfMember, inApproval), await PendingOfAsync(member));
        Assert.Equal(Sorted(lineManager, ownerNamed, ownerRole), await PendingOfAsync(owner));
        Assert.Empty(await PendingOfAsync(reader));

        using var past = await owner.PostAsJsonAsync(Delegations, new { delegate_user_id = memberId, valid_from = Day(today.AddDays(-9)), valid_to = Day(today.AddDays(-2)) });
        Assert.Equal(HttpStatusCode.Created, past.StatusCode);
        Assert.Equal(Sorted(named, secondStep, lineManagerOfMember, inApproval), await PendingOfAsync(member));

        var delegation = await owner.CreateAsync(Delegations, new { delegate_user_id = memberId, valid_from = Day(today.AddDays(-1)), valid_to = Day(today.AddDays(1)) });
        var asSubstitute = await PendingStepsAsync(member);
        var expectedAsSubstitute = Sorted(named, secondStep, lineManagerOfMember, inApproval, ownerNamed, ownerRole);
        string[] actualAsSubstitute = [.. asSubstitute.Select(x => x.GetProperty("leave_request_id").GetString()!).Order(StringComparer.Ordinal)];
        Assert.Equal(expectedAsSubstitute, actualAsSubstitute);

        using var revoked = await owner.DeleteAtAsync($"{Delegations}/{delegation.Id()}");
        Assert.Equal(HttpStatusCode.OK, revoked.StatusCode);
        Assert.Equal(Sorted(named, secondStep, lineManagerOfMember, inApproval), await PendingOfAsync(member));

        var ownStep = (await PendingStepsAsync(member)).First(x => string.Equals(x.GetProperty("leave_request_id").GetString(), secondStep.ToString(), StringComparison.Ordinal));
        Assert.Equal(2, ownStep.GetProperty("step_order").GetInt32());
        Assert.Equal("pending", ownStep.GetProperty("decision").GetString());
        Assert.Equal(JsonValueKind.Null, ownStep.GetProperty("decided_by_user_id").ValueKind);
    }

    private static object Body(string name, string? country, bool? isActive = null) => new
    {
        name,
        leave_type = "AnnualVacation_Ferie_Ferien",
        country,
        is_active = isActive,
        steps = new object[] { new { approver_kind = "line_manager" } },
    };

    private static string Day(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string[] Sorted(params Guid[] ids) => [.. ids.Select(x => x.ToString()).Order(StringComparer.Ordinal)];

    private static LmLeaveRequest Request(string status = LmRequestStatuses.PendingApproval, bool locked = false, Guid? employee = null) => new()
    {
        EmployeeId = employee ?? Guid.NewGuid(),
        RequestNumber = "LM-T-" + Guid.NewGuid().ToString("N")[..10],
        Country = "CH",
        LeaveType = "UnpaidLeave",
        StartDate = new DateOnly(2027, 3, 1),
        EndDate = new DateOnly(2027, 3, 1),
        RequestedDays = 1m,
        RequestedHours = 8m,
        Status = status,
        IsLocked = locked,
    };

    private static LmRequestApprovalStep Step(Guid request, int order, string kind, string? role = null, Guid? user = null, string decision = LmApprovalDecisions.Pending) => new()
    {
        LeaveRequestId = request,
        StepOrder = order,
        ApproverKind = kind,
        ApproverRole = role,
        ApproverUserId = user,
        Decision = decision,
    };

    private static async Task<JsonElement[]> PendingStepsAsync(HttpClient client)
    {
        using var response = await client.GetAtAsync(Pending);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }

    private static async Task<string[]> PendingOfAsync(HttpClient client) =>
        [.. (await PendingStepsAsync(client)).Select(x => x.GetProperty("leave_request_id").GetString()!).Order(StringComparer.Ordinal)];

    private async Task<Guid[]> SeedRequestsAsync(Guid tenant, params LmLeaveRequest[] rows)
    {
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            foreach (var row in rows)
            {
                row.AssignTenant(tenant);
                _ = db.Add(row);
            }

            return await db.SaveChangesAsync();
        });
        return [.. rows.Select(x => x.Id)];
    }

    private Task SeedStepsAsync(Guid tenant, params LmRequestApprovalStep[] steps) =>
        factory.InGlobalScopeAsync(async db =>
        {
            foreach (var step in steps)
            {
                step.AssignTenant(tenant);
                _ = db.Add(step);
            }

            return await db.SaveChangesAsync();
        });

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);
}

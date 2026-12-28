// <copyright file="WorkflowConfigurationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Approval matrices, delegations, escalation rules and the workflow clock.</summary>
/// <param name="factory">The API host.</param>
public sealed class WorkflowConfigurationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/workflows";

    [Fact]
    public async Task Matrices_AreManagedByAdministrators_AndCanBeSimulated()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcMatrix");
        var other = await factory.SeedPurchasesWorldAsync("WfcMatrixOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var body = new
        {
            name = "Orders",
            subject_type = "purchase_order",
            is_default = true,
            auto_approve_below = 100,
            conditions = new[] { new { field = "category", @operator = "in", value = new[] { "it", "office" } } },
            tiers = new object[]
            {
                new { tier_level = 2, approver_type = "role", approver_value = "admin", threshold_min = 1000, threshold_min_inclusive = false },
                new { tier_level = 1, approver_type = "reporting_manager" },
            },
        };

        using var forbidden = await member.PostJsonAsync($"{Root}/matrices", body);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var created = await owner.PostJsonAsync($"{Root}/matrices", body);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var matrix = await DataAsync(created);
        Assert.Equal("MX-PURCHASE_ORDER-1", matrix.GetProperty("code").GetString());
        Assert.Equal(1, matrix.GetProperty("tiers")[0].GetProperty("tier_level").GetInt32());

        using var taken = await owner.PostJsonAsync($"{Root}/matrices", new { code = "MX-PURCHASE_ORDER-1", name = "Twin", subject_type = "purchase_order", auto_approve_below = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        using var empty = await owner.PostJsonAsync($"{Root}/matrices", new { name = "Empty", subject_type = "purchase_order" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var broken = await owner.PostJsonAsync($"{Root}/matrices", new
        {
            name = "Broken",
            subject_type = "unknown",
            currency = "EURO",
            priority = 0,
            fallback_approver = new { approver_type = "matrix_approver" },
            conditions = new[] { new { field = "Bad Field", @operator = "like" } },
            tiers = new[] { new { tier_level = 0, approver_type = "role", threshold_min = 5, threshold_max = 1 } },
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);

        using var listed = await owner.GetAtAsync($"{Root}/matrices?subject_type=purchase_order");
        Assert.Single((await DataAsync(listed)).EnumerateArray());
        using var shown = await member.GetAtAsync($"{Root}/matrices/{matrix.Id()}");
        Assert.Equal("Orders", (await DataAsync(shown)).GetProperty("name").GetString());
        using var hidden = await stranger.GetAtAsync($"{Root}/matrices/{matrix.Id()}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        using var simulated = await member.PostJsonAsync($"{Root}/matrices/simulate", new
        {
            subject_type = "purchase_order",
            matrix_id = matrix.Id(),
            attributes = new { amount = 5000, category = "it" },
        });
        Assert.Equal(HttpStatusCode.OK, simulated.StatusCode);
        var simulation = await DataAsync(simulated);
        Assert.Equal(2, simulation.GetProperty("tiers").GetArrayLength());
        Assert.True(simulation.GetProperty("used_default").GetBoolean());
        using var unmatched = await owner.PostJsonAsync($"{Root}/matrices/simulate", new { subject_type = "purchase_order", attributes = new { amount = "5000", category = "travel" } });
        Assert.True((await DataAsync(unmatched)).GetProperty("blocked").GetBoolean());
        using var unknown = await owner.PostJsonAsync($"{Root}/matrices/simulate", new { subject_type = "purchase_order", matrix_id = Guid.NewGuid(), attributes = new { amount = 1 } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        using var unreadable = await owner.PostJsonAsync($"{Root}/matrices/simulate", new { subject_type = "purchase_order", attributes = new { amount = "much", currency = "EURO" } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreadable.StatusCode);

        using var updated = await owner.PutAsJsonAsync($"{Root}/matrices/{matrix.Id()}", new
        {
            name = "Orders v2",
            subject_type = "purchase_order",
            fallback_approver = new { approver_type = "role", approver_value = "owner" },
        });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var changed = await DataAsync(updated);
        Assert.Equal("MX-PURCHASE_ORDER-1", changed.GetProperty("code").GetString());
        Assert.Equal(0, changed.GetProperty("tiers").GetArrayLength());
        using var reread = await owner.GetAtAsync($"{Root}/matrices/{matrix.Id()}");
        Assert.Equal("owner", (await DataAsync(reread)).GetProperty("fallback_approver").GetProperty("approver_value").GetString());

        using var deleted = await owner.DeleteAtAsync($"{Root}/matrices/{matrix.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var gone = await owner.GetAtAsync($"{Root}/matrices/{matrix.Id()}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task MatrixNodes_AskTheTiersInOrder_OrApproveSmallAmounts()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcTiers");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, requesterEmail) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(requesterEmail);
        var (_, adminEmail) = await factory.AddMemberAsync(world.Tenant, "second", TenantRoles.Admin);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var matrix = await owner.PostJsonAsync($"{Root}/matrices", new
        {
            name = "Two levels",
            subject_type = "purchase_order",
            tiers = new[]
            {
                new { tier_level = 1, approver_type = "user", approver_value = world.Owner.ToString() },
                new { tier_level = 2, approver_type = "role", approver_value = "admin" },
            },
        });
        var matrixId = (await DataAsync(matrix)).Id();
        _ = await DefineAsync(owner, "PO_TIERS", new { node_key = "manager", name = "Matrix", node_type = "approval", assignee_type = "matrix_sequential" });
        var order = await OrderAsync(owner, world);

        var instance = await StartedAsync(requester, "PO_TIERS", order);
        var first = Assert.Single(instance.GetProperty("steps").EnumerateArray()).GetProperty("id").GetString();

        // The later level was recorded with the step: deleting the matrix does not change the running approval.
        using var removed = await owner.DeleteAtAsync($"{Root}/matrices/{matrixId}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var one = await owner.PostJsonAsync($"{Root}/steps/{first}/decide", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.OK, one.StatusCode);
        var second = await PendingStepAsync(requester, instance.Id());
        using var two = await admin.PostJsonAsync($"{Root}/steps/{second}/decide", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.OK, two.StatusCode);
        Assert.Equal("approved", await StatusAsync(requester, instance.Id()));

        using var small = await owner.PostJsonAsync($"{Root}/matrices", new { name = "Small", subject_type = "purchase_order", auto_approve_below = 1_000_000_000 });
        Assert.Equal(HttpStatusCode.Created, small.StatusCode);
        var auto = await StartedAsync(requester, "PO_TIERS", await OrderAsync(owner, world));
        Assert.Equal("approved", auto.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Delegations_LetTheDelegateDecide_UntilRevoked()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcDelegation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (requesterId, requesterEmail) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(requesterEmail);
        var (deputyId, deputyEmail) = await factory.AddMemberAsync(world.Tenant, "deputy", TenantRoles.Member);
        using var deputy = await factory.CreateBearerClientAsync(deputyEmail);
        var from = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var to = DateTime.UtcNow.AddDays(7).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        object Delegate(Guid user, string scope = "procurement") => new { delegate_user_id = user, scope, starts_at = from, ends_at = to };

        using var self = await owner.PostJsonAsync($"{Root}/delegations", Delegate(world.Owner));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        using var outsider = await owner.PostJsonAsync($"{Root}/delegations", Delegate(Guid.NewGuid()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outsider.StatusCode);
        using var over = await owner.PostJsonAsync($"{Root}/delegations", new { delegate_user_id = deputyId, scope = "all", starts_at = "2020-01-01", ends_at = "2020-01-02" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, over.StatusCode);
        using var incomplete = await owner.PostJsonAsync($"{Root}/delegations", new { scope = "some", starts_at = to, ends_at = from });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);

        using var created = await owner.PostJsonAsync($"{Root}/delegations", Delegate(deputyId));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var delegation = await DataAsync(created);
        using var overlap = await owner.PostJsonAsync($"{Root}/delegations", Delegate(requesterId, "all"));
        Assert.Contains("workflow_delegation_overlap", await overlap.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        using var circular = await deputy.PostJsonAsync($"{Root}/delegations", Delegate(world.Owner));
        Assert.Contains("workflow_delegation_circular", await circular.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        using var listed = await deputy.GetAtAsync($"{Root}/delegations");
        Assert.Equal("active", Assert.Single((await DataAsync(listed)).EnumerateArray()).GetProperty("state").GetString());

        _ = await DefineAsync(owner, "PO_DELEGATE", DirectUser(world.Owner));
        var instance = await StartedAsync(requester, "PO_DELEGATE", await OrderAsync(owner, world));
        var step = instance.GetProperty("steps")[0].Id();
        using var tasks = await deputy.GetAtAsync($"{Root}/my-tasks?state=delegated");
        var task = Assert.Single((await DataAsync(tasks)).EnumerateArray());
        Assert.Equal(world.Owner.ToString(), task.GetProperty("via_delegation_from").GetString());
        using var count = await deputy.GetAtAsync($"{Root}/pending-count");
        Assert.Equal(1, (await DataAsync(count)).GetProperty("pending_count").GetInt32());
        Assert.Equal("pending", await StatusAsync(deputy, instance.Id()));
        using var decided = await deputy.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.OK, decided.StatusCode);
        var vote = await factory.InGlobalScopeAsync(db => db.Set<WorkflowApprovalDecision>().IgnoreQueryFilters().SingleAsync(d => d.WorkflowInstanceStepId == Guid.Parse(step)));
        Assert.Equal(deputyId, vote.UserId);
        Assert.Equal(world.Owner, vote.EffectiveUserId);

        using var notMine = await deputy.DeleteAtAsync($"{Root}/delegations/{delegation.Id()}");
        Assert.Equal(HttpStatusCode.NotFound, notMine.StatusCode);
        using var revoked = await owner.DeleteAtAsync($"{Root}/delegations/{delegation.Id()}");
        Assert.Equal(HttpStatusCode.OK, revoked.StatusCode);
        var next = await StartedAsync(requester, "PO_DELEGATE", await OrderAsync(owner, world));
        using var refused = await deputy.PostJsonAsync($"{Root}/steps/{next.GetProperty("steps")[0].Id()}/decide", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
    }

    [Fact]
    public async Task EscalationRules_RemindEscalateAndDecide()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcClock");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var (_, requesterEmail) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(requesterEmail);
        var (deputyId, _) = await factory.AddMemberAsync(world.Tenant, "deputy", TenantRoles.Member);
        var body = new
        {
            name = "Quick",
            reminder_hours = 1,
            escalation_hours = 2,
            escalate_to_type = "specific_user",
            escalate_to_id = deputyId.ToString(),
            auto_action = "auto_approve",
        };

        using var forbidden = await member.PostJsonAsync($"{Root}/escalation-rules", body);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var invalid = await owner.PostJsonAsync($"{Root}/escalation-rules", new { name = "Bad", reminder_hours = 2, escalation_hours = 1, escalate_to_type = "specific_role" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var stranger = await owner.PostJsonAsync($"{Root}/escalation-rules", new { name = "Bad", reminder_hours = 1, escalation_hours = 2, escalate_to_type = "specific_user", escalate_to_id = Guid.NewGuid().ToString() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        using var created = await owner.PostJsonAsync($"{Root}/escalation-rules", body);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var rule = (await DataAsync(created)).Id();
        using var updated = await owner.PutAsJsonAsync($"{Root}/escalation-rules/{rule}", body with { name = "Faster" });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        using var listed = await member.GetAtAsync($"{Root}/escalation-rules");
        Assert.Equal("Faster", Assert.Single((await DataAsync(listed)).EnumerateArray()).GetProperty("name").GetString());
        using var missing = await owner.PutAsJsonAsync($"{Root}/escalation-rules/{Guid.NewGuid()}", body);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        _ = await DefineAsync(owner, "PO_CLOCK", new { node_key = "manager", name = "Manager", node_type = "approval", assignee_type = "direct_user", assignee_id = world.Owner.ToString(), escalation_rule_id = rule });
        using var used = await owner.DeleteAtAsync($"{Root}/escalation-rules/{rule}");
        Assert.Equal(HttpStatusCode.Conflict, used.StatusCode);
        var instance = await StartedAsync(requester, "PO_CLOCK", await OrderAsync(owner, world));
        var step = Guid.Parse(instance.GetProperty("steps")[0].Id());
        var runner = factory.Services.GetRequiredService<WorkflowClockRunner>();

        DateTime? opened = DateTime.UtcNow.AddHours(-3);
        _ = await factory.InGlobalScopeAsync(db => db.Set<WorkflowInstanceStep>().IgnoreQueryFilters().Where(s => s.Id == step)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.CreatedAt, opened)));
        _ = await runner.RunAsync(default);
        var escalated = await StepAsync(step);
        Assert.NotNull(escalated.RemindedAt);
        Assert.Equal(deputyId, escalated.AssignedUserId);
        Assert.Equal(1, escalated.EscalationLevel);

        await ExpireAsync(step);
        _ = await runner.RunAsync(default);
        Assert.Equal(WorkflowStepStatuses.Approved, (await StepAsync(step)).Status);
        Assert.Equal("approved", await StatusAsync(requester, instance.Id()));
        using var verified = await owner.GetAtAsync($"{Root}/instances/{instance.Id()}/audit-trail/verify");
        Assert.True((await DataAsync(verified)).GetProperty("is_valid").GetBoolean());

        using var free = await owner.PostJsonAsync($"{Root}/escalation-rules", body with { name = "Unused" });
        using var deleted = await owner.DeleteAtAsync($"{Root}/escalation-rules/{(await DataAsync(free)).Id()}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task AStepNobodyDecidesInTime_ExpiresTheApproval()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfcExpire");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, requesterEmail) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(requesterEmail);
        _ = await DefineAsync(owner, "PO_EXPIRE", DirectUser(world.Owner));
        var instance = await StartedAsync(requester, "PO_EXPIRE", await OrderAsync(owner, world));
        var step = Guid.Parse(instance.GetProperty("steps")[0].Id());

        await ExpireAsync(step);
        _ = await factory.Services.GetRequiredService<WorkflowClockRunner>().RunAsync(default);

        Assert.Equal(WorkflowStepStatuses.TimedOut, (await StepAsync(step)).Status);
        Assert.Equal("expired", await StatusAsync(requester, instance.Id()));
    }

    private static object DirectUser(Guid user) =>
        new { node_key = "manager", name = "Manager", node_type = "approval", assignee_type = "direct_user", assignee_id = user.ToString() };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<string> OrderAsync(HttpClient client, PurchasesWorld world) =>
        (await client.CreatePurchaseOrderAsync(world.Supplier)).Id();

    private static async Task<JsonElement> StartedAsync(HttpClient client, string code, string order)
    {
        using var response = await client.PostJsonAsync($"{Root}/instances", new { workflow_code = code, approvable_type = "purchase_order", approvable_id = order });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await DataAsync(response);
    }

    private static async Task<string> StatusAsync(HttpClient client, string instance)
    {
        using var response = await client.GetAtAsync($"{Root}/instances/{instance}");
        return (await DataAsync(response)).GetProperty("status").GetString()!;
    }

    private static async Task<string> PendingStepAsync(HttpClient client, string instance)
    {
        using var response = await client.GetAtAsync($"{Root}/instances/{instance}");
        return (await DataAsync(response)).GetProperty("steps").EnumerateArray()
            .Single(s => string.Equals(s.GetProperty("status").GetString(), "pending", StringComparison.Ordinal))
            .Id();
    }

    private static async Task<string> DefineAsync(HttpClient client, string code, object approval)
    {
        using var response = await client.PostJsonAsync($"{Root}/definitions", new
        {
            code,
            name = "Order approval",
            target_entity_type = "purchase_order",
            publish = true,
            nodes = new[] { new { node_key = "start", name = "Start", node_type = "start" }, approval, new { node_key = "end", name = "End", node_type = "end" } },
            transitions = new[]
            {
                new { from = "start", to = "manager", action_trigger = "start" },
                new { from = "manager", to = "end", action_trigger = "approved" },
            },
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataAsync(response)).Id();
    }

    private Task<WorkflowInstanceStep> StepAsync(Guid id) =>
        factory.InGlobalScopeAsync(db => db.Set<WorkflowInstanceStep>().IgnoreQueryFilters().AsNoTracking().SingleAsync(s => s.Id == id));

    private async Task ExpireAsync(Guid step)
    {
        DateTime? past = DateTime.UtcNow.AddMinutes(-1);
        _ = await factory.InGlobalScopeAsync(db => db.Set<WorkflowInstanceStep>().IgnoreQueryFilters().Where(s => s.Id == step)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.DueAt, past)));
    }
}

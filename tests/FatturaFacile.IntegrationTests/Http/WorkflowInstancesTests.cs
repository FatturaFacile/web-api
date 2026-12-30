// <copyright file="WorkflowInstancesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Running approvals: start, inbox, decisions, closing and the audit chain.</summary>
/// <param name="factory">The API host.</param>
public sealed class WorkflowInstancesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/workflows";

    [Fact]
    public async Task Approval_RunsFromRequestToOutcome()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfiHappy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, email) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(email);
        _ = await DefineAsync(owner, "PO_HAPPY", DirectUser(world.Owner));
        var order = await OrderAsync(owner, world);

        using var started = await requester.PostJsonAsync($"{Root}/instances", Start("PO_HAPPY", order));
        Assert.Equal(HttpStatusCode.Created, started.StatusCode);
        var instance = await DataAsync(started);
        Assert.Equal("pending", instance.GetProperty("status").GetString());
        Assert.True(instance.GetProperty("context_snapshot").GetProperty("amount").GetDecimal() > 0);
        var step = instance.GetProperty("steps")[0].Id();

        using var again = await requester.PostJsonAsync($"{Root}/instances", Start("PO_HAPPY", order));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        using var count = await owner.GetAtAsync($"{Root}/pending-count");
        Assert.Equal(1, (await DataAsync(count)).GetProperty("pending_count").GetInt32());
        using var tasks = await owner.GetAtAsync($"{Root}/my-tasks?approvable_type=purchase_order&definition_code=PO_HAPPY");
        Assert.Equal(step, Assert.Single((await DataAsync(tasks)).EnumerateArray()).GetProperty("step_id").GetString());
        using var pending = await owner.GetAtAsync($"{Root}/my-pending");
        Assert.Single((await DataAsync(pending)).EnumerateArray());
        using var overdue = await owner.GetAtAsync($"{Root}/my-tasks?state=overdue");
        Assert.Empty((await DataAsync(overdue)).EnumerateArray());
        using var own = await requester.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);

        using var decided = await owner.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approve", idempotency_key = "vote-1" });
        Assert.Equal(HttpStatusCode.OK, decided.StatusCode);
        Assert.Equal("approved", (await DataAsync(decided)).GetProperty("status").GetString());
        using var replay = await owner.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approve", idempotency_key = "vote-1" });
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        using var twice = await owner.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Contains("workflow_step_already_decided", await twice.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var show = await requester.GetAtAsync($"{Root}/instances/{instance.Id()}");
        Assert.Equal("approved", (await DataAsync(show)).GetProperty("status").GetString());
        using var trail = await requester.GetAtAsync($"{Root}/instances/{instance.Id()}/audit-trail");
        Assert.True((await DataAsync(trail)).GetArrayLength() >= 4);
        using var verified = await owner.GetAtAsync($"{Root}/instances/{instance.Id()}/audit-trail/verify");
        Assert.True((await DataAsync(verified)).GetProperty("is_valid").GetBoolean());
        using var timeline = await owner.GetAtAsync($"{Root}/instances/{instance.Id()}/timeline");
        Assert.Equal(3, (await DataAsync(timeline)).GetArrayLength());
        using var history = await owner.GetAtAsync($"{Root}/my-history?decision=approved&from=2020-01-01&to=2100-01-01");
        Assert.Single((await DataAsync(history)).EnumerateArray());
        using var requests = await requester.GetAtAsync($"{Root}/my-requests?status=approved");
        Assert.Single((await DataAsync(requests)).EnumerateArray());
        using var list = await owner.GetAtAsync($"{Root}/instances?approvable_type=purchase_order&approvable_id={order}&status=approved");
        Assert.Single((await DataAsync(list)).EnumerateArray());
        using var types = await owner.GetAtAsync($"{Root}/subject-types");
        Assert.Equal(13, (await DataAsync(types)).GetArrayLength());
    }

    [Fact]
    public async Task Decisions_BelongToTheAssignee_AndCanBeHandedOver()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfiAssignee");
        var other = await factory.SeedPurchasesWorldAsync("WfiAssigneeOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (approverId, email) = await factory.AddMemberAsync(world.Tenant, "approver", TenantRoles.Admin);
        using var approver = await factory.CreateBearerClientAsync(email);
        _ = await DefineAsync(owner, "PO_ASSIGNEE", DirectUser(world.Owner));
        var order = await OrderAsync(owner, world);

        using var selfOnly = await owner.PostJsonAsync($"{Root}/instances", Start("PO_ASSIGNEE", order));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, selfOnly.StatusCode);
        using var started = await approver.PostJsonAsync($"{Root}/instances", Start("PO_ASSIGNEE", order));
        var instance = await DataAsync(started);
        var step = instance.GetProperty("steps")[0].Id();

        using var unassigned = await member.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approved" });
        Assert.Equal(HttpStatusCode.Forbidden, unassigned.StatusCode);
        using var foreign = await stranger.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approved" });
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        using var hidden = await stranger.GetAtAsync($"{Root}/instances/{instance.Id()}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        using var toInitiator = await owner.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "reassign", reassign_to_user_id = approverId });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, toInitiator.StatusCode);
        var (deputyId, deputyEmail) = await factory.AddMemberAsync(world.Tenant, "deputy", TenantRoles.Member);
        using var deputy = await factory.CreateBearerClientAsync(deputyEmail);
        using var reassigned = await owner.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "reassign", reassign_to_user_id = deputyId });
        Assert.Equal(HttpStatusCode.OK, reassigned.StatusCode);
        using var former = await owner.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "approved" });
        Assert.Equal(HttpStatusCode.Forbidden, former.StatusCode);

        using var silent = await deputy.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "reject" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, silent.StatusCode);
        using var rejected = await deputy.PostJsonAsync($"{Root}/steps/{step}/decide", new { decision = "reject", comment = "Too expensive" });
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        using var show = await approver.GetAtAsync($"{Root}/instances/{instance.Id()}");
        Assert.Equal("rejected", (await DataAsync(show)).GetProperty("status").GetString());
        using var timeline = await approver.GetAtAsync($"{Root}/instances/{instance.Id()}/timeline");
        Assert.Contains((await DataAsync(timeline)).EnumerateArray(), e => string.Equals(e.GetProperty("status").GetString(), "reassigned", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PendingRequests_CanBeClosed_AndKeepTheirDefinition()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfiClose");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, email) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await factory.CreateBearerClientAsync(email);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var definition = await DefineAsync(owner, "PO_CLOSE", DirectUser(world.Owner));
        var order = await OrderAsync(owner, world);

        var first = await StartedAsync(requester, "PO_CLOSE", order);
        using var blocked = await owner.DeleteAtAsync($"{Root}/definitions/{definition}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        using var notMine = await member.PostJsonAsync($"{Root}/instances/{first}/withdraw", new { });
        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);
        using var withdrawn = await requester.PostJsonAsync($"{Root}/instances/{first}/withdraw", new { });
        Assert.Equal("cancelled", (await DataAsync(withdrawn)).GetProperty("status").GetString());
        using var closed = await requester.PostJsonAsync($"{Root}/instances/{first}/cancel", new { });
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);

        var second = await StartedAsync(requester, "PO_CLOSE", order);
        using var unreasoned = await owner.PostJsonAsync($"{Root}/instances/{second}/cancel", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreasoned.StatusCode);
        using var cancelled = await owner.PostJsonAsync($"{Root}/instances/{second}/cancel", new { reason = "Duplicate" });
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);

        using var deleted = await owner.DeleteAtAsync($"{Root}/definitions/{definition}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var kept = await requester.GetAtAsync($"{Root}/instances/{second}");
        Assert.Equal("PO_CLOSE", (await DataAsync(kept)).GetProperty("workflow_code").GetString());
        using var missing = await owner.GetAtAsync($"{Root}/instances/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        using var unavailable = await requester.PostJsonAsync($"{Root}/instances", Start("PO_CLOSE", order));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unavailable.StatusCode);
    }

    [Fact]
    public async Task InvalidRequests_AreRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfiInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var path in new[] { "my-tasks?state=late", "my-history?from=yesterday", "my-requests?per_page=500" })
        {
            using var response = await owner.GetAtAsync($"{Root}/{path}");
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        using var missingDocument = await owner.PostJsonAsync($"{Root}/instances", Start("ANY", Guid.NewGuid().ToString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingDocument.StatusCode);
        using var anonymous = factory.CreateClient();
        using var unauthenticated = await anonymous.GetAtAsync($"{Root}/pending-count");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static object DirectUser(Guid user) =>
        new { node_key = "manager", name = "Manager", node_type = "approval", assignee_type = "direct_user", assignee_id = user.ToString() };

    private static object Start(string code, string order) => new { workflow_code = code, approvable_type = "purchase_order", approvable_id = order };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<string> OrderAsync(HttpClient client, PurchasesWorld world) =>
        (await client.CreatePurchaseOrderAsync(world.Supplier)).Id();

    private static async Task<string> StartedAsync(HttpClient client, string code, string order)
    {
        using var response = await client.PostJsonAsync($"{Root}/instances", Start(code, order));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataAsync(response)).Id();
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
}

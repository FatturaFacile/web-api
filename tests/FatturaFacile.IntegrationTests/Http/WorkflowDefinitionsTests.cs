// <copyright file="WorkflowDefinitionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The workflow definitions and their graph.</summary>
/// <param name="factory">The API host.</param>
public sealed class WorkflowDefinitionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/workflows/definitions";

    [Fact]
    public async Task CreateWithGraph_PublishesVersions_AndActivatesOnlyTheLatest()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfVersions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostJsonAsync(Root, Payload("CUSTOM_APPROVAL", publish: true));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var one = await DataAsync(first);
        Assert.Equal("published", one.GetProperty("status").GetString());
        Assert.True(one.GetProperty("is_active").GetBoolean());
        Assert.Equal(1, one.GetProperty("version").GetInt32());
        Assert.Equal(3, one.GetProperty("nodes").GetArrayLength());
        Assert.Equal(2, one.GetProperty("transitions").GetArrayLength());

        using var second = await client.PostJsonAsync(Root, Payload("CUSTOM_APPROVAL", publish: true));
        Assert.Equal(2, (await DataAsync(second)).GetProperty("version").GetInt32());

        using var active = await client.GetAtAsync($"{Root}?is_active=true&search=custom&target_entity_type=purchase_order");
        var row = Assert.Single((await DataAsync(active)).EnumerateArray());
        Assert.Equal(2, row.GetProperty("version").GetInt32());
        Assert.False(row.TryGetProperty("nodes", out _));

        using var reactivate = await client.PatchJsonAsync($"{Root}/{one.Id()}", new { is_active = true, code = "CUSTOM_APPROVAL" });
        Assert.Equal(HttpStatusCode.OK, reactivate.StatusCode);
        using var inactive = await client.GetAtAsync($"{Root}?is_active=false");
        Assert.Equal(2, Assert.Single((await DataAsync(inactive)).EnumerateArray()).GetProperty("version").GetInt32());

        using var values = await client.GetAtAsync($"{Root}?grid_values=code");
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Draft_IsBuiltStepByStep_ValidatedOnPublish_AndFrozen()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfStepwise");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostJsonAsync(Root, new { code = "STEPWISE", name = "Stepwise", target_entity_type = "project" });
        var id = (await DataAsync(created)).Id();
        var start = await AddNodeAsync(client, id, new { node_key = "start", name = "Start", node_type = "start", position_x = 40, position_y = 80 });
        var approval = await AddNodeAsync(client, id, new { node_key = "approval_1", name = "Approval", node_type = "approval" });
        var end = await AddNodeAsync(client, id, new { node_key = "end", name = "End", node_type = "end" });

        using var duplicate = await client.PostJsonAsync($"{Root}/{id}/nodes", new { node_key = "end", name = "Twice", node_type = "end" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var rename = await client.PatchJsonAsync($"{Root}/{id}/nodes/{end.Id()}", new { node_key = "start" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rename.StatusCode);
        Assert.Equal(40, start.GetProperty("position_x").GetInt32());

        using var link = await client.PostJsonAsync($"{Root}/{id}/transitions", new { from_node_id = start.Id(), to_node_id = approval.Id() });
        Assert.Equal("start", (await DataAsync(link)).GetProperty("action_trigger").GetString());
        using var self = await client.PostJsonAsync($"{Root}/{id}/transitions", new { from_node_id = start.Id(), to_node_id = start.Id() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);

        using var refused = await client.PostJsonAsync($"{Root}/{id}/publish", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Contains("needs an assignee", await refused.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var assign = await client.PutAtAsync(
            $"{Root}/{id}/nodes/{approval.Id()}",
            new { config = new { assignee_type = "direct_user", assignee_id = world.Owner.ToString(), timeout_hours = 24 } });
        var assigned = await DataAsync(assign);
        Assert.Equal(world.Owner.ToString(), assigned.GetProperty("assignee_id").GetString());
        Assert.Equal(24, assigned.GetProperty("timeout_hours").GetInt32());

        using var last = await client.PostJsonAsync($"{Root}/{id}/transitions", new { from_node_id = approval.Id(), to_node_id = end.Id(), label = "ok" });
        var transition = await DataAsync(last);
        using var changed = await client.PatchJsonAsync($"{Root}/{id}/transitions/{transition.Id()}", new { priority = 5, condition_rules = new[] { new { field = "amount", @operator = "gte", value = 0 } } });
        Assert.Equal(5, (await DataAsync(changed)).GetProperty("priority").GetInt32());

        using var stale = await client.SendAsync(Matching(HttpMethod.Put, $"{Root}/{id}", "\"99\"", new { name = "Stale" }));
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        using var early = await client.PatchJsonAsync($"{Root}/{id}", new { is_active = true });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        using var recode = await client.PatchJsonAsync($"{Root}/{id}", new { code = "OTHER" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, recode.StatusCode);

        using var published = await client.PostJsonAsync($"{Root}/{id}/publish", new { });
        Assert.Equal(HttpStatusCode.OK, published.StatusCode);
        var tag = published.Headers.ETag!.Tag;
        using var update = await client.SendAsync(Matching(HttpMethod.Put, $"{Root}/{id}", tag, new { name = "Renamed", is_active = false }));
        Assert.Equal("Renamed", (await DataAsync(update)).GetProperty("name").GetString());

        using var frozen = await client.PostJsonAsync($"{Root}/{id}/nodes", new { node_key = "extra", name = "Extra", node_type = "end" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        using var frozenLink = await client.DeleteAtAsync($"{Root}/{id}/transitions/{transition.Id()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozenLink.StatusCode);
    }

    [Fact]
    public async Task DeletingNodesTransitionsAndDefinitions_FreesKeysAndKeepsVersions()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostJsonAsync(Root, Payload("DRAFT_ONLY", publish: false));
        var definition = await DataAsync(created);
        var id = definition.Id();
        var node = definition.GetProperty("nodes")[1].Id();

        using var link = await client.DeleteAtAsync($"{Root}/{id}/transitions/{definition.GetProperty("transitions")[0].Id()}");
        Assert.Equal(HttpStatusCode.NoContent, link.StatusCode);
        using var removed = await client.DeleteAtAsync($"{Root}/{id}/nodes/{node}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var show = await client.GetAtAsync($"{Root}/{id}");
        Assert.Empty((await DataAsync(show)).GetProperty("transitions").EnumerateArray());
        _ = await AddNodeAsync(client, id, new { node_key = "manager", name = "Again", node_type = "approval" });

        using var missingNode = await client.DeleteAtAsync($"{Root}/{id}/nodes/{node}");
        Assert.Equal(HttpStatusCode.NotFound, missingNode.StatusCode);
        using var missingLink = await client.DeleteAtAsync($"{Root}/{id}/transitions/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missingLink.StatusCode);

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var gone = await client.GetAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        using var next = await client.PostJsonAsync(Root, Payload("DRAFT_ONLY", publish: false));
        Assert.Equal(2, (await DataAsync(next)).GetProperty("version").GetInt32());
    }

    [Fact]
    public async Task InvalidRequests_AreRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var body in new object[]
        {
            new { code = "bad code", name = "x", target_entity_type = "project" },
            new { code = "TYPES", name = 5, target_entity_type = "project", nodes = "none" },
            new
            {
                code = "STRANGER",
                name = "x",
                target_entity_type = "project",
                nodes = new[] { new { node_key = "a", name = "A", node_type = "approval", assignee_type = "direct_user", assignee_id = Guid.NewGuid().ToString() } },
            },
            new
            {
                code = "RULE",
                name = "x",
                target_entity_type = "project",
                nodes = new[] { new { node_key = "a", name = "A", node_type = "approval", escalation_rule_id = Guid.NewGuid() } },
            },
        })
        {
            using var response = await client.PostJsonAsync(Root, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    [Fact]
    public async Task MembersRead_OnlyAdministratorsWrite_AndCompaniesAreIsolated()
    {
        var world = await factory.SeedPurchasesWorldAsync("WfAccess");
        var other = await factory.SeedPurchasesWorldAsync("WfAccessOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var created = await owner.PostJsonAsync(Root, Payload("SHARED", publish: false));
        var id = (await DataAsync(created)).Id();

        using var read = await member.GetAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        using var write = await member.PostJsonAsync(Root, Payload("MEMBER", publish: false));
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        using var foreign = await stranger.GetAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        using var hijack = await stranger.PatchJsonAsync($"{Root}/{id}", new { name = "Hijack" });
        Assert.Equal(HttpStatusCode.NotFound, hijack.StatusCode);
        using var anonymous = factory.CreateClient();
        using var unauthenticated = await anonymous.GetAtAsync(Root);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static object Payload(string code, bool publish) => new
    {
        code,
        name = "Custom approval",
        target_entity_type = "purchase_order",
        publish,
        nodes = new object[]
        {
            new { node_key = "start", name = "Start", node_type = "start" },
            new { node_key = "manager", name = "Manager", node_type = "approval", approval_type = "single", assignee_type = "role", assignee_id = "admin" },
            new { node_key = "end", name = "End", node_type = "end" },
        },
        transitions = new[]
        {
            new { from = "start", to = "manager", action_trigger = "start" },
            new { from = "manager", to = "end", action_trigger = "approved" },
        },
    };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<JsonElement> AddNodeAsync(HttpClient client, string definition, object body)
    {
        using var response = await client.PostJsonAsync($"{Root}/{definition}/nodes", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await DataAsync(response);
    }

    private static HttpRequestMessage Matching(HttpMethod method, string path, string tag, object body)
    {
        var request = new HttpRequestMessage(method, path) { Content = System.Net.Http.Json.JsonContent.Create(body) };
        request.Headers.TryAddWithoutValidation("If-Match", tag);
        return request;
    }
}

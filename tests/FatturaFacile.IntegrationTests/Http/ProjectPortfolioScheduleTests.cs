// <copyright file="ProjectPortfolioScheduleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>WBS nodes, links and critical path of the project portfolio over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectPortfolioScheduleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/project-portfolio";

    /// <summary>Nodes are numbered, rolled up, moved and deleted together with their descendants.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Nodes_AreRolledUp_Moved_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PflNodes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = await ProjectAsync(client, "S-1");
        var nodes = $"{item}/wbs-nodes";

        var phase = await client.CreateAsync(nodes, new { title = "Phase", node_type = "Phase", assignee_id = world.Owner });
        var first = await client.CreateAsync(nodes, Work("First", phase.Id(), 10, "2026-01-05", "2026-01-09"));
        var second = await client.CreateAsync(nodes, Work("Second", phase.Id(), 30, "2026-01-12", "2026-01-16"));
        _ = await client.CreateAsync($"{item}/dependencies", new { predecessor_node_id = first.Id(), successor_node_id = second.Id() });
        using var changed = await client.PutAsJsonAsync($"{nodes}/{second.Id()}", new { percent_complete = 100, kanban_status = "done", description = "Done" });
        using var backwards = await client.PutAsJsonAsync($"{nodes}/{second.Id()}", new { end_date = "2026-01-01" });
        using var self = await client.PutAsJsonAsync($"{nodes}/{phase.Id()}", new { parent_node_id = phase.Id() });
        using var descendant = await client.PostAsJsonAsync($"{nodes}/{phase.Id()}/move", new { parent_node_id = first.Id() });
        using var invalid = await client.PostAsJsonAsync(nodes, new { node_type = "Other", duration_days = -1, percent_complete = 101 });
        using var foreignParent = await client.PostAsJsonAsync(nodes, Work("Lost", Guid.NewGuid().ToString(), 1, "2026-01-01", "2026-01-02"));
        var rolled = await TreeAsync(client, item);
        using var moved = await client.PostAsJsonAsync($"{nodes}/{second.Id()}/move", new { sort_order = 0 });
        using var deleted = await client.DeleteAtAsync($"{nodes}/{phase.Id()}");
        var left = await TreeAsync(client, item);
        using var gone = await client.DeleteAtAsync($"{nodes}/{phase.Id()}");

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        foreach (var response in new[] { backwards, self, descendant, invalid, foreignParent })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var parent = Node(rolled, phase.Id());
        Assert.Equal(40m, parent.GetProperty("planned_hours").GetDecimal());
        Assert.Equal(75m, parent.GetProperty("percent_complete").GetDecimal());
        Assert.Equal("2026-01-05", parent.GetProperty("start_date").GetString());
        Assert.Equal("2026-01-16", parent.GetProperty("end_date").GetString());
        Assert.Equal("1.2", Node(rolled, second.Id()).GetProperty("wbs_code").GetString());
        Assert.Equal(40m, rolled.GetProperty("project").GetProperty("planned_hours").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        var top = (await moved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, top.GetProperty("parent_node_id").ValueKind);
        Assert.Equal("1", top.GetProperty("wbs_code").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(1, left.GetProperty("nodes").GetArrayLength());
        Assert.Equal(0, left.GetProperty("dependencies").GetArrayLength());
        Assert.Equal(30m, left.GetProperty("project").GetProperty("planned_hours").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Links move the critical path, cycles are refused and other tenants see nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Links_DriveTheCriticalPath()
    {
        var world = await factory.SeedPurchasesWorldAsync("PflLinks");
        var other = await factory.SeedPurchasesWorldAsync("PflLinksOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var item = await ProjectAsync(client, "L-1");
        var elsewhere = await ProjectAsync(client, "L-2");
        var links = $"{item}/dependencies";
        var first = await client.CreateAsync($"{item}/wbs-nodes", new { title = "A", node_type = "WorkPackage", duration_days = 5 });
        var second = await client.CreateAsync($"{item}/wbs-nodes", new { title = "B", node_type = "WorkPackage", duration_days = 3 });
        var foreign = await client.CreateAsync($"{elsewhere}/wbs-nodes", new { title = "C", node_type = "Milestone" });

        var link = await client.CreateAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = second.Id() });
        using var cycle = await client.PostAsJsonAsync(links, new { predecessor_node_id = second.Id(), successor_node_id = first.Id() });
        using var duplicate = await client.PostAsJsonAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = second.Id() });
        using var same = await client.PostAsJsonAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = first.Id() });
        using var outside = await client.PostAsJsonAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = foreign.Id() });
        using var empty = await client.PostAsJsonAsync(links, new { });
        var linked = await TreeAsync(client, item);
        using var changed = await client.PutAsJsonAsync($"{links}/{link.Id()}", new { dependency_type = "SS", lag_days = 1 });
        using var invalid = await client.PutAsJsonAsync($"{links}/{link.Id()}", new { dependency_type = "XX", lag_days = 366 });
        var shifted = await TreeAsync(client, item);
        using var recalculated = await client.PostAsJsonAsync($"{item}/recalculate-cpm", new { });
        using var wrongProject = await client.DeleteAtAsync($"{elsewhere}/dependencies/{link.Id()}");
        using var wrongNode = await client.PutAsJsonAsync($"{item}/wbs-nodes/{foreign.Id()}", new { title = "x" });
        using var foreignRecalculation = await stranger.PostAsJsonAsync($"{item}/recalculate-cpm", new { });
        using var foreignLink = await stranger.PostAsJsonAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = second.Id() });
        using var deleted = await client.DeleteAtAsync($"{links}/{link.Id()}");
        var unlinked = await TreeAsync(client, item);

        foreach (var response in new[] { cycle, duplicate, same, outside, empty, invalid })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(1, linked.GetProperty("dependencies").GetArrayLength());
        Assert.Equal(5, Node(linked, second.Id()).GetProperty("early_start").GetInt32());
        Assert.True(Node(linked, first.Id()).GetProperty("is_critical").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(1, Node(shifted, second.Id()).GetProperty("early_start").GetInt32());
        Assert.Equal(HttpStatusCode.OK, recalculated.StatusCode);
        foreach (var response in new[] { wrongProject, wrongNode, foreignRecalculation, foreignLink })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(0, Node(unlinked, second.Id()).GetProperty("early_start").GetInt32());
    }

    private static object Work(string title, string parent, int hours, string start, string end) => new
    {
        title,
        node_type = "WorkPackage",
        parent_node_id = parent,
        planned_hours = hours,
        start_date = start,
        end_date = end,
    };

    private static async Task<string> ProjectAsync(HttpClient client, string code)
    {
        var project = await client.CreateAsync(Root, new { project_code = code, name = code, project_type = "ClientBillable", billing_model = "FixedPrice" });
        return $"{Root}/{project.Id()}";
    }

    private static async Task<JsonElement> TreeAsync(HttpClient client, string item)
    {
        using var response = await client.GetAtAsync(item);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static JsonElement Node(JsonElement tree, string id) =>
        tree.GetProperty("nodes").EnumerateArray().Single(n => string.Equals(n.GetProperty("id").GetString(), id, StringComparison.Ordinal));
}

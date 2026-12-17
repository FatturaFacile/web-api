// <copyright file="ProjectPlanningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Task links, assignments, milestones, schedule and WBS of a project over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectPlanningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";

    /// <summary>Tasks are linked and assigned, and the schedule follows the links.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tasks_AreLinked_Assigned_AndScheduled()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjLinks");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = $"{Projects}/{(await client.CreateAsync(Projects, Body(world, "L-1"))).Id()}";
        var first = await TaskAsync(client, project, "1", "2026-01-05", "2026-01-07");
        var second = await TaskAsync(client, project, "2", "2026-01-05", "2026-01-06");
        var links = $"{Projects}/tasks/{second}/dependencies";

        var link = await client.CreateAsync(links, new { predecessor_task_id = first, dependency_type = "finish_to_start", lag_days = 1 });
        using var duplicate = await client.PostAsJsonAsync(links, new { predecessor_task_id = first });
        using var self = await client.PostAsJsonAsync(links, new { predecessor_task_id = second });
        using var foreign = await client.PostAsJsonAsync(links, new { predecessor_task_id = Guid.NewGuid() });
        using var cycle = await client.PostAsJsonAsync($"{Projects}/tasks/{first}/dependencies", new { predecessor_task_id = second });
        using var invalid = await client.PostAsJsonAsync(links, new { dependency_type = "x", lag_days = 400 });
        using var denied = await member.PostAsJsonAsync(links, new { predecessor_task_id = first });
        var assignments = $"{Projects}/tasks/{first}/assignments";
        var assigned = await client.CreateAsync(assignments, new { user_id = world.Owner, allocated_hours = 8 });
        var again = await client.CreateAsync(assignments, new { user_id = world.Owner, allocated_hours = 12, role_description = "Lead" });
        using var outsider = await client.PostAsJsonAsync(assignments, new { user_id = Guid.NewGuid(), allocated_hours = 1 });
        using var noHours = await client.PostAsJsonAsync(assignments, new { user_id = world.Owner });
        using var path = await client.GetAtAsync($"{project}/critical-path");
        using var baseline = await client.PostAtAsync($"{project}/schedule/baseline");
        using var gantt = await client.GetAtAsync($"{project}/gantt");
        using var unassigned = await client.DeleteAtAsync($"{Projects}/task-assignments/{assigned.Id()}");
        using var unassignedAgain = await client.DeleteAtAsync($"{Projects}/task-assignments/{assigned.Id()}");
        using var unlinked = await client.DeleteAtAsync($"{Projects}/task-dependencies/{link.Id()}");
        using var unlinkedAgain = await client.DeleteAtAsync($"{Projects}/task-dependencies/{link.Id()}");

        foreach (var response in new[] { duplicate, self, foreign, cycle, invalid, outsider, noHours })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(assigned.Id(), again.Id());
        var schedule = (await path.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2026-01-01", schedule.GetProperty("project_start").GetString());
        Assert.Equal("2026-01-06", schedule.GetProperty("project_finish").GetString());
        Assert.Equal(6, schedule.GetProperty("duration_days").GetInt32());
        Assert.Equal(2, schedule.GetProperty("critical_path").GetArrayLength());
        Assert.Equal("2026-01-05", schedule.GetProperty("tasks").GetProperty(second).GetProperty("early_start").GetString());
        Assert.Equal(HttpStatusCode.OK, baseline.StatusCode);
        var chart = (await gantt.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2026-01-01", chart.GetProperty("baseline_start_date").GetString());
        Assert.Equal(2, chart.GetProperty("tasks").GetArrayLength());
        Assert.Equal(0, chart.GetProperty("tasks")[0].GetProperty("start_variance_days").GetInt32());
        Assert.Equal(HttpStatusCode.NoContent, unassigned.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unassignedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, unlinked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unlinkedAgain.StatusCode);
    }

    /// <summary>Milestones are added, changed and completed once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Milestones_AreAdded_Changed_AndCompleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjStones");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = $"{Projects}/{(await client.CreateAsync(Projects, Body(world, "M-1"))).Id()}";
        var milestones = $"{project}/milestones";

        var created = await client.CreateAsync(milestones, new { name = "Kickoff", milestone_date = "2026-02-01", billing_amount = 100.005 });
        var item = $"{Projects}/milestones/{created.Id()}";
        using var invalid = await client.PostAsJsonAsync(milestones, new { billing_percentage = 101 });
        using var foreignPhase = await client.PostAsJsonAsync(milestones, new { name = "x", milestone_date = "2026-02-01", project_phase_id = Guid.NewGuid() });
        using var changed = await client.PutAsJsonAsync(item, new { name = "Start" });
        using var completed = await client.PostAtAsync($"{item}/complete");
        using var twice = await client.PostAtAsync($"{item}/complete");
        using var missing = await client.PostAtAsync($"{Projects}/milestones/{Guid.NewGuid()}/complete");
        using var listed = await client.GetAtAsync(milestones);

        Assert.Equal(100.01m, created.GetProperty("billing_amount").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignPhase.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(["Start"], (await listed.ReadJsonAsync()).Strings("name"));
    }

    /// <summary>The WBS is built, moved and deleted with renumbered codes and rolled-up values.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task WbsNodes_AreAdded_Moved_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjWbs");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = $"{Projects}/{(await client.CreateAsync(Projects, Body(world, "W-1"))).Id()}";
        var nodes = $"{project}/wbs-nodes";

        var phase = await client.CreateAsync(nodes, new { title = "Phase", node_type = "Phase" });
        var work = await client.CreateAsync(nodes, new { title = "Work", parent_node_id = phase.Id(), planned_hours = 10, start_date = "2026-01-05", end_date = "2026-01-09", status = "done" });
        var gate = await client.CreateAsync(nodes, new { title = "Gate", node_type = "milestone", start_date = "2026-01-12" });
        using var invalid = await client.PostAsJsonAsync(nodes, new { node_type = "x", sort_order = 0 });
        using var backwards = await client.PostAsJsonAsync(nodes, new { title = "x", start_date = "2026-01-05", end_date = "2026-01-01" });
        using var underMilestone = await client.PostAsJsonAsync(nodes, new { title = "x", parent_node_id = gate.Id() });
        using var stranger = await client.PostAsJsonAsync(nodes, new { title = "x", assigned_user_id = Guid.NewGuid() });
        using var loop = await client.PutAsJsonAsync($"{nodes}/{phase.Id()}", new { parent_node_id = work.Id() });
        using var parentToMilestone = await client.PutAsJsonAsync($"{nodes}/{phase.Id()}", new { node_type = "milestone" });
        using var renamed = await client.PutAsJsonAsync($"{nodes}/{work.Id()}", new { title = "Build" });
        using var reordered = await client.PatchAsJsonAsync($"{nodes}/reorder", new { nodes = new[] { new { id = gate.Id(), sort_order = 1 } } });
        using var emptyReorder = await client.PatchAsJsonAsync($"{nodes}/reorder", new { nodes = Array.Empty<object>() });
        using var unknownMove = await client.PatchAsJsonAsync($"{nodes}/reorder", new { nodes = new[] { new { id = Guid.NewGuid() } } });
        using var deleted = await client.DeleteAtAsync($"{nodes}/{phase.Id()}");
        using var gone = await client.DeleteAtAsync($"{nodes}/{work.Id()}");

        Assert.Equal("1.1", work.GetProperty("wbs_code").GetString());
        Assert.Equal(100m, work.GetProperty("percent_complete").GetDecimal());
        foreach (var response in new[] { invalid, backwards, underMilestone, stranger, loop, parentToMilestone, emptyReorder, unknownMove })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        var order = (await reordered.ReadJsonAsync()).Strings("title");
        Assert.Equal(["Gate", "Phase", "Build"], order);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    private static async Task<string> TaskAsync(HttpClient client, string project, string number, string start, string end) =>
        (await client.CreateAsync($"{project}/tasks", new { task_number = number, title = "Task " + number, planned_start_date = start, planned_end_date = end })).Id();

    private static object Body(PurchasesWorld world, string number) => new
    {
        contact_id = world.Supplier,
        project_number = number,
        name = "Project " + number,
        project_type = "consulting",
        billing_method = "fixed_price",
        contract_value = 1000,
        planned_start_date = "2026-01-01",
        planned_end_date = "2026-12-31",
        project_manager_user_id = world.Owner,
    };
}

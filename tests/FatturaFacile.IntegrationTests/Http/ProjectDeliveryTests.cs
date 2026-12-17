// <copyright file="ProjectDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>WBS links, critical path, baselines, portfolio, templates and resources of the projects over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectDeliveryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";

    /// <summary>Links drive the schedule, the board and the chart; baselines show the slip.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Links_DriveSchedule_AndBaselines_ShowSlip()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjCpm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = $"{Projects}/{(await client.CreateAsync(Projects, Body(world, "C-1"))).Id()}";
        var nodes = $"{project}/wbs-nodes";
        var links = $"{project}/dependencies";
        using var empty = await client.PostAtAsync($"{project}/baselines");

        var phase = await client.CreateAsync(nodes, new { title = "Phase", node_type = "phase" });
        var first = await client.CreateAsync(nodes, new { title = "A", parent_node_id = phase.Id(), planned_hours = 8, start_date = "2026-01-05", end_date = "2026-01-06" });
        var second = await client.CreateAsync(nodes, new { title = "B", parent_node_id = phase.Id(), planned_hours = 4, start_date = "2026-01-05", end_date = "2026-01-05" });
        var baseline = await client.CreateAsync($"{project}/baselines", new { name = "Plan" });
        var link = await client.CreateAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = second.Id(), dependency_type = "fs" });
        using var duplicate = await client.PostAsJsonAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = second.Id() });
        using var cycle = await client.PostAsJsonAsync(links, new { predecessor_node_id = second.Id(), successor_node_id = first.Id() });
        using var self = await client.PostAsJsonAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = first.Id() });
        using var summary = await client.PostAsJsonAsync(links, new { predecessor_node_id = phase.Id(), successor_node_id = second.Id() });
        using var invalid = await client.PostAsJsonAsync(links, new { dependency_type = "x", lag_days = 4000 });
        using var denied = await member.PostAsJsonAsync(links, new { predecessor_node_id = first.Id(), successor_node_id = second.Id() });
        using var lagged = await client.PutAsJsonAsync($"{links}/{link.Id()}", new { lag_days = 1 });
        using var unknown = await client.PutAsJsonAsync($"{links}/{Guid.NewGuid()}", new { lag_days = 1 });
        using var recalculated = await client.PostAtAsync($"{project}/cpm/recalculate");
        using var kanban = await member.GetAtAsync($"{project}/kanban");
        using var listed = await member.GetAtAsync($"{project}/baselines");
        using var variance = await client.GetAtAsync($"{project}/baselines/{baseline.Id()}/variance");
        using var foreign = await client.GetAtAsync($"{project}/baselines/{Guid.NewGuid()}/variance");
        using var gantt = await client.GetAtAsync($"{project}/gantt?baseline_id={baseline.Id()}");
        using var badChart = await client.GetAtAsync($"{project}/gantt?baselineId=nope");
        using var removed = await client.DeleteAtAsync($"{links}/{link.Id()}");
        using var removedAgain = await client.DeleteAtAsync($"{links}/{link.Id()}");

        foreach (var response in new[] { empty, duplicate, cycle, self, summary, invalid })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lagged.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var schedule = (await recalculated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2026-01-08", schedule.GetProperty("project_finish").GetString());
        Assert.Equal(3, schedule.GetProperty("node_count").GetInt32());
        var board = (await kanban.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(6, board.GetArrayLength());
        Assert.Equal(2, board[1].GetProperty("count").GetInt32());
        Assert.Equal(["Plan"], (await listed.ReadJsonAsync()).Strings("name"));
        var slip = (await variance.ReadJsonAsync()).GetProperty("data").GetProperty("summary");
        Assert.Equal(2, slip.GetProperty("finish_variance_days").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        var chart = (await gantt.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, chart.GetProperty("nodes").GetArrayLength());
        Assert.Equal(1, chart.GetProperty("dependencies").GetArrayLength());
        Assert.Equal("Plan", chart.GetProperty("baseline").GetProperty("baseline").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NotFound, badChart.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
    }

    /// <summary>A captured template opens a project that shows up in the portfolio.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_OpenProjects_ListedInThePortfolio()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTemplates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var source = (await client.CreateAsync(Projects, Body(world, "T-1"))).Id();
        var templates = $"{Projects}/templates";
        using var noNodes = await client.PostAsJsonAsync(templates, new { code = "E", name = "Empty", source_project_id = source });
        _ = await client.CreateAsync($"{Projects}/{source}/wbs-nodes", new { title = "Work", planned_hours = 5, start_date = "2026-01-05", end_date = "2026-01-06" });

        var captured = await client.CreateAsync(templates, new { code = "C", name = "Captured", source_project_id = source });
        var written = await client.CreateAsync(templates, new
        {
            code = "W",
            name = "Written",
            structure = new
            {
                nodes = new[] { new { title = "Phase", children = new object[] { new { @ref = "a", title = "A", duration_days = 2 }, new { @ref = "b", title = "B", node_type = "milestone" } } } },
                dependencies = new[] { new { predecessor = "a", successor = "b" } },
            },
        });
        using var taken = await client.PostAsJsonAsync(templates, new { code = "W", name = "x", source_project_id = source });
        using var broken = await client.PostAsJsonAsync(templates, new { code = "B", name = "x", structure = new { nodes = new[] { new { title = string.Empty } } } });
        using var denied = await member.PostAsJsonAsync(templates, new { code = "D", name = "x", source_project_id = source });
        using var listed = await member.GetAtAsync(templates);
        var from = $"{Projects}/from-template";
        var opened = await client.CreateAsync(from, Order(world, written.Id(), "T-2"));
        using var repeated = await client.PostAsJsonAsync(from, Order(world, written.Id(), "T-2"));
        using var noTemplate = await client.PostAsJsonAsync(from, Order(world, Guid.NewGuid().ToString(), "T-3"));
        using var gantt = await client.GetAtAsync($"{Projects}/{opened.Id()}/gantt");
        using var portfolio = await member.GetAtAsync($"{Projects}/portfolio?search=t-&status=draft,active&from=2026-01-01&to=2026-12-31");
        using var grouped = await client.GetAtAsync($"{Projects}/portfolio?portfolio_id={Guid.NewGuid()}");
        using var deleted = await client.DeleteAtAsync($"{templates}/{captured.Id()}");
        using var deletedAgain = await client.DeleteAtAsync($"{templates}/{captured.Id()}");

        foreach (var response in new[] { noNodes, taken, broken, repeated, noTemplate })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(["Captured", "Written"], (await listed.ReadJsonAsync()).Strings("name"));
        Assert.Equal("Written", opened.GetProperty("name").GetString());
        var chart = (await gantt.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, chart.GetProperty("nodes").GetArrayLength());
        Assert.Equal(1, chart.GetProperty("dependencies").GetArrayLength());
        var page = await portfolio.ReadJsonAsync();
        var kpis = page.GetProperty("meta").GetProperty("kpis");
        Assert.Equal(2, kpis.GetProperty("project_count").GetInt32());
        Assert.Equal(5m, kpis.GetProperty("planned_hours").GetDecimal());
        Assert.Equal(0, (await grouped.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
    }

    /// <summary>Managers set rates and capacity of members.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Resources_AreSetByManagers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjPeople");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var resources = $"{Projects}/resources";
        var path = $"{resources}/{world.Owner}";

        using var created = await client.PutAsJsonAsync(path, new { internal_hourly_cost = 40, billing_hourly_rate = 90, weekly_capacity_hours = 40 });
        using var changed = await client.PutAsJsonAsync(path, new { name = "Lead", internal_hourly_cost = 45, billing_hourly_rate = 95, is_active = false });
        using var invalid = await client.PutAsJsonAsync(path, new { weekly_capacity_hours = 200 });
        using var stranger = await client.PutAsJsonAsync($"{resources}/{Guid.NewGuid()}", new { internal_hourly_cost = 1, billing_hourly_rate = 1 });
        using var denied = await member.PutAsJsonAsync(path, new { internal_hourly_cost = 1, billing_hourly_rate = 1 });
        using var listed = await member.GetAtAsync(resources);

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var row = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(40m, row.GetProperty("weekly_capacity_hours").GetDecimal());
        Assert.False(row.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(["Lead"], (await listed.ReadJsonAsync()).Strings("name"));
    }

    private static object Order(PurchasesWorld world, string template, string number) => new
    {
        template_id = template,
        contact_id = world.Supplier,
        project_number = number,
        project_type = "consulting",
        billing_method = "fixed_price",
        planned_start_date = "2026-02-02",
        project_manager_user_id = world.Owner,
    };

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

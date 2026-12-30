// <copyright file="ProjectEvmCapacityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Earned value, resource capacity and the removal of rate cards over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectEvmCapacityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";

    /// <summary>The earned value is computed from the approved budget, the tasks and the costs, and kept as the snapshot of the day.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Evm_IsRecalculatedAndKeptAsSnapshot()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjEvm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "V-1");
        var budget = $"{Projects}/{project}/budget";

        using var noBudget = await client.PostAtAsync($"{Projects}/{project}/recalculate-evm");
        var summary = await DataAsync(noBudget);
        _ = await client.CreateAsync(budget, new { total_revenue_budget = 1000, labour_budget = 400, expense_budget = 100, lines = new[] { new { cost_category = "labour", description = "Dev", planned_quantity = 4, planned_unit_cost = 100 } } });
        using var approved = await client.PostAtAsync($"{budget}/approve");
        using var expense = await client.PostAsJsonAsync($"{Projects}/{project}/costs", new { cost_category = "material", cost_source_type = "manual", cost_source_id = Guid.NewGuid(), quantity = 1, unit_cost = 100, incurred_date = "2026-01-10" });
        _ = await client.CreateAsync($"{Projects}/{project}/tasks", new { task_number = "T-1", title = "Work", name = "Work", planned_start_date = "2026-01-01", planned_end_date = "2026-12-31", estimated_hours = 10 });
        using var denied = await member.PostAtAsync($"{Projects}/{project}/recalculate-evm");
        using var missing = await client.PostAtAsync($"{Projects}/{Guid.NewGuid()}/recalculate-evm");
        using var recalculated = await client.PostAtAsync($"{Projects}/{project}/recalculate-evm");
        using var again = await client.PostAtAsync($"{Projects}/{project}/recalculate-evm");
        using var snapshots = await client.GetAtAsync($"{Projects}/{project}/evm-snapshots");
        using var unknown = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/evm-snapshots");

        Assert.Equal(0m, summary.GetProperty("budget_at_completion").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Created, expense.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var figures = await DataAsync(recalculated);
        Assert.Equal(500m, figures.GetProperty("budget_at_completion").GetDecimal());
        Assert.Equal(100m, figures.GetProperty("total_actual_cost").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var rows = await DataAsync(snapshots);
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal(500m, rows[0].GetProperty("budget_at_completion").GetDecimal());
        Assert.Equal(100m, rows[0].GetProperty("actual_cost").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>The load of a person is the hours of their open tasks spread over the working days, against their capacity.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Capacity_ReportsOverAllocatedWeeks()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjCapacity");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        // The header declares the caller, which leaves the "user_id" query parameter free for the capacity filter
        client.DefaultRequestHeaders.Add("X-User-Id", world.Owner.ToString());
        var project = await ProjectAsync(client, world, "V-2");
        var task = (await client.CreateAsync($"{Projects}/{project}/tasks", new { task_number = "T-1", name = "Work", title = "Work", planned_start_date = "2026-01-05", planned_end_date = "2026-01-09" })).Id();
        var assigned = await client.CreateAsync($"{Projects}/tasks/{task}/assignments", new { user_id = world.Owner, allocated_hours = 50 });
        var path = $"{Projects}/resource-capacity";

        using var noWindow = await client.GetAtAsync(path);
        using var backwards = await client.GetAtAsync($"{path}?from=2026-02-01&to=2026-01-01");
        using var tooLong = await client.GetAtAsync($"{path}?from=2026-01-01&to=2026-12-31");
        using var badDate = await client.GetAtAsync($"{path}?from=soon&to=2026-01-01");
        using var stranger = await client.GetAtAsync($"{path}?from=2026-01-05&to=2026-01-18&user_id={Guid.NewGuid()}");
        using var malformed = await client.GetAtAsync($"{path}?from=2026-01-05&to=2026-01-18&user_id=nobody");
        using var report = await client.GetAtAsync($"{path}?from=2026-01-05&to=2026-01-18");
        using var profile = await client.PutAsJsonAsync($"{Projects}/resources/{world.Owner}", new { internal_hourly_cost = 30, billing_hourly_rate = 50, weekly_capacity_hours = 60 });
        using var own = await client.GetAtAsync($"{path}?from=2026-01-05&to=2026-01-18&user_id={world.Owner}");
        using var quiet = await client.GetAtAsync($"{path}?from=2026-03-02&to=2026-03-08&user_id={world.Owner}");

        Assert.NotEqual(JsonValueKind.Undefined, assigned.ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWindow.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        var people = await DataAsync(report);
        Assert.Equal(1, people.GetArrayLength());
        Assert.Equal("default", people[0].GetProperty("capacity_source").GetString());
        Assert.Equal(2, people[0].GetProperty("weeks").GetArrayLength());
        Assert.Equal("2026-W02", people[0].GetProperty("weeks")[0].GetProperty("week").GetString());
        Assert.Equal(50m, people[0].GetProperty("weeks")[0].GetProperty("allocated_hours").GetDecimal());
        Assert.True(people[0].GetProperty("weeks")[0].GetProperty("is_over_allocated").GetBoolean());
        Assert.Equal(1, people[0].GetProperty("over_allocated_weeks").GetInt32());
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        var withProfile = (await DataAsync(own))[0];
        Assert.Equal("resource_profile", withProfile.GetProperty("capacity_source").GetString());
        Assert.Equal(0, withProfile.GetProperty("over_allocated_weeks").GetInt32());
        Assert.Equal(10m, withProfile.GetProperty("weeks")[0].GetProperty("available_hours").GetDecimal());
        Assert.Equal(0m, (await DataAsync(quiet))[0].GetProperty("weeks")[0].GetProperty("allocated_hours").GetDecimal());
    }

    /// <summary>A rate card is removed by the managers, and a card of a project by its project manager.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RateCard_IsDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjRateDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "V-3");
        var company = (await client.CreateAsync("/api/v1/projects/rate-cards", new { user_id = world.Owner, cost_rate = 30, bill_rate = 50 })).Id();
        var scoped = (await client.CreateAsync("/api/v1/projects/rate-cards", new { project_id = project, user_id = world.Owner, cost_rate = 31, bill_rate = 51 })).Id();

        using var denied = await member.DeleteAtAsync($"/api/v1/projects/rate-cards/{company}");
        using var deniedScoped = await member.DeleteAtAsync($"/api/v1/projects/rate-cards/{scoped}");
        using var removed = await client.DeleteAtAsync($"/api/v1/projects/rate-cards/{company}");
        using var removedScoped = await client.DeleteAtAsync($"/api/v1/projects/rate-cards/{scoped}");
        using var twice = await client.DeleteAtAsync($"/api/v1/projects/rate-cards/{company}");
        using var listed = await client.GetAtAsync("/api/v1/projects/rate-cards");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedScoped.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removedScoped.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, twice.StatusCode);
        Assert.Equal(0, (await DataAsync(listed)).GetArrayLength());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.StatusCode.ToString());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<Guid> ProjectAsync(HttpClient client, PurchasesWorld world, string number) => Guid.Parse((await client.CreateAsync(Projects, new
    {
        contact_id = world.Supplier,
        project_number = number,
        name = "Project " + number,
        project_type = "consulting",
        billing_method = "time_and_materials",
        contract_value = 1000,
        planned_start_date = "2026-01-01",
        planned_end_date = "2026-12-31",
        project_manager_user_id = world.Owner,
    })).Id());
}

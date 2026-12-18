// <copyright file="ProjectTimeEntryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Hours logged one by one, the project timer and rate cards over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectTimeEntryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";
    private const string Sheets = "/api/v1/projects/timesheets";
    private const string Timer = "/api/v1/projects/timesheets/timer";
    private const string Rates = "/api/v1/projects/rate-cards";

    /// <summary>An entry is logged, corrected, rejected, resubmitted and approved; then nothing can change it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Entry_IsCorrectedApprovedAndLocked()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjEntries");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "E-1");
        var task = Guid.Parse((await client.CreateAsync($"{Projects}/{project}/tasks", new { title = "Analysis", task_number = "A-1", planned_start_date = "2026-01-01", planned_end_date = "2026-01-31" })).Id());

        using var unpriced = await client.PostAsJsonAsync($"{Projects}/{project}/timesheets", new { work_date = "2026-01-05", hours_worked = 4 });
        using var card = await client.PostAsJsonAsync(Rates, new { user_id = world.Owner, cost_rate = 30, bill_rate = 50 });
        using var overlap = await client.PostAsJsonAsync(Rates, new { user_id = world.Owner, cost_rate = 31, bill_rate = 51 });
        using var nobody = await client.PostAsJsonAsync(Rates, new { cost_rate = 1, bill_rate = 1 });
        using var cards = await client.GetAtAsync($"{Rates}?user_id={world.Owner}");
        using var logged = await client.PostAsJsonAsync($"{Projects}/{project}/timesheets", new { work_date = "2026-01-05", hours_worked = 4, task_id = task });
        var entry = await CreatedAsync(logged);
        var id = entry.GetProperty("id").GetGuid();
        using var overtime = await client.PutAsJsonAsync($"{Sheets}/{id}", new { overtime_hours = 5 });
        using var tooMuch = await client.PostAsJsonAsync($"{Projects}/{project}/timesheets", new { work_date = "2026-01-05", hours_worked = 21 });
        using var updated = await client.PutAsJsonAsync($"{Sheets}/{id}", new { hours_worked = 6, work_summary = "Done" });
        using var early = await client.PostAtAsync($"{Sheets}/{id}/approve");
        using var submitted = await client.PostAtAsync($"{Sheets}/{id}/submit");
        using var sent = await client.PutAsJsonAsync($"{Sheets}/{id}", new { hours_worked = 1 });
        using var noReason = await client.PostAtAsync($"{Sheets}/{id}/reject");
        using var rejected = await client.PostAtAsync($"{Sheets}/{id}/reject", new { reason = "wrong day" });
        using var again = await client.PostAtAsync($"{Sheets}/{id}/submit");
        using var approved = await client.PostAtAsync($"{Sheets}/{id}/approve");
        using var locked = await client.DeleteAtAsync($"{Sheets}/{id}");
        using var keptTask = await client.DeleteAtAsync($"{Projects}/tasks/{task}");
        using var keptProject = await client.DeleteAtAsync($"{Projects}/{project}");
        using var listed = await client.GetAtAsync($"{Projects}/{project}/timesheets?status=approved&from=2026-01-01&to=2026-01-31&user_id={world.Owner}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unpriced.StatusCode);
        Assert.Equal(HttpStatusCode.Created, card.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlap.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nobody.StatusCode);
        Assert.Equal(1, (await DataAsync(cards)).GetArrayLength());
        Assert.Equal(200m, entry.GetProperty("total_charge").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overtime.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(180m, (await DataAsync(updated)).GetProperty("total_cost").GetDecimal());
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal("submitted", (await DataAsync(submitted)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, sent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("rejected", (await DataAsync(rejected)).GetProperty("status").GetString());
        Assert.Equal("submitted", (await DataAsync(again)).GetProperty("status").GetString());
        Assert.True((await DataAsync(approved)).GetProperty("is_locked").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, keptTask.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, keptProject.StatusCode);
        Assert.Equal(1, (await DataAsync(listed)).GetArrayLength());
    }

    /// <summary>Grid entries follow the week: hours cannot be added to a submitted week nor decided one by one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Week_RulesApplyToSingleEntries()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjEntryWeeks");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "W-1");
        using var card = await client.PostAsJsonAsync(Rates, new { user_id = world.Owner, cost_rate = 30, bill_rate = 50 });
        using var saved = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 3));
        var id = (await DataAsync(saved)).GetProperty("rows")[0].GetProperty("cells").GetProperty("2026-01-05").GetProperty("entry_id").GetGuid();
        using var apart = await client.PostAsJsonAsync($"{Projects}/{project}/timesheets", new { work_date = "2026-01-05", hours_worked = 2, submit = true, is_billable = true, activity = "x" });
        using var echoed = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 5));
        using var below = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 1));
        using var foreign = await member.DeleteAtAsync($"{Sheets}/{id}");
        using var forOther = await member.PostAsJsonAsync($"{Projects}/{project}/timesheets", new { user_id = world.Owner, work_date = "2026-01-05", hours_worked = 1 });
        using var week = await client.PostAsJsonAsync($"{Sheets}/periods/submit", new { week_iso = "2026-W02", acknowledge_discrepancy = true });
        using var late = await client.PostAsJsonAsync($"{Projects}/{project}/timesheets", new { work_date = "2026-01-06", hours_worked = 1 });
        using var single = await client.PostAtAsync($"{Sheets}/{id}/approve");
        using var back = await client.PostAtAsync($"{Sheets}/{id}/reject", new { reason = "not here" });
        using var missing = await client.PostAtAsync($"{Sheets}/{Guid.NewGuid()}/submit");

        Assert.Equal(HttpStatusCode.Created, apart.StatusCode);
        Assert.Equal(5m, (await DataAsync(echoed)).GetProperty("totals").GetProperty("total").GetDecimal());
        Assert.Equal(HttpStatusCode.Conflict, below.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forOther.StatusCode);
        Assert.Equal(HttpStatusCode.OK, week.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, single.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, back.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>One timer per person: starting another logs the first, stopping adds to the week.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Timer_IsPausedResumedLoggedAndDiscarded()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTimer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "C-1");
        using var card = await client.PostAsJsonAsync(Rates, new { project_id = project, user_id = world.Owner, cost_rate = 30, bill_rate = 50 });
        var start = new { project_id = project, activity_type_code = "DEVELOPMENT", is_billable = true };

        using var none = await client.PostAtAsync($"{Timer}/pause");
        using var idle = await client.GetAtAsync(Timer);
        using var unknown = await client.PostAsJsonAsync($"{Timer}/start", new { project_id = project, activity_type_code = "NAP", is_billable = true });
        using var started = await client.PostAsJsonAsync($"{Timer}/start", start);
        using var notPaused = await client.PostAtAsync($"{Timer}/resume");
        using var paused = await client.PostAtAsync($"{Timer}/pause");
        using var twice = await client.PostAtAsync($"{Timer}/pause");
        using var resumed = await client.PostAtAsync($"{Timer}/resume");
        using var restarted = await client.PostAsJsonAsync($"{Timer}/start", start);
        using var stopped = await client.PostAtAsync($"{Timer}/stop");
        using var third = await client.PostAsJsonAsync($"{Timer}/start", start);
        using var discarded = await client.DeleteAtAsync(Timer);
        using var gone = await client.DeleteAtAsync(Timer);

        Assert.Equal(HttpStatusCode.Conflict, none.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await DataAsync(idle)).ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal("DEVELOPMENT", (await CreatedAsync(started)).GetProperty("activity_type_code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, notPaused.StatusCode);
        Assert.True((await DataAsync(paused)).GetProperty("is_paused").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.False((await DataAsync(resumed)).GetProperty("is_paused").GetBoolean());
        Assert.Equal(0.02m, (await CreatedAsync(restarted)).GetProperty("stopped_entry").GetProperty("hours_worked").GetDecimal());
        Assert.Equal(0.04m, (await DataAsync(stopped)).GetProperty("entry").GetProperty("hours_worked").GetDecimal());
        Assert.Equal(HttpStatusCode.Created, third.StatusCode);
        Assert.Equal(HttpStatusCode.OK, discarded.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, gone.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<JsonElement> CreatedAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static object Matrix(Guid project, decimal hours) => new
    {
        week_iso = "2026-W02",
        rows = new[]
        {
            new
            {
                project_id = project,
                activity_type_code = "GENERAL",
                is_billable = true,
                cells = new Dictionary<string, object>(StringComparer.Ordinal) { ["2026-01-05"] = new { hours, description = "Work" } },
            },
        },
    };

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

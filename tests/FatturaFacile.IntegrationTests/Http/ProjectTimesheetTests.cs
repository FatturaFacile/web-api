// <copyright file="ProjectTimesheetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Weekly timesheets, their two approvals and the billing queue over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectTimesheetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";
    private const string Sheets = "/api/v1/projects/timesheets";
    private const string Week = "2026-W02";

    /// <summary>A week is logged, submitted, approved on both levels, billed and locked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Week_IsLoggedApprovedAndLocked()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTimesheets");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "T-1");

        using var unpriced = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 8));
        using var resource = await client.PutAsJsonAsync($"{Projects}/resources/{world.Owner}", Resource());
        using var saved = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 8));
        using var tooMuch = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 25));
        using var copied = await client.PostAsJsonAsync($"{Sheets}/matrix/copy-previous", new { week_iso = "2026-W03", include_hours = true });
        using var unconfirmed = await client.PostAsJsonAsync($"{Sheets}/periods/submit", new { week_iso = Week });
        using var submitted = await client.PostAsJsonAsync($"{Sheets}/periods/submit", new { week_iso = Week, acknowledge_discrepancy = true, discrepancy_note = "Off site" });
        using var changed = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 4));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unpriced.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resource.StatusCode);
        var grid = await DataAsync(saved);
        Assert.Equal(8m, grid.GetProperty("totals").GetProperty("total").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(8m, (await DataAsync(copied)).GetProperty("totals").GetProperty("total").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfirmed.StatusCode);
        var period = (await DataAsync(submitted)).GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.Conflict, changed.StatusCode);

        using var inbox = await client.GetAtAsync($"{Sheets}/approvals/inbox");
        var waiting = await DataAsync(inbox);
        var entry = waiting.GetProperty("pm").GetProperty("entries")[0].GetProperty("entry_id").GetGuid();
        Assert.Equal(1, waiting.GetProperty("line_manager").GetProperty("periods").GetArrayLength());

        using var early = await client.PostAtAsync($"{Sheets}/periods/{period}/lock");
        using var line = await client.PostAtAsync($"{Sheets}/periods/approve", new { period_ids = new[] { period } });
        using var manager = await client.PostAtAsync($"{Sheets}/entries/{entry}/pm-approve");
        using var twice = await client.PostAtAsync($"{Sheets}/entries/{entry}/pm-approve");
        using var again = await client.PostAtAsync($"{Sheets}/periods/{period}/approve");
        using var late = await client.PostAtAsync($"{Sheets}/periods/{period}/reject", new { reason = "too late" });
        using var queue = await client.GetAtAsync($"{Sheets}/unbilled?project_id={project}&up_to=2026-12-31");
        using var locked = await client.PostAtAsync($"{Sheets}/periods/{period}/lock");
        using var kept = await client.DeleteAtAsync($"{Projects}/{project}");

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(1, (await DataAsync(line)).GetProperty("approved").GetInt32());
        Assert.Equal(1, (await DataAsync(manager)).GetProperty("approved").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
        Assert.Equal(400m, (await DataAsync(queue)).GetProperty("totals").GetProperty("amount").GetDecimal());
        Assert.Equal("Locked", (await DataAsync(locked)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, kept.StatusCode);
    }

    /// <summary>A rejected week goes back to its author; pickers, reconciliation and rights answer.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Week_IsSentBack_AndOthersAreRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTimesheetBack");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "R-1");
        using var resource = await client.PutAsJsonAsync($"{Projects}/resources/{world.Owner}", Resource());
        using var saved = await client.PutAsJsonAsync($"{Sheets}/matrix", Matrix(project, 6));
        using var submitted = await client.PostAsJsonAsync($"{Sheets}/periods/submit", new { week_iso = Week, acknowledge_discrepancy = true });
        var period = (await DataAsync(submitted)).GetProperty("id").GetGuid();
        using var inbox = await client.GetAtAsync($"{Sheets}/approvals/inbox?scope=pm");
        var entry = (await DataAsync(inbox)).GetProperty("pm").GetProperty("entries")[0].GetProperty("entry_id").GetGuid();

        using var options = await client.GetAtAsync($"{Sheets}/options");
        using var reconciliation = await client.GetAtAsync($"{Sheets}/reconciliation?from=2026-01-05&to=2026-01-11");
        using var reversed = await client.GetAtAsync($"{Sheets}/reconciliation?from=2026-01-05&to=2026-01-01");
        using var noWeek = await client.GetAtAsync($"{Sheets}/matrix");
        using var other = await member.GetAtAsync($"{Sheets}/matrix?week={Week}&employee_id={world.Owner}");
        using var denied = await member.GetAtAsync($"{Sheets}/unbilled");
        using var noReason = await client.PostAtAsync($"{Sheets}/entries/{entry}/pm-reject");
        using var rejected = await client.PostAtAsync($"{Sheets}/entries/{entry}/pm-reject", new { reason = "wrong project" });
        using var unknown = await client.PostAtAsync($"{Sheets}/entries/{Guid.NewGuid()}/pm-approve");
        using var missing = await client.PostAtAsync($"{Sheets}/periods/{Guid.NewGuid()}/approve");
        using var none = await client.PostAtAsync($"{Sheets}/entries/pm-approve", new { entry_ids = Array.Empty<Guid>() });
        using var reopened = await client.GetAtAsync($"{Sheets}/matrix?week={Week}");

        Assert.Equal(1, (await DataAsync(options)).GetProperty("projects").GetArrayLength());
        Assert.Equal(7, (await DataAsync(reconciliation)).GetProperty("days").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWeek.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("Rejected", (await DataAsync(rejected)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await DataAsync(reopened)).GetProperty("period").GetProperty("is_editable").GetBoolean());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static object Resource() => new { name = "Dev", internal_hourly_cost = 30, billing_hourly_rate = 50 };

    private static object Matrix(Guid project, decimal hours) => new
    {
        week_iso = Week,
        rows = new[]
        {
            new
            {
                project_id = project,
                activity_type_code = "DEVELOPMENT",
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

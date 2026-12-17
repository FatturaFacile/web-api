// <copyright file="ProjectManagementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Project master data, lifecycle, audit trail and tasks over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectManagementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";

    /// <summary>A project is opened, listed, changed, moved through its lifecycle and audited.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Projects_AreOpened_Changed_AndMovedThroughTheLifecycle()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjMaster");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var created = await client.CreateAsync(Projects, Body(world, "P-1", phases: new[] { new { name = "Design" } }, milestones: new[] { new { name = "Kickoff", milestone_date = "2026-02-01", billing_amount = 100 } }));
        var item = $"{Projects}/{created.Id()}";
        using var invalid = await client.PostAsJsonAsync(Projects, new { project_type = "x", cup_code = "short", working_days_mask = "0000000", portfolio_id = Guid.NewGuid(), contact_id = Guid.NewGuid(), phases = new[] { new { sequence_order = 0 } }, milestones = new[] { new { billing_percentage = 101 } } });
        using var duplicate = await client.PostAsJsonAsync(Projects, Body(world, "P-1"));
        using var denied = await member.PostAsJsonAsync(Projects, Body(world, "P-2"));
        using var readOnly = await reader.PostAtAsync($"{item}/start");
        using var listed = await reader.GetAtAsync($"{Projects}?status=draft&project_type=consulting&search=p-&contact_id={world.Supplier}&project_manager_user_id={world.Owner}");
        using var resumeDraft = await client.PostAtAsync($"{item}/resume");
        using var changed = await client.PutAsJsonAsync(item, new { name = "Renamed", description = "D", contract_value = 2000, cup_code = "ABCDEFGHIJ12345", non_working_dates = new[] { "2026-12-25" } });
        using var badDates = await client.PutAsJsonAsync(item, new { planned_end_date = "2020-01-01" });
        using var planned = await client.PatchAsJsonAsync($"{item}/status", new { status = "Planning" });
        using var started = await client.PostAtAsync($"{item}/start");
        using var locked = await client.PutAsJsonAsync(item, new { contract_value = 3000 });
        using var paused = await client.PostAsJsonAsync($"{item}/pause", new { reason = "Waiting" });
        using var resumed = await client.PostAtAsync($"{item}/resume");
        using var deleteActive = await client.DeleteAtAsync(item);
        using var completed = await client.PostAtAsync($"{item}/complete");
        using var cancelCompleted = await client.PatchAsJsonAsync($"{item}/status", new { status = "cancelled" });
        using var unknownStatus = await client.PatchAsJsonAsync($"{item}/status", new { status = "closed" });
        using var audit = await reader.GetAtAsync($"{item}/audit-trail?event_type=project_pause");
        using var shown = await reader.GetAtAsync(item);
        var draft = (await client.CreateAsync(Projects, Body(world, "P-3"))).Id();
        using var deleted = await client.DeleteAtAsync($"{Projects}/{draft}");
        using var gone = await client.GetAtAsync($"{Projects}/{draft}");

        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "name", "project_number", "project_type", "cup_code", "working_days_mask", "portfolio_id", "contact_id", "phases.0.name", "phases.0.sequence_order", "milestones.0.name", "milestones.0.billing_percentage" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal("draft", created.GetProperty("status").GetString());
        Assert.Equal(1, created.GetProperty("phases").GetArrayLength());
        Assert.Equal(1, created.GetProperty("milestones").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(["P-1"], (await listed.ReadJsonAsync()).Strings("project_number"));
        Assert.Equal(HttpStatusCode.Conflict, resumeDraft.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDates.StatusCode);
        Assert.Equal("planned", await StatusOfAsync(planned));
        Assert.Equal("active", await StatusOfAsync(started));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal("on_hold", await StatusOfAsync(paused));
        Assert.Equal("active", await StatusOfAsync(resumed));
        Assert.Equal(HttpStatusCode.Forbidden, deleteActive.StatusCode);
        Assert.Equal("completed", await StatusOfAsync(completed));
        Assert.Equal(HttpStatusCode.Conflict, cancelCompleted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownStatus.StatusCode);
        Assert.Equal(["project_pause"], (await audit.ReadJsonAsync()).Strings("event_type"));
        Assert.Equal("Renamed", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Tasks are added, changed by managers and assignees, and deleted bottom up.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tasks_AreAdded_Changed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTasks");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await client.CreateAsync(Projects, Body(world, "T-1", phases: new[] { new { name = "Build" } }));
        var tasks = $"{Projects}/{project.Id()}/tasks";
        var phase = project.GetProperty("phases")[0].GetProperty("id").GetString();

        var parent = (await client.CreateAsync(tasks, new { task_number = "1", title = "Parent", project_phase_id = phase, planned_start_date = "2026-02-01", planned_end_date = "2026-02-10" })).Id();
        var child = (await client.CreateAsync(tasks, new { task_number = "2", title = "Child", parent_task_id = parent, planned_start_date = "2026-02-01", planned_end_date = "2026-02-05", sort_order = 1 })).Id();
        using var invalid = await client.PostAsJsonAsync(tasks, new { status = "x", planned_start_date = "2026-02-02", planned_end_date = "2026-02-01" });
        using var foreignPhase = await client.PostAsJsonAsync(tasks, new { task_number = "3", title = "x", project_phase_id = Guid.NewGuid(), planned_start_date = "2026-02-01", planned_end_date = "2026-02-02" });
        using var foreignMilestone = await client.PutAsJsonAsync($"{Projects}/tasks/{child}", new { project_milestone_id = Guid.NewGuid() });
        using var loop = await client.PutAsJsonAsync($"{Projects}/tasks/{parent}", new { parent_task_id = child });
        using var backwards = await client.PutAsJsonAsync($"{Projects}/tasks/{child}", new { planned_end_date = "2026-01-01" });
        using var denied = await member.PutAsJsonAsync($"{Projects}/tasks/{child}", new { status = "in_progress" });
        await AssignMemberAsync(world, Guid.Parse(child));
        using var progressed = await member.PutAsJsonAsync($"{Projects}/tasks/{child}", new { status = "in_progress" });
        using var finished = await client.PutAsJsonAsync($"{Projects}/tasks/{child}", new { status = "completed", title = "Done" });
        using var listed = await client.GetAtAsync($"{tasks}?status=completed");
        using var withChildren = await client.DeleteAtAsync($"{Projects}/tasks/{parent}");
        using var deletedChild = await client.DeleteAtAsync($"{Projects}/tasks/{child}");
        using var deletedParent = await client.DeleteAtAsync($"{Projects}/tasks/{parent}");
        _ = await client.PatchAsJsonAsync($"{Projects}/{project.Id()}/status", new { status = "cancelled" });
        using var closed = await client.PostAsJsonAsync(tasks, new { task_number = "4", title = "x", planned_start_date = "2026-02-01", planned_end_date = "2026-02-02" });

        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "task_number", "title", "status", "planned_end_date" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignPhase.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignMilestone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, loop.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, progressed.StatusCode);
        var done = (await finished.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(100m, done.GetProperty("progress_percentage").GetDecimal());
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("actual_end_date").ValueKind);
        Assert.Equal(["Done"], (await listed.ReadJsonAsync()).Strings("title"));
        Assert.Equal(HttpStatusCode.Conflict, withChildren.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deletedChild.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deletedParent.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);
    }

    private static object Body(PurchasesWorld world, string number, object? phases = null, object? milestones = null) => new
    {
        contact_id = world.Supplier,
        project_number = number,
        name = "Project " + number,
        project_type = "consulting",
        billing_method = "fixed_price",
        planned_start_date = "2026-01-01",
        planned_end_date = "2026-12-31",
        project_manager_user_id = world.Owner,
        contract_value = 1000,
        phases,
        milestones,
    };

    private static async Task<string?> StatusOfAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString();

    private async Task AssignMemberAsync(PurchasesWorld world, Guid taskId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(world.Tenant);
        var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var member = database.Users.Single(u => u.Email == world.MemberEmail).Id;
        var assignment = new PrjTaskAssignment { TaskId = taskId, UserId = member };
        assignment.AssignCompany(database.Set<PrjTask>().Single(t => t.Id == taskId).CompanyId);
        _ = database.Set<PrjTaskAssignment>().Add(assignment);
        _ = await database.SaveChangesAsync();
    }
}

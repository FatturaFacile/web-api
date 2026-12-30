// <copyright file="ResourceAllocationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The bookings of the resource planning over HTTP: allocations, actuals, conversion, rebalancing and deletion.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ResourceAllocationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/resource-planning";
    private const string Allocations = Root + "/allocations";
    private const string Hr = "/api/v1/hr";
    private const string Projects = "/api/v1/projects";
    private const string Week = "2027-03-01";
    private const string WeekEnd = "2027-03-05";

    /// <summary>An allocation is booked, flags the overload, refuses a forbidden one and is listed with its filters.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Allocations_AreBooked_Listed_AndGuarded()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpAllocations");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpAllocationsOther")).OwnerEmail);
        using var anonymous = factory.CreateHttpsClient();
        var team = await TeamAsync(client, world);
        var skill = (await client.CreateAsync($"{Root}/skills", new { category = "Engineering", skill_name = "C#" })).Id();
        var strangerEmployee = await HireAsync(stranger, "Zed", "Zorn");

        var hard = await Post(client, Allocations, new { employee_id = team.Ada, booking_type = "HardCommitted", project_id = team.Project, wbs_node_id = team.Task, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 8, notes = "Build" });
        var opportunity = Guid.NewGuid();
        var soft = await Post(client, Allocations, new { employee_id = team.Ada, booking_type = "SoftTentative", crm_opportunity_id = opportunity, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 4, is_billable = false, required_skill_ids = new[] { skill } });
        var calm = await Post(client, Allocations, new { employee_id = team.Bo, booking_type = "SoftTentative", project_id = team.Project, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 4, allow_overload = false });

        using var overload = await client.PostAsJsonAsync(Allocations, new { employee_id = team.Ada, booking_type = "SoftTentative", project_id = team.Project, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 1, allow_overload = false });
        using var noProject = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "HardCommitted"));
        using var noReference = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative"));
        using var unknownEmployee = await client.PostAsJsonAsync(Allocations, Body(Guid.NewGuid().ToString(), "SoftTentative", project: team.Project));
        using var foreignEmployee = await client.PostAsJsonAsync(Allocations, Body(strangerEmployee, "SoftTentative", project: team.Project));
        using var noContract = await client.PostAsJsonAsync(Allocations, Body(team.Cy, "SoftTentative", project: team.Project));
        using var backwards = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: team.Project, start: WeekEnd, end: Week));
        using var weekend = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: team.Project, start: "2027-03-06", end: "2027-03-07"));
        using var tooMany = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: team.Project, hours: 25));
        using var none = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: team.Project, hours: 0));
        using var badType = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "Maybe", project: team.Project));
        using var draftProject = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: team.Draft));
        using var unknownProject = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: Guid.NewGuid().ToString()));
        using var foreignNode = await client.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: team.Project, node: team.OtherTask));
        using var tooManySkills = await client.PostAsJsonAsync(Allocations, new { employee_id = team.Ada, booking_type = "SoftTentative", project_id = team.Project, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 1, required_skill_ids = Enumerable.Range(0, 21).Select(_ => Guid.NewGuid()).ToArray() });
        using var badSkill = await client.PostAsJsonAsync(Allocations, new { employee_id = team.Ada, booking_type = "SoftTentative", project_id = team.Project, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 1, required_skill_ids = new[] { "x" } });
        using var empty = await client.PostAsJsonAsync(Allocations, new { });
        using var denied = await reader.PostAsJsonAsync(Allocations, Body(team.Ada, "SoftTentative", project: team.Project));
        using var unauthenticated = await anonymous.GetAtAsync(Allocations);
        var window = $"from={Week}&to={WeekEnd}";
        using var all = await client.GetAtAsync($"{Allocations}?{window}");
        using var byEmployee = await client.GetAtAsync($"{Allocations}?{window}&employee_id={team.Ada}");
        using var byAlias = await client.GetAtAsync($"{Allocations}?{window}&employee_id[]={team.Bo}");
        using var byProject = await client.GetAtAsync($"{Allocations}?{window}&project_id={team.Project}");
        using var byType = await client.GetAtAsync($"{Allocations}?{window}&booking_type=SoftTentative");
        using var later = await client.GetAtAsync($"{Allocations}?from=2028-01-01");
        using var earlier = await client.GetAtAsync($"{Allocations}?to=2027-02-28");
        using var badDate = await client.GetAtAsync($"{Allocations}?from=nonsense");
        using var badEmployee = await client.GetAtAsync($"{Allocations}?employee_id=nonsense");
        using var missingEmployee = await client.GetAtAsync($"{Allocations}?employee_id={Guid.NewGuid()}");
        using var badBookingType = await client.GetAtAsync($"{Allocations}?booking_type=Maybe");
        using var foreignList = await stranger.GetAtAsync($"{Allocations}?{window}");
        using var readerList = await reader.GetAtAsync($"{Allocations}?{window}");

        Assert.Equal(40m, hard.GetProperty("allocation").GetProperty("total_allocated_hours").AsDecimal());
        Assert.Equal("Project RP-1", hard.GetProperty("allocation").GetProperty("project_name").GetString());
        Assert.Equal("Analysis", hard.GetProperty("allocation").GetProperty("wbs_node_title").GetString());
        Assert.Equal("Ada Rossi", hard.GetProperty("allocation").GetProperty("employee_name").GetString());
        Assert.Equal("HardCommitted", hard.GetProperty("allocation").GetProperty("booking_type").GetString());
        Assert.False(hard.GetProperty("overload").GetProperty("is_overloaded").GetBoolean());
        Assert.Equal(100m, hard.GetProperty("overload").GetProperty("peak_load_percent").AsDecimal());
        Assert.Equal(0, hard.GetProperty("warnings").GetArrayLength());
        Assert.Equal(1, hard.GetProperty("allocations").GetArrayLength());
        Assert.True(soft.GetProperty("overload").GetProperty("is_overloaded").GetBoolean());
        Assert.Equal(150m, soft.GetProperty("overload").GetProperty("peak_load_percent").AsDecimal());
        Assert.Equal(Week, soft.GetProperty("overload").GetProperty("weeks")[0].GetProperty("week_start").GetString());
        Assert.Equal("skill_missing", soft.GetProperty("warnings")[0].GetProperty("code").GetString());
        Assert.False(soft.GetProperty("allocation").GetProperty("is_billable").GetBoolean());
        Assert.Equal(JsonValueKind.Null, soft.GetProperty("allocation").GetProperty("project_id").ValueKind);
        Assert.False(calm.GetProperty("overload").GetProperty("is_overloaded").GetBoolean());
        foreach (var response in new[] { overload, noProject, noReference, unknownEmployee, foreignEmployee, noContract, backwards, weekend, tooMany, none, badType, draftProject, unknownProject, foreignNode, tooManySkills, badSkill, empty })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal("rp_overload", await CodeAsync(overload));
        Assert.Equal("rp_no_working_days", await CodeAsync(weekend));
        Assert.Equal("rp_project_not_allocatable", await CodeAsync(draftProject));
        Assert.Equal("rp_wbs_node_not_in_project", await CodeAsync(foreignNode));
        Assert.Equal("rp_employee_not_found", await CodeAsync(noContract));
        Assert.Equal("rp_soft_booking_requires_reference", await CodeAsync(noReference));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        var rows = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, rows.GetArrayLength());
        Assert.Equal(2, (await byEmployee.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byAlias.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await byProject.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await byType.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await later.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await earlier.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.All(rows.EnumerateArray().Where(r => string.Equals(r.GetProperty("employee_id").GetString(), team.Ada, StringComparison.Ordinal)), r => Assert.True(r.GetProperty("is_overloaded").GetBoolean()));
        foreach (var response in new[] { badDate, badEmployee, missingEmployee, badBookingType })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
    }

    /// <summary>A booking is compared with the timesheets, committed, rebalanced and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Allocations_AreConverted_Rebalanced_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpRebalance");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpRebalanceOther")).OwnerEmail);
        var team = await TeamAsync(client, world);
        _ = await client.CreateAsync("/api/v1/projects/rate-cards", new { user_id = world.Owner, cost_rate = 30, bill_rate = 50 });
        _ = await client.CreateAsync($"{Projects}/{team.Project}/timesheets", new { work_date = "2026-02-03", hours_worked = 6, task_id = team.Task });
        var past = await Post(client, Allocations, new { employee_id = team.Ada, booking_type = "HardCommitted", project_id = team.Project, wbs_node_id = team.Task, start_date = "2026-02-02", end_date = "2026-02-06", allocated_hours_per_day = 8 });
        var pastId = past.GetProperty("allocation").Id();
        var hard = await Post(client, Allocations, new { employee_id = team.Ada, booking_type = "HardCommitted", project_id = team.Project, wbs_node_id = team.Task, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 8 });
        var soft = await Post(client, Allocations, new { employee_id = team.Bo, booking_type = "SoftTentative", crm_opportunity_id = Guid.NewGuid(), start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 4 });
        var hardId = hard.GetProperty("allocation").Id();
        var softId = soft.GetProperty("allocation").Id();

        using var actuals = await client.GetAtAsync($"{Allocations}/{pastId}/actuals");
        using var softActuals = await client.GetAtAsync($"{Allocations}/{softId}/actuals");
        using var readerActuals = await reader.GetAtAsync($"{Allocations}/{pastId}/actuals");
        using var missingActuals = await client.GetAtAsync($"{Allocations}/{Guid.NewGuid()}/actuals");
        using var foreignActuals = await stranger.GetAtAsync($"{Allocations}/{pastId}/actuals");

        var figures = (await actuals.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(40m, figures.GetProperty("planned_hours").AsDecimal());
        Assert.Equal(6m, figures.GetProperty("actual_hours").AsDecimal());
        Assert.Equal(34m, figures.GetProperty("remaining_hours").AsDecimal());
        Assert.Equal(-34m, figures.GetProperty("variance_hours").AsDecimal());
        Assert.Equal(15m, figures.GetProperty("consumed_percent").AsDecimal());
        Assert.False(figures.GetProperty("over_budget").GetBoolean());
        Assert.Equal(40m, figures.GetProperty("expected_hours_to_date").AsDecimal());
        Assert.True(figures.GetProperty("behind_schedule").GetBoolean());
        Assert.Equal(team.Ada, figures.GetProperty("employee_id").GetString());
        Assert.Equal(team.Project, figures.GetProperty("project_id").GetString());
        Assert.False(string.IsNullOrEmpty(figures.GetProperty("as_of").GetString()));
        var untracked = (await softActuals.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0m, untracked.GetProperty("actual_hours").AsDecimal());
        Assert.Equal(20m, untracked.GetProperty("planned_hours").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, readerActuals.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingActuals.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignActuals.StatusCode);

        using var noProject = await client.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { });
        using var draft = await client.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { project_id = team.Draft });
        using var unknownProject = await client.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { project_id = Guid.NewGuid() });
        using var foreignNode = await client.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { project_id = team.Project, wbs_node_id = team.OtherTask });
        using var badType = await client.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { project_id = 5 });
        using var converted = await client.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { project_id = team.Project, wbs_node_id = team.Task });
        using var again = await client.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { project_id = team.Project });
        using var bodiless = await client.PostAtAsync($"{Allocations}/{hardId}/convert-to-hard");
        using var missingConvert = await client.PostAsJsonAsync($"{Allocations}/{Guid.NewGuid()}/convert-to-hard", new { });
        using var foreignConvert = await stranger.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { });
        using var deniedConvert = await reader.PostAsJsonAsync($"{Allocations}/{softId}/convert-to-hard", new { });
        var committed = (await converted.ReadJsonAsync()).GetProperty("data").GetProperty("allocation");
        Assert.Equal(HttpStatusCode.OK, converted.StatusCode);
        Assert.Equal("HardCommitted", committed.GetProperty("booking_type").GetString());
        Assert.Equal("Project RP-1", committed.GetProperty("project_name").GetString());
        foreach (var response in new[] { noProject, draft, unknownProject, foreignNode, badType, again, bodiless })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal("rp_already_hard_committed", await CodeAsync(again));
        Assert.Equal(HttpStatusCode.NotFound, missingConvert.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignConvert.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedConvert.StatusCode);

        var item = $"{Allocations}/{hardId}/rebalance";
        using var noStrategy = await client.PostAsJsonAsync(item, new { });
        using var unknownStrategy = await client.PostAsJsonAsync(item, new { strategy = "teleport" });
        using var reassignNobody = await client.PostAsJsonAsync(item, new { strategy = "reassign" });
        using var reassignStranger = await client.PostAsJsonAsync(item, new { strategy = "reassign", employee_id = team.Cy });
        using var reassignUnknown = await client.PostAsJsonAsync(item, new { strategy = "reassign", employee_id = Guid.NewGuid() });
        using var splitNothing = await client.PostAsJsonAsync(item, new { strategy = "split" });
        using var splitAtStart = await client.PostAsJsonAsync(item, new { strategy = "split", split_date = Week });
        using var splitAfterEnd = await client.PostAsJsonAsync(item, new { strategy = "split", split_date = "2027-03-08" });
        using var shiftNothing = await client.PostAsJsonAsync(item, new { strategy = "shift" });
        using var shiftFar = await client.PostAsJsonAsync(item, new { strategy = "shift", shift_days = 4000 });
        using var resizeNothing = await client.PostAsJsonAsync(item, new { strategy = "resize", allocated_hours_per_day = 0 });
        using var resizeBackwards = await client.PostAsJsonAsync(item, new { strategy = "resize", start_date = "2027-03-10", end_date = "2027-03-09" });
        using var resizeEnd = await client.PostAsJsonAsync(item, new { strategy = "resize", end_date = "2027-03-02" });
        using var missingRebalance = await client.PostAsJsonAsync($"{Allocations}/{Guid.NewGuid()}/rebalance", new { strategy = "shift", shift_days = 1 });
        using var foreignRebalance = await stranger.PostAsJsonAsync(item, new { strategy = "shift", shift_days = 1 });
        using var deniedRebalance = await reader.PostAsJsonAsync(item, new { strategy = "shift", shift_days = 1 });
        foreach (var response in new[] { noStrategy, unknownStrategy, reassignNobody, reassignStranger, reassignUnknown, splitNothing, splitAtStart, splitAfterEnd, shiftNothing, shiftFar, resizeNothing, resizeBackwards })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, resizeEnd.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingRebalance.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRebalance.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRebalance.StatusCode);
        var resized = (await resizeEnd.ReadJsonAsync()).GetProperty("data").GetProperty("allocation");
        Assert.Equal("2027-03-02", resized.GetProperty("end_date").GetString());
        Assert.Equal(16m, resized.GetProperty("total_allocated_hours").AsDecimal());

        using var split = await client.PostAsJsonAsync($"{Allocations}/{softId}/rebalance", new { strategy = "split", split_date = "2027-03-03", employee_id = team.Ada, shift_days = 7, allocated_hours_per_day = 2 });
        var parts = (await split.ReadJsonAsync()).GetProperty("data").GetProperty("allocations");
        Assert.Equal(2, parts.GetArrayLength());
        Assert.Equal("2027-03-02", parts[0].GetProperty("end_date").GetString());
        Assert.Equal(team.Bo, parts[0].GetProperty("employee_id").GetString());
        Assert.Equal("2027-03-10", parts[1].GetProperty("start_date").GetString());
        Assert.Equal("2027-03-12", parts[1].GetProperty("end_date").GetString());
        Assert.Equal(team.Ada, parts[1].GetProperty("employee_id").GetString());
        Assert.Equal(6m, parts[1].GetProperty("total_allocated_hours").AsDecimal());
        Assert.Equal("HardCommitted", parts[1].GetProperty("booking_type").GetString());

        var secondId = parts[1].Id();
        using var reassigned = await client.PostAsJsonAsync($"{Allocations}/{secondId}/rebalance", new { strategy = "reassign", employee_id = team.Bo });
        using var shifted = await client.PostAsJsonAsync($"{Allocations}/{secondId}/rebalance", new { strategy = "shift", shift_days = 14 });
        using var shiftedTo = await client.PostAsJsonAsync($"{Allocations}/{secondId}/rebalance", new { strategy = "shift", start_date = "2027-03-22", employee_id = team.Ada });
        var moved = (await shiftedTo.ReadJsonAsync()).GetProperty("data").GetProperty("allocation");
        Assert.Equal(HttpStatusCode.OK, reassigned.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shifted.StatusCode);
        Assert.Equal("2027-03-22", moved.GetProperty("start_date").GetString());
        Assert.Equal("2027-03-24", moved.GetProperty("end_date").GetString());
        Assert.Equal(team.Ada, moved.GetProperty("employee_id").GetString());

        using var foreignDelete = await stranger.DeleteAtAsync($"{Allocations}/{secondId}");
        using var deniedDelete = await reader.DeleteAtAsync($"{Allocations}/{secondId}");
        using var deleted = await client.DeleteAtAsync($"{Allocations}/{secondId}");
        using var gone = await client.DeleteAtAsync($"{Allocations}/{secondId}");
        using var remaining = await client.GetAtAsync($"{Allocations}?from={Week}&to=2027-03-31");
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(2, (await remaining.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    internal static async Task<Team> TeamAsync(HttpClient client, PurchasesWorld world)
    {
        var department = (await client.CreateAsync($"{Hr}/departments", new { code = "ENG", name = "Engineering" })).Id();
        var ada = await HireAsync(client, "Ada", "Rossi", user: world.Owner);
        var bo = await HireAsync(client, "Bo", "Neri", department: department);
        // Hiring opens a contract on the hire date: none covers the days the tests plan
        var cy = await HireAsync(client, "Cy", "Bianchi", hireDate: "2030-01-01");
        _ = await client.CreateAsync($"{Hr}/employees/{ada}/contracts", Contract());
        _ = await client.CreateAsync($"{Hr}/employees/{bo}/contracts", Contract());
        var project = await ProjectAsync(client, world, "RP-1", start: true);
        var draft = await ProjectAsync(client, world, "RP-2", start: false);
        var other = await ProjectAsync(client, world, "RP-3", start: true);
        var task = (await client.CreateAsync($"{Projects}/{project}/tasks", new { title = "Analysis", task_number = "A-1", planned_start_date = "2027-01-01", planned_end_date = "2027-12-31" })).Id();
        var otherTask = (await client.CreateAsync($"{Projects}/{other}/tasks", new { title = "Other", task_number = "O-1", planned_start_date = "2027-01-01", planned_end_date = "2027-12-31" })).Id();
        return new Team(ada, bo, cy, department, project, draft, task, otherTask);
    }

    internal static async Task<string> HireAsync(HttpClient client, string first, string last, string? department = null, Guid? user = null, string hireDate = "2026-01-01")
    {
        var hired = await client.CreateAsync($"{Hr}/employees", new
        {
            first_name = first,
            last_name = last,
            work_email = $"{first}.{last}@example.test".ToLowerInvariant(),
            base_annual_salary = 52000,
            hire_date = hireDate,
            department_id = department,
            user_id = user,
        });
        return hired.Id();
    }

    internal static async Task<string?> CodeAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("code").GetString();

    /// <summary>A contract. Hiring already opens one on the hire date: this one supersedes it from a later day.</summary>
    /// <returns>The body.</returns>
    internal static object Contract() => new
    {
        contract_type = "permanent",
        job_title = "Developer",
        start_date = "2026-02-01",
        weekly_hours = 40,
        fte_percentage = 100,
        base_annual_salary = 52000,
        salary_components = Array.Empty<object>(),
    };

    private static async Task<JsonElement> Post(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static object Body(string employee, string type, string? project = null, string? node = null, string start = Week, string end = WeekEnd, decimal hours = 1m) => new
    {
        employee_id = employee,
        booking_type = type,
        project_id = project,
        wbs_node_id = node,
        start_date = start,
        end_date = end,
        allocated_hours_per_day = hours,
    };

    private static async Task<string> ProjectAsync(HttpClient client, PurchasesWorld world, string number, bool start)
    {
        var created = await client.CreateAsync(Projects, new
        {
            contact_id = world.Supplier,
            project_number = number,
            name = "Project " + number,
            project_type = "consulting",
            billing_method = "time_and_materials",
            contract_value = 1000,
            planned_start_date = "2026-01-01",
            planned_end_date = "2027-12-31",
            project_manager_user_id = world.Owner,
        });
        if (start)
        {
            using var started = await client.PostAtAsync($"{Projects}/{created.Id()}/start");
            Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        }

        return created.Id();
    }

    /// <summary>The people and projects the tests plan.</summary>
    /// <param name="Ada">An employee with a contract and a user account.</param>
    /// <param name="Bo">An employee with a contract and a department.</param>
    /// <param name="Cy">An employee whose contract has not started yet.</param>
    /// <param name="Department">The department of Bo.</param>
    /// <param name="Project">An active project.</param>
    /// <param name="Draft">A project that is still a draft.</param>
    /// <param name="Task">A task of the active project.</param>
    /// <param name="OtherTask">A task of another project.</param>
    internal sealed record Team(string Ada, string Bo, string Cy, string Department, string Project, string Draft, string Task, string OtherTask);
}

// <copyright file="HumanResourcesGoalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Goals and OKR over HTTP: cycles, cascading goals, key results, check-ins and the employee goal progress.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesGoalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Cycles = Hr + "/goal-cycles";
    private const string Goals = Hr + "/goals";
    private const string KeyResults = Hr + "/goal-key-results";

    /// <summary>Cycles are created and validated, changed, listed and closed; a closed cycle freezes its goals.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Cycles_AreCreated_Validated_Changed_Listed_AndClosed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrGoalCycles");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var fiscal = await owner.CreateAsync(Cycles, new { name = "FY 2027", starts_on = "2027-01-01", ends_on = "2027-12-31", status = "active" });
        var next = await owner.CreateAsync(Cycles, new { name = "FY 2028", starts_on = "2028-01-01", ends_on = "2028-12-31" });
        Assert.Equal("active", fiscal.GetProperty("status").GetString());
        Assert.Equal("draft", next.GetProperty("status").GetString());
        Assert.Equal("2027-01-01", fiscal.GetProperty("starts_on").GetString());
        Assert.Equal(JsonValueKind.Null, fiscal.GetProperty("closed_at").ValueKind);

        using var empty = await owner.PostAsJsonAsync(Cycles, new { });
        using var backwards = await owner.PostAsJsonAsync(Cycles, new { name = "Backwards", starts_on = "2027-06-01", ends_on = "2027-05-01" });
        using var badStatus = await owner.PostAsJsonAsync(Cycles, new { name = new string('n', 121), starts_on = "2027-01-01", ends_on = "2027-02-01", status = "closed" });
        using var wrongType = await owner.PostAsJsonAsync(Cycles, new { name = 12, starts_on = "tomorrow", ends_on = "2027-02-01", status = (string?)null });
        using var denied = await reader.PostAsJsonAsync(Cycles, new { name = "Denied", starts_on = "2027-01-01", ends_on = "2027-02-01" });
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "name", "starts_on", "ends_on" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await backwards.ReadJsonAsync()).HasError("ends_on"));
        var badErrors = await badStatus.ReadJsonAsync();
        Assert.True(badErrors.HasError("name"));
        Assert.True(badErrors.HasError("status"));
        var wrongErrors = await wrongType.ReadJsonAsync();
        foreach (var key in new[] { "name", "starts_on", "status" })
        {
            Assert.True(wrongErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var renamed = await owner.PutAsJsonAsync($"{Cycles}/{fiscal.Id()}", new { name = "Fiscal year 2027" });
        using var shortened = await owner.PutAsJsonAsync($"{Cycles}/{fiscal.Id()}", new { ends_on = "2026-12-31" });
        using var reordered = await owner.PutAsJsonAsync($"{Cycles}/{fiscal.Id()}", new { starts_on = "2027-02-01", ends_on = "2027-01-15" });
        using var drafted = await owner.PutAsJsonAsync($"{Cycles}/{next.Id()}", new { status = "draft", starts_on = "2028-01-02", ends_on = "2028-12-30" });
        using var invalid = await owner.PutAsJsonAsync($"{Cycles}/{fiscal.Id()}", new { name = (string?)null, status = "closed" });
        using var unknown = await owner.PutAsJsonAsync($"{Cycles}/{Guid.NewGuid()}", new { name = "Nobody" });
        using var deniedChange = await reader.PutAsJsonAsync($"{Cycles}/{fiscal.Id()}", new { name = "Denied" });
        var saved = (await renamed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Fiscal year 2027", saved.GetProperty("name").GetString());
        Assert.Equal("2027-12-31", saved.GetProperty("ends_on").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortened.StatusCode);
        Assert.True((await shortened.ReadJsonAsync()).HasError("ends_on"));
        Assert.True((await reordered.ReadJsonAsync()).HasError("ends_on"));
        Assert.Equal("2028-01-02", (await drafted.ReadJsonAsync()).GetProperty("data").GetProperty("starts_on").GetString());
        var invalidErrors = await invalid.ReadJsonAsync();
        Assert.True(invalidErrors.HasError("name"));
        Assert.True(invalidErrors.HasError("status"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedChange.StatusCode);

        using var listed = await owner.GetAtAsync(Cycles);
        using var deniedList = await reader.GetAtAsync(Cycles);
        Assert.Equal(["FY 2028", "Fiscal year 2027"], (await listed.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        var draftGoal = await owner.CreateAsync(Goals, new { goal_cycle_id = fiscal.Id(), level = "company", title = "Draft", status = "draft" });
        var finished = await owner.CreateAsync(Goals, new { goal_cycle_id = fiscal.Id(), level = "company", title = "Finished", key_results = new[] { new { metric = "Done", target_value = 10, current_value = 10 } } });
        var running = await owner.CreateAsync(Goals, new { goal_cycle_id = fiscal.Id(), level = "company", title = "Running", key_results = new[] { new { metric = "Half", target_value = 10, current_value = 4 } } });
        var untouched = await owner.CreateAsync(Goals, new { goal_cycle_id = fiscal.Id(), level = "company", title = "Cancelled early", status = "cancelled" });
        Assert.Equal(100m, finished.GetProperty("progress").AsDecimal());

        using var unknownClose = await owner.PostAsJsonAsync($"{Cycles}/{Guid.NewGuid()}/close", new { });
        using var deniedClose = await reader.PostAsJsonAsync($"{Cycles}/{fiscal.Id()}/close", new { });
        using var closed = await owner.PostAsJsonAsync($"{Cycles}/{fiscal.Id()}/close", new { });
        using var closedAgain = await owner.PostAsJsonAsync($"{Cycles}/{fiscal.Id()}/close", new { });
        var closure = (await closed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.NotFound, unknownClose.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedClose.StatusCode);
        Assert.Equal("closed", closure.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, closure.GetProperty("closed_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, closedAgain.StatusCode);

        Assert.Equal("cancelled", await StatusOfAsync(owner, draftGoal.Id()));
        Assert.Equal("completed", await StatusOfAsync(owner, finished.Id()));
        Assert.Equal("active", await StatusOfAsync(owner, running.Id()));
        Assert.Equal("cancelled", await StatusOfAsync(owner, untouched.Id()));

        using var changeClosed = await owner.PutAsJsonAsync($"{Cycles}/{fiscal.Id()}", new { name = "Too late" });
        using var goalInClosed = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = fiscal.Id(), level = "company", title = "Too late" });
        using var changeGoal = await owner.PutAsJsonAsync($"{Goals}/{running.Id()}", new { title = "Too late" });
        using var removeGoal = await owner.DeleteAtAsync($"{Goals}/{running.Id()}");
        using var addResult = await owner.PostAsJsonAsync($"{Goals}/{running.Id()}/key-results", new { metric = "Late", target_value = 1 });
        using var checkIn = await owner.PostAsJsonAsync($"{Goals}/{running.Id()}/check-ins", new { progress = 10 });
        Assert.Equal(HttpStatusCode.Conflict, changeClosed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, goalInClosed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, changeGoal.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, removeGoal.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, addResult.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, checkIn.StatusCode);
    }

    /// <summary>Goals cascade from company to team to employee, are validated, listed, shown, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Goals_Cascade_AreValidated_Listed_Changed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrGoals");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedStaffAsync(world.Tenant);
        var cycle = await owner.CreateAsync(Cycles, new { name = "FY 2027", starts_on = "2027-01-01", ends_on = "2027-12-31", status = "active" });
        var other = await owner.CreateAsync(Cycles, new { name = "FY 2028", starts_on = "2028-01-01", ends_on = "2028-12-31", status = "active" });

        var company = await owner.CreateAsync(Goals, new
        {
            goal_cycle_id = cycle.Id(),
            level = "company",
            title = "Grow revenue",
            description = "Reach the plan",
            weight = 2,
            due_on = "2027-12-31",
            key_results = new object[]
            {
                new { metric = "Revenue", unit = "CHF", start_value = 0, target_value = 100, current_value = 50 },
                new { metric = "NPS", target_value = 10 },
            },
        });
        Assert.Equal("active", company.GetProperty("status").GetString());
        Assert.Equal(25m, company.GetProperty("progress").AsDecimal());
        Assert.Equal(2m, company.GetProperty("weight").AsDecimal());
        Assert.Equal("2027-12-31", company.GetProperty("due_on").GetString());
        Assert.Equal(2, company.GetProperty("key_results").GetArrayLength());
        Assert.Equal(0, company.GetProperty("key_results")[0].GetProperty("sort_order").GetInt32());
        Assert.Equal(50m, company.GetProperty("key_results")[0].GetProperty("progress").AsDecimal());
        Assert.Equal("CHF", company.GetProperty("key_results")[0].GetProperty("unit").GetString());
        Assert.Equal(0m, company.GetProperty("key_results")[1].GetProperty("current_value").AsDecimal());

        var team = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "team", team_id = staff.Team, parent_goal_id = company.Id(), title = "Ship the platform", employee_id = staff.First });
        var first = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, parent_goal_id = team.Id(), title = "Own the API", weight = 3 });
        var second = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.Second, parent_goal_id = team.Id(), title = "Own the UI" });
        Assert.Equal(JsonValueKind.Null, team.GetProperty("employee_id").ValueKind);
        Assert.Equal(staff.Team.ToString(), team.GetProperty("team_id").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("team_id").ValueKind);
        Assert.Equal(company.Id(), team.GetProperty("parent_goal_id").GetString());

        using var firstProgress = await owner.PostAsJsonAsync($"{Goals}/{first.Id()}/check-ins", new { progress = 100 });
        using var secondProgress = await owner.PostAsJsonAsync($"{Goals}/{second.Id()}/check-ins", new { progress = 20 });
        Assert.Equal(HttpStatusCode.Created, firstProgress.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondProgress.StatusCode);
        var teamDetail = await ShowAsync(owner, team.Id());
        Assert.Equal(80m, teamDetail.GetProperty("progress").AsDecimal());
        Assert.Equal(company.Id(), teamDetail.GetProperty("parent").GetProperty("id").GetString());
        Assert.Equal(2, teamDetail.GetProperty("children").GetArrayLength());
        Assert.Equal("Own the API", teamDetail.GetProperty("children")[0].GetProperty("title").GetString());
        Assert.Equal(0, teamDetail.GetProperty("check_ins").GetArrayLength());
        var firstDetail = await ShowAsync(owner, first.Id());
        Assert.Equal(1, firstDetail.GetProperty("check_ins").GetArrayLength());
        Assert.Equal(0, firstDetail.GetProperty("children").GetArrayLength());
        Assert.Equal(team.Id(), firstDetail.GetProperty("parent").GetProperty("id").GetString());
        var companyDetail = await ShowAsync(owner, company.Id());
        Assert.Equal(JsonValueKind.Null, companyDetail.GetProperty("parent").ValueKind);
        Assert.Equal(25m, companyDetail.GetProperty("progress").AsDecimal());

        using var empty = await owner.PostAsJsonAsync(Goals, new { });
        using var employeeWithout = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", title = "Nobody" });
        using var teamWithout = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "team", title = "Nobody" });
        using var unknowns = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = Guid.NewGuid(), level = "employee", employee_id = Guid.NewGuid(), team_id = Guid.NewGuid(), parent_goal_id = Guid.NewGuid(), title = "Unknown" });
        using var badValues = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "galaxy", title = new string('t', 181), description = new string('d', 5001), weight = 0, status = "gone" });
        using var heavy = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "company", title = "Heavy", weight = 1001 });
        using var nullWeight = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "company", title = "Null weight", weight = (decimal?)null, status = (string?)null });
        using var tooManyResults = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "company", title = "Many", key_results = Enumerable.Range(0, 21).Select(i => new { metric = "M" + i.ToString(CultureInfo.InvariantCulture), target_value = 1 }) });
        using var badResults = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "company", title = "Bad results", key_results = new object[] { new { unit = new string('u', 31), start_value = "x", target_value = 1e15, current_value = -1e15 }, 5 } });
        using var notAnArray = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "company", title = "Text results", key_results = "none" });
        using var otherCycle = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = other.Id(), level = "team", team_id = staff.Team, parent_goal_id = company.Id(), title = "Other cycle" });
        using var sameLevel = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "company", parent_goal_id = company.Id(), title = "Same level" });
        using var upwards = await owner.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "team", team_id = staff.Team, parent_goal_id = first.Id(), title = "Upwards" });
        using var denied = await reader.PostAsJsonAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "company", title = "Denied" });
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "goal_cycle_id", "level", "title" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        Assert.True((await employeeWithout.ReadJsonAsync()).HasError("employee_id"));
        Assert.True((await teamWithout.ReadJsonAsync()).HasError("team_id"));
        var unknownErrors = await unknowns.ReadJsonAsync();
        foreach (var key in new[] { "goal_cycle_id", "employee_id", "team_id", "parent_goal_id" })
        {
            Assert.True(unknownErrors.HasError(key), key);
        }

        var badErrors = await badValues.ReadJsonAsync();
        foreach (var key in new[] { "level", "title", "description", "weight", "status" })
        {
            Assert.True(badErrors.HasError(key), key);
        }

        Assert.True((await heavy.ReadJsonAsync()).HasError("weight"));
        var nullErrors = await nullWeight.ReadJsonAsync();
        Assert.True(nullErrors.HasError("weight"));
        Assert.True(nullErrors.HasError("status"));
        Assert.True((await tooManyResults.ReadJsonAsync()).HasError("key_results"));
        var resultErrors = await badResults.ReadJsonAsync();
        foreach (var key in new[] { "key_results.0.metric", "key_results.0.unit", "key_results.0.start_value", "key_results.0.target_value", "key_results.0.current_value", "key_results.1.metric", "key_results.1.target_value" })
        {
            Assert.True(resultErrors.HasError(key), key);
        }

        Assert.True((await notAnArray.ReadJsonAsync()).HasError("key_results"));
        Assert.True((await otherCycle.ReadJsonAsync()).HasError("parent_goal_id"));
        Assert.True((await sameLevel.ReadJsonAsync()).HasError("parent_goal_id"));
        Assert.True((await upwards.ReadJsonAsync()).HasError("parent_goal_id"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var all = await owner.GetAtAsync($"{Goals}?goal_cycle_id={cycle.Id()}");
        using var byLevel = await owner.GetAtAsync($"{Goals}?level=employee");
        using var byEmployee = await owner.GetAtAsync($"{Goals}?employee_id={staff.Second}");
        using var byTeam = await owner.GetAtAsync($"{Goals}?team_id={staff.Team}");
        using var byParent = await owner.GetAtAsync($"{Goals}?parent_goal_id={team.Id()}");
        using var byStatus = await owner.GetAtAsync($"{Goals}?status=draft");
        using var badFilter = await owner.GetAtAsync($"{Goals}?goal_cycle_id=nobody");
        using var deniedList = await reader.GetAtAsync(Goals);
        Assert.Equal(["Grow revenue", "Own the API", "Own the UI", "Ship the platform"], (await all.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Own the API", "Own the UI"], (await byLevel.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Own the UI"], (await byEmployee.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Ship the platform"], (await byTeam.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Own the API", "Own the UI"], (await byParent.ReadJsonAsync()).Strings("title"));
        Assert.Empty((await byStatus.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        var firstRow = (await all.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(2, firstRow.GetProperty("key_results").GetArrayLength());

        using var showUnknown = await owner.GetAtAsync($"{Goals}/{Guid.NewGuid()}");
        using var deniedShow = await reader.GetAtAsync($"{Goals}/{company.Id()}");
        Assert.Equal(HttpStatusCode.NotFound, showUnknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);

        using var changed = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { title = "Own the front end", description = "All of it", weight = 2.5, due_on = "2027-09-30", status = "active" });
        using var cleared = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { description = (string?)null, due_on = (string?)null });
        using var fixedFields = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { goal_cycle_id = other.Id(), level = "company", employee_id = staff.First, team_id = staff.Team, key_results = Array.Empty<object>() });
        using var invalid = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { title = (string?)null, weight = 0, status = "gone", parent_goal_id = Guid.NewGuid() });
        using var unknown = await owner.PutAsJsonAsync($"{Goals}/{Guid.NewGuid()}", new { title = "Nobody" });
        using var deniedChange = await reader.PutAsJsonAsync($"{Goals}/{second.Id()}", new { title = "Denied" });
        var saved = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Own the front end", saved.GetProperty("title").GetString());
        Assert.Equal("All of it", saved.GetProperty("description").GetString());
        Assert.Equal(2.5m, saved.GetProperty("weight").AsDecimal());
        Assert.Equal("2027-09-30", saved.GetProperty("due_on").GetString());
        var clearedGoal = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, clearedGoal.GetProperty("description").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedGoal.GetProperty("due_on").ValueKind);
        Assert.Equal("Own the front end", clearedGoal.GetProperty("title").GetString());
        var fixedErrors = await fixedFields.ReadJsonAsync();
        foreach (var key in new[] { "goal_cycle_id", "level", "employee_id", "team_id", "key_results" })
        {
            Assert.True(fixedErrors.HasError(key), key);
        }

        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "title", "weight", "status", "parent_goal_id" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedChange.StatusCode);

        using var sameParent = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { parent_goal_id = team.Id() });
        using var detached = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { parent_goal_id = (string?)null });
        using var reattached = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { parent_goal_id = company.Id() });
        using var wrongLevel = await owner.PutAsJsonAsync($"{Goals}/{company.Id()}", new { parent_goal_id = team.Id() });
        using var crossCycle = await owner.PutAsJsonAsync($"{Goals}/{second.Id()}", new { parent_goal_id = await CreateInAsync(owner, other.Id()) });
        Assert.Equal(HttpStatusCode.OK, sameParent.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await detached.ReadJsonAsync()).GetProperty("data").GetProperty("parent_goal_id").ValueKind);
        Assert.Equal(company.Id(), (await reattached.ReadJsonAsync()).GetProperty("data").GetProperty("parent_goal_id").GetString());
        Assert.True((await wrongLevel.ReadJsonAsync()).HasError("parent_goal_id"));
        Assert.True((await crossCycle.ReadJsonAsync()).HasError("parent_goal_id"));

        var corrupt = await CreateInAsync(owner, cycle.Id());
        await SetParentAsync(corrupt, team.Id());
        using var loop = await owner.PutAsJsonAsync($"{Goals}/{team.Id()}", new { parent_goal_id = corrupt });
        Assert.True((await loop.ReadJsonAsync()).HasError("parent_goal_id"));
        await SetParentAsync(corrupt, null);

        using var deniedRemove = await reader.DeleteAtAsync($"{Goals}/{team.Id()}");
        using var removed = await owner.DeleteAtAsync($"{Goals}/{team.Id()}");
        using var removedAgain = await owner.DeleteAtAsync($"{Goals}/{team.Id()}");
        Assert.Equal(HttpStatusCode.Forbidden, deniedRemove.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        var orphan = await ShowAsync(owner, first.Id());
        Assert.Equal(JsonValueKind.Null, orphan.GetProperty("parent_goal_id").ValueKind);

        var parent = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "team", team_id = staff.Team, title = "Rollup" });
        var left = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, parent_goal_id = parent.Id(), title = "Left" });
        var right = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.Second, parent_goal_id = parent.Id(), title = "Right" });
        using var leftCheckIn = await owner.PostAsJsonAsync($"{Goals}/{left.Id()}/check-ins", new { progress = 100 });
        using var rightCheckIn = await owner.PostAsJsonAsync($"{Goals}/{right.Id()}/check-ins", new { progress = 50 });
        Assert.Equal(75m, (await ShowAsync(owner, parent.Id())).GetProperty("progress").AsDecimal());
        using var removedChild = await owner.DeleteAtAsync($"{Goals}/{left.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removedChild.StatusCode);
        Assert.Equal(50m, (await ShowAsync(owner, parent.Id())).GetProperty("progress").AsDecimal());
    }

    /// <summary>Key results move the progress of their goal; check-ins record the history and refuse what the rules forbid.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task KeyResults_AndCheckIns_MoveTheProgress()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrGoalCheckIns");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedStaffAsync(world.Tenant);
        var ownerId = await UserIdAsync(world.OwnerEmail);
        var cycle = await owner.CreateAsync(Cycles, new { name = "FY 2027", starts_on = "2027-01-01", ends_on = "2027-12-31", status = "active" });
        var goal = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, title = "Measured" });
        var other = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, title = "Other" });

        var sales = await owner.CreateAsync($"{Goals}/{goal.Id()}/key-results", new { metric = "Sales", unit = "units", target_value = 10 });
        var cost = await owner.CreateAsync($"{Goals}/{goal.Id()}/key-results", new { metric = "Cost", start_value = 100, target_value = 0, current_value = 25 });
        var flat = await owner.CreateAsync($"{Goals}/{goal.Id()}/key-results", new { metric = "Flat", start_value = 5, target_value = 5, current_value = 6 });
        var flatBelow = await owner.CreateAsync($"{Goals}/{goal.Id()}/key-results", new { metric = "Flat below", start_value = 5, target_value = 5, current_value = 4 });
        Assert.Equal(0, sales.GetProperty("sort_order").GetInt32());
        Assert.Equal(3, flatBelow.GetProperty("sort_order").GetInt32());
        Assert.Equal(0m, sales.GetProperty("progress").AsDecimal());
        Assert.Equal(75m, cost.GetProperty("progress").AsDecimal());
        Assert.Equal(100m, flat.GetProperty("progress").AsDecimal());
        Assert.Equal(0m, flatBelow.GetProperty("progress").AsDecimal());
        Assert.Equal(43.75m, (await ShowAsync(owner, goal.Id())).GetProperty("progress").AsDecimal());

        using var emptyResult = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/key-results", new { });
        using var badResult = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/key-results", new { metric = new string('m', 181), unit = new string('u', 31), start_value = 1e15, target_value = "ten", current_value = -1e15 });
        using var unknownGoal = await owner.PostAsJsonAsync($"{Goals}/{Guid.NewGuid()}/key-results", new { metric = "Nobody", target_value = 1 });
        using var deniedResult = await reader.PostAsJsonAsync($"{Goals}/{goal.Id()}/key-results", new { metric = "Denied", target_value = 1 });
        var emptyErrors = await emptyResult.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("metric"));
        Assert.True(emptyErrors.HasError("target_value"));
        var badErrors = await badResult.ReadJsonAsync();
        foreach (var key in new[] { "metric", "unit", "start_value", "target_value", "current_value" })
        {
            Assert.True(badErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownGoal.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResult.StatusCode);

        using var moved = await owner.PutAsJsonAsync($"{KeyResults}/{sales.Id()}", new { current_value = 5, unit = (string?)null, metric = "Units sold" });
        using var clamped = await owner.PutAsJsonAsync($"{KeyResults}/{cost.Id()}", new { start_value = 0, target_value = 10, current_value = 200 });
        using var emptyChange = await owner.PutAsJsonAsync($"{KeyResults}/{flat.Id()}", new { });
        using var invalid = await owner.PutAsJsonAsync($"{KeyResults}/{sales.Id()}", new { metric = (string?)null, target_value = (decimal?)null });
        using var unknownResult = await owner.PutAsJsonAsync($"{KeyResults}/{Guid.NewGuid()}", new { metric = "Nobody" });
        using var deniedChange = await reader.PutAsJsonAsync($"{KeyResults}/{sales.Id()}", new { metric = "Denied" });
        var movedResult = (await moved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(50m, movedResult.GetProperty("progress").AsDecimal());
        Assert.Equal("Units sold", movedResult.GetProperty("metric").GetString());
        Assert.Equal(JsonValueKind.Null, movedResult.GetProperty("unit").ValueKind);
        Assert.Equal(100m, (await clamped.ReadJsonAsync()).GetProperty("data").GetProperty("progress").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, emptyChange.StatusCode);
        var invalidErrors = await invalid.ReadJsonAsync();
        Assert.True(invalidErrors.HasError("metric"));
        Assert.True(invalidErrors.HasError("target_value"));
        Assert.Equal(HttpStatusCode.NotFound, unknownResult.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedChange.StatusCode);
        Assert.Equal(62.5m, (await ShowAsync(owner, goal.Id())).GetProperty("progress").AsDecimal());

        using var removedFlat = await owner.DeleteAtAsync($"{KeyResults}/{flat.Id()}");
        using var removedBelow = await owner.DeleteAtAsync($"{KeyResults}/{flatBelow.Id()}");
        using var removedAgain = await owner.DeleteAtAsync($"{KeyResults}/{flat.Id()}");
        using var deniedRemove = await reader.DeleteAtAsync($"{KeyResults}/{sales.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removedFlat.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removedBelow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRemove.StatusCode);
        Assert.Equal(75m, (await ShowAsync(owner, goal.Id())).GetProperty("progress").AsDecimal());

        using var salesCheckIn = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/check-ins", new { key_result_id = sales.Id(), value = 10, comment = "Target met" });
        var salesResult = (await salesCheckIn.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, salesCheckIn.StatusCode);
        Assert.Equal(10m, salesResult.GetProperty("value").AsDecimal());
        Assert.Equal(100m, salesResult.GetProperty("progress").AsDecimal());
        Assert.Equal("Target met", salesResult.GetProperty("comment").GetString());
        Assert.Equal(ownerId.ToString(), salesResult.GetProperty("checked_in_by").GetString());
        Assert.Equal(sales.Id(), salesResult.GetProperty("key_result_id").GetString());
        Assert.Equal(100m, (await ShowAsync(owner, goal.Id())).GetProperty("progress").AsDecimal());

        using var derived = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/check-ins", new { progress = 10 });
        using var missing = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/check-ins", new { });
        using var noValue = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/check-ins", new { key_result_id = sales.Id() });
        using var tooHigh = await owner.PostAsJsonAsync($"{Goals}/{other.Id()}/check-ins", new { progress = 101, comment = new string('c', 2001) });
        using var unknownKeyResult = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/check-ins", new { key_result_id = Guid.NewGuid(), value = 1 });
        using var foreignKeyResult = await owner.PostAsJsonAsync($"{Goals}/{other.Id()}/check-ins", new { key_result_id = sales.Id(), value = 1 });
        using var hugeValue = await owner.PostAsJsonAsync($"{Goals}/{goal.Id()}/check-ins", new { key_result_id = sales.Id(), value = 1e15 });
        using var unknownGoalCheckIn = await owner.PostAsJsonAsync($"{Goals}/{Guid.NewGuid()}/check-ins", new { progress = 1 });
        using var deniedCheckIn = await reader.PostAsJsonAsync($"{Goals}/{goal.Id()}/check-ins", new { progress = 1 });
        Assert.True((await derived.ReadJsonAsync()).HasError("progress"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, derived.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("progress"));
        Assert.True((await noValue.ReadJsonAsync()).HasError("value"));
        var highErrors = await tooHigh.ReadJsonAsync();
        Assert.True(highErrors.HasError("progress"));
        Assert.True(highErrors.HasError("comment"));
        Assert.True((await unknownKeyResult.ReadJsonAsync()).HasError("key_result_id"));
        Assert.Equal(HttpStatusCode.NotFound, foreignKeyResult.StatusCode);
        Assert.True((await hugeValue.ReadJsonAsync()).HasError("value"));
        Assert.Equal(HttpStatusCode.NotFound, unknownGoalCheckIn.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCheckIn.StatusCode);

        using var plain = await owner.PostAsJsonAsync($"{Goals}/{other.Id()}/check-ins", new { progress = 30 });
        using var clamp = await owner.PostAsJsonAsync($"{Goals}/{other.Id()}/check-ins", new { progress = 70, comment = "Better" });
        Assert.Equal(30m, (await plain.ReadJsonAsync()).GetProperty("data").GetProperty("progress").AsDecimal());
        Assert.Equal(JsonValueKind.Null, (await plain.ReadJsonAsync()).GetProperty("data").GetProperty("key_result_id").ValueKind);
        Assert.Equal(70m, (await ShowAsync(owner, other.Id())).GetProperty("progress").AsDecimal());

        using var history = await owner.GetAtAsync($"{Goals}/{other.Id()}/check-ins");
        using var historyUnknown = await owner.GetAtAsync($"{Goals}/{Guid.NewGuid()}/check-ins");
        using var deniedHistory = await reader.GetAtAsync($"{Goals}/{other.Id()}/check-ins");
        Assert.Equal(["Better", string.Empty], [.. (await history.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(x => x.GetProperty("comment").GetString() ?? string.Empty)]);
        Assert.Equal(HttpStatusCode.NotFound, historyUnknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedHistory.StatusCode);

        using var complete = await owner.PutAsJsonAsync($"{Goals}/{other.Id()}", new { status = "completed" });
        using var afterCompletion = await owner.PostAsJsonAsync($"{Goals}/{other.Id()}/check-ins", new { progress = 80 });
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, afterCompletion.StatusCode);

        var parent = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "team", team_id = staff.Team, title = "Parent" });
        var child = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, parent_goal_id = parent.Id(), title = "Child" });
        using var parentCheckIn = await owner.PostAsJsonAsync($"{Goals}/{parent.Id()}/check-ins", new { progress = 10 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, parentCheckIn.StatusCode);
        Assert.True((await parentCheckIn.ReadJsonAsync()).HasError("progress"));
        Assert.Equal(child.Id(), (await ShowAsync(owner, parent.Id())).GetProperty("children")[0].GetProperty("id").GetString());
    }

    /// <summary>The goal progress of an employee is the weighted average of the active and completed goals, of one cycle when asked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EmployeeGoalProgress_IsTheWeightedAverage()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrGoalProgress");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedStaffAsync(world.Tenant);
        var cycle = await owner.CreateAsync(Cycles, new { name = "FY 2027", starts_on = "2027-01-01", ends_on = "2027-12-31", status = "active" });
        var next = await owner.CreateAsync(Cycles, new { name = "FY 2028", starts_on = "2028-01-01", ends_on = "2028-12-31", status = "active" });

        using var none = await owner.GetAtAsync($"{Hr}/employees/{staff.First}/goal-progress");
        var empty = (await none.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(staff.First.ToString(), empty.GetProperty("employee_id").GetString());
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("progress").ValueKind);
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("goal_cycle_id").ValueKind);

        var full = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, title = "Full", weight = 1, key_results = new[] { new { metric = "Done", target_value = 1, current_value = 1 } } });
        _ = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, title = "Nothing", weight = 3 });
        _ = await owner.CreateAsync(Goals, new { goal_cycle_id = cycle.Id(), level = "employee", employee_id = staff.First, title = "Draft", weight = 5, status = "draft" });
        _ = await owner.CreateAsync(Goals, new { goal_cycle_id = next.Id(), level = "employee", employee_id = staff.First, title = "Next year", weight = 4, key_results = new[] { new { metric = "Half", target_value = 10, current_value = 5 } } });
        Assert.Equal(100m, full.GetProperty("progress").AsDecimal());

        using var overall = await owner.GetAtAsync($"{Hr}/employees/{staff.First}/goal-progress");
        using var thisYear = await owner.GetAtAsync($"{Hr}/employees/{staff.First}/goal-progress?goal_cycle_id={cycle.Id()}");
        using var nextYear = await owner.GetAtAsync($"{Hr}/employees/{staff.First}/goal-progress?goal_cycle_id={next.Id()}");
        using var other = await owner.GetAtAsync($"{Hr}/employees/{staff.Second}/goal-progress?goal_cycle_id={cycle.Id()}");
        using var unknown = await owner.GetAtAsync($"{Hr}/employees/{Guid.NewGuid()}/goal-progress");
        using var badCycle = await owner.GetAtAsync($"{Hr}/employees/{staff.First}/goal-progress?goal_cycle_id=nobody");
        using var denied = await reader.GetAtAsync($"{Hr}/employees/{staff.First}/goal-progress");
        Assert.Equal(37.5m, (await overall.ReadJsonAsync()).GetProperty("data").GetProperty("progress").AsDecimal());
        var scoped = (await thisYear.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(25m, scoped.GetProperty("progress").AsDecimal());
        Assert.Equal(cycle.Id(), scoped.GetProperty("goal_cycle_id").GetString());
        Assert.Equal(50m, (await nextYear.ReadJsonAsync()).GetProperty("data").GetProperty("progress").AsDecimal());
        Assert.Equal(JsonValueKind.Null, (await other.ReadJsonAsync()).GetProperty("data").GetProperty("progress").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True((await badCycle.ReadJsonAsync()).HasError("goal_cycle_id"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    private static async Task<string> StatusOfAsync(HttpClient client, string goal) =>
        (await ShowAsync(client, goal)).GetProperty("status").GetString()!;

    private static async Task<JsonElement> ShowAsync(HttpClient client, string goal)
    {
        using var response = await client.GetAtAsync($"{Goals}/{goal}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<string> CreateInAsync(HttpClient client, string cycle) =>
        (await client.CreateAsync(Goals, new { goal_cycle_id = cycle, level = "company", title = "Elsewhere" })).Id();

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);

    /// <summary>Points a goal at a parent directly in the database, which the API itself refuses to do, to reach the loop rule.</summary>
    /// <param name="goal">The goal.</param>
    /// <param name="parent">The parent, or null to detach the goal.</param>
    /// <returns>A task.</returns>
    private Task SetParentAsync(string goal, string? parent) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var id = Guid.Parse(goal);
            var row = await db.Set<Goal>().IgnoreQueryFilters().FirstAsync(x => x.Id == id);
            row.ParentGoalId = parent is null ? null : Guid.Parse(parent);
            await db.SaveChangesAsync();
            return 0;
        });

    private Task<Staff> SeedStaffAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var team = new Team { Code = "CORE", Name = "Core" };
            team.AssignTenant(tenant);
            var first = new Employee { EmployeeNumber = "GL-1", FirstName = "Ada", LastName = "Rossi", FullName = "Ada Rossi", WorkEmail = "ada.rossi@example.test", HireDate = new DateOnly(2019, 1, 1) };
            first.AssignTenant(tenant);
            var second = new Employee { EmployeeNumber = "GL-2", FirstName = "Bob", LastName = "Verdi", FullName = "Bob Verdi", WorkEmail = "bob.verdi@example.test", HireDate = new DateOnly(2019, 1, 1) };
            second.AssignTenant(tenant);
            db.AddRange(team, first, second);
            await db.SaveChangesAsync();
            return new Staff(first.Id, second.Id, team.Id);
        });

    private sealed record Staff(Guid First, Guid Second, Guid Team);
}

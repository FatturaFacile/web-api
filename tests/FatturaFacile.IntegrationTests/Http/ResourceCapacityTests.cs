// <copyright file="ResourceCapacityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The capacity views of the resource planning over HTTP: heatmap, snapshots, candidate search and billable utilization.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ResourceCapacityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/resource-planning";
    private const string Week = "2027-03-01";
    private const string WeekEnd = "2027-03-05";

    /// <summary>The heatmap shows the load of every week and day, and refuses a window that is not valid.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Heatmap_ShowsTheLoad()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpHeatmap");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpHeatmapOther")).OwnerEmail);
        using var anonymous = factory.CreateHttpsClient();
        var team = await ResourceAllocationTests.TeamAsync(client, world);
        _ = await Book(client, team, team.Ada, "HardCommitted", 8m);

        using var weekly = await client.GetAtAsync($"{Root}/capacity/heatmap?from=2027-03-02&to=2027-03-10");
        using var daily = await client.GetAtAsync($"{Root}/capacity/heatmap?from=2027-03-01&to=2027-03-03&granularity=day");
        using var oneEmployee = await client.GetAtAsync($"{Root}/capacity/heatmap?from={Week}&to={WeekEnd}&employee_id={team.Bo}");
        using var byAlias = await client.GetAtAsync($"{Root}/capacity/heatmap?from={Week}&to={WeekEnd}&employee_id[]={team.Ada}");
        using var byDepartment = await client.GetAtAsync($"{Root}/capacity/heatmap?from={Week}&to={WeekEnd}&department_id={team.Department}");
        using var otherDepartment = await client.GetAtAsync($"{Root}/capacity/heatmap?from={Week}&to={WeekEnd}&department_id={Guid.NewGuid()}");
        using var defaults = await client.GetAtAsync($"{Root}/capacity/heatmap");
        using var badGranularity = await client.GetAtAsync($"{Root}/capacity/heatmap?granularity=month");
        using var badDate = await client.GetAtAsync($"{Root}/capacity/heatmap?from=01-03-2027");
        using var backwards = await client.GetAtAsync($"{Root}/capacity/heatmap?from=2027-03-10&to=2027-03-01");
        using var tooLong = await client.GetAtAsync($"{Root}/capacity/heatmap?from=2020-01-01&to=2030-01-01");
        using var unknownEmployee = await client.GetAtAsync($"{Root}/capacity/heatmap?employee_id={Guid.NewGuid()}");
        using var badEmployee = await client.GetAtAsync($"{Root}/capacity/heatmap?employee_id=nonsense");
        using var readerView = await reader.GetAtAsync($"{Root}/capacity/heatmap?from={Week}&to={WeekEnd}");
        using var foreignView = await stranger.GetAtAsync($"{Root}/capacity/heatmap?from={Week}&to={WeekEnd}");
        using var unauthenticated = await anonymous.GetAtAsync($"{Root}/capacity/heatmap");

        var map = (await weekly.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(Week, map.GetProperty("from").GetString());
        Assert.Equal("2027-03-14", map.GetProperty("to").GetString());
        Assert.Equal("week", map.GetProperty("granularity").GetString());
        Assert.Equal(80m, map.GetProperty("thresholds").GetProperty("yellow").AsDecimal());
        Assert.Equal(100m, map.GetProperty("thresholds").GetProperty("red").AsDecimal());
        Assert.Equal(2, map.GetProperty("periods").GetArrayLength());
        var rows = map.GetProperty("rows");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("Ada Rossi", rows[0].GetProperty("employee_name").GetString());
        Assert.Equal(40m, rows[0].GetProperty("weekly_contract_hours").AsDecimal());
        var first = rows[0].GetProperty("cells")[0];
        Assert.Equal(40m, first.GetProperty("net_available_hours").AsDecimal());
        Assert.Equal(40m, first.GetProperty("hard_booked_hours").AsDecimal());
        Assert.Equal(100m, first.GetProperty("load_percent").AsDecimal());
        Assert.Equal("yellow", first.GetProperty("band").GetString());
        Assert.False(first.GetProperty("is_overloaded").GetBoolean());
        Assert.Equal("green", rows[0].GetProperty("cells")[1].GetProperty("band").GetString());
        Assert.Equal("Engineering", rows[1].GetProperty("department_name").GetString());
        var days = (await daily.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("day", days.GetProperty("granularity").GetString());
        Assert.Equal(3, days.GetProperty("periods").GetArrayLength());
        Assert.Equal(8m, days.GetProperty("rows")[0].GetProperty("cells")[0].GetProperty("contractual_hours").AsDecimal());
        Assert.Equal(1, (await oneEmployee.ReadJsonAsync()).GetProperty("data").GetProperty("rows").GetArrayLength());
        Assert.Equal(1, (await byAlias.ReadJsonAsync()).GetProperty("data").GetProperty("rows").GetArrayLength());
        Assert.Equal(1, (await byDepartment.ReadJsonAsync()).GetProperty("data").GetProperty("rows").GetArrayLength());
        Assert.Equal(0, (await otherDepartment.ReadJsonAsync()).GetProperty("data").GetProperty("rows").GetArrayLength());
        Assert.Equal(12, (await defaults.ReadJsonAsync()).GetProperty("data").GetProperty("periods").GetArrayLength());
        foreach (var response in new[] { badGranularity, badDate, backwards, tooLong, unknownEmployee, badEmployee })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, readerView.StatusCode);
        Assert.Equal(0, (await foreignView.ReadJsonAsync()).GetProperty("data").GetProperty("rows").GetArrayLength());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);

        _ = await Book(client, team, team.Ada, "SoftTentative", 4m);
        using var overloaded = await client.GetAtAsync($"{Root}/capacity/heatmap?from={Week}&to={WeekEnd}&employee_id={team.Ada}");
        var cell = (await overloaded.ReadJsonAsync()).GetProperty("data").GetProperty("rows")[0].GetProperty("cells")[0];
        Assert.Equal(150m, cell.GetProperty("load_percent").AsDecimal());
        Assert.Equal("red", cell.GetProperty("band").GetString());
        Assert.True(cell.GetProperty("is_overloaded").GetBoolean());
        Assert.Equal(20m, cell.GetProperty("soft_booked_hours").AsDecimal());
    }

    /// <summary>The weekly snapshots follow the bookings and can be recomputed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Snapshots_FollowTheBookings_AndAreRecalculated()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpSnapshots");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpSnapshotsOther")).OwnerEmail);
        var team = await ResourceAllocationTests.TeamAsync(client, world);
        _ = await Book(client, team, team.Ada, "HardCommitted", 8m);
        _ = await Book(client, team, team.Ada, "SoftTentative", 2m);

        using var listed = await client.GetAtAsync($"{Root}/capacity/snapshots?from={Week}&to=2027-03-08");
        using var byEmployee = await client.GetAtAsync($"{Root}/capacity/snapshots?from={Week}&to=2027-03-08&employee_id={team.Bo}");
        using var defaults = await client.GetAtAsync($"{Root}/capacity/snapshots");
        using var backwards = await client.GetAtAsync($"{Root}/capacity/snapshots?from=2027-03-08&to=2027-03-01");
        using var unknown = await client.GetAtAsync($"{Root}/capacity/snapshots?employee_id={Guid.NewGuid()}");
        using var foreign = await stranger.GetAtAsync($"{Root}/capacity/snapshots?from={Week}&to=2027-03-08");
        using var readerList = await reader.GetAtAsync($"{Root}/capacity/snapshots?from={Week}&to=2027-03-08");
        using var one = await client.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { from = Week, to = "2027-03-31", employee_id = team.Ada });
        using var everyone = await client.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { from = Week, to = "2027-03-31" });
        using var empty = await client.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { });
        using var badOrder = await client.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { from = "2027-03-31", to = Week });
        using var tooLong = await client.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { from = Week, to = "2028-03-02" });
        using var unknownEmployee = await client.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { from = Week, to = WeekEnd, employee_id = Guid.NewGuid() });
        using var denied = await reader.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { from = Week, to = WeekEnd });
        using var noContract = await client.PostAsJsonAsync($"{Root}/capacity/snapshots/recalculate", new { from = Week, to = WeekEnd, employee_id = team.Cy });

        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        var ada = rows.EnumerateArray().First(r => string.Equals(r.GetProperty("employee_id").GetString(), team.Ada, StringComparison.Ordinal) && string.Equals(r.GetProperty("week_start_date").GetString(), Week, StringComparison.Ordinal));
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal(40m, ada.GetProperty("net_available_hours").AsDecimal());
        Assert.Equal(40m, ada.GetProperty("contractual_hours").AsDecimal());
        Assert.Equal(0m, ada.GetProperty("leave_and_holiday_hours").AsDecimal());
        Assert.Equal(40m, ada.GetProperty("billable_booked_hours").AsDecimal());
        Assert.Equal(40m, ada.GetProperty("billable_committed_hours").AsDecimal());
        Assert.Equal(10m, ada.GetProperty("tentative_booked_hours").AsDecimal());
        Assert.Equal(125m, ada.GetProperty("utilization_rate_percent").AsDecimal());
        Assert.Equal(JsonValueKind.Null, ada.GetProperty("department_id").ValueKind);
        Assert.Equal(0, (await byEmployee.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(0, (await foreign.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        var oneEmployee = (await one.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5, oneEmployee.GetProperty("weeks").GetInt32());
        Assert.Equal(5, oneEmployee.GetProperty("snapshots").GetInt32());
        Assert.Equal(10, (await everyone.ReadJsonAsync()).GetProperty("data").GetProperty("snapshots").GetInt32());
        foreach (var response in new[] { empty, badOrder, tooLong, unknownEmployee })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(0, (await noContract.ReadJsonAsync()).GetProperty("data").GetProperty("snapshots").GetInt32());
    }

    /// <summary>The candidates are ranked on skills and availability, with the reasons why the others do not fit.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Candidates_AreRanked()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpCandidates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpCandidatesOther")).OwnerEmail);
        var team = await ResourceAllocationTests.TeamAsync(client, world);
        var csharp = (await client.CreateAsync($"{Root}/skills", new { category = "Engineering", skill_name = "C#" })).Id();
        var crane = (await client.CreateAsync($"{Root}/skills", new { category = "Safety", skill_name = "Crane", requires_certification = true, certification_code = "CRANE" })).Id();
        var foreignSkill = (await stranger.CreateAsync($"{Root}/skills", new { category = "Engineering", skill_name = "Rust" })).Id();
        _ = await client.CreateAsync($"{Root}/employee-skill-profiles", new { employee_id = team.Ada, skill_id = csharp, proficiency_level = 4 });
        _ = await client.CreateAsync($"{Root}/employee-skill-profiles", new { employee_id = team.Ada, skill_id = crane, proficiency_level = 3 });
        _ = await Book(client, team, team.Ada, "HardCommitted", 8m);
        var path = $"{Root}/candidates/search";

        using var busyWeek = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [new { skill_id = csharp, min_level = 3 }]));
        using var busyAll = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [new { skill_id = csharp, min_level = 3 }], includeIneligible: true));
        using var freeWeek = await client.PostAsJsonAsync(path, Search("2027-03-22", "2027-03-26", [new { skill_id = csharp, min_level = 3 }], includeIneligible: true));
        using var limited = await client.PostAsJsonAsync(path, Search("2027-03-22", "2027-03-26", [new { skill_id = csharp, min_level = 3 }], includeIneligible: true, limit: 1));
        using var tooJunior = await client.PostAsJsonAsync(path, Search("2027-03-22", "2027-03-26", [new { skill_id = csharp, min_level = 5 }]));
        using var certified = await client.PostAsJsonAsync(path, Search("2027-03-22", "2027-03-26", [new { skill_id = crane, min_level = 1 }]));
        using var uncertified = await client.PostAsJsonAsync(path, Search("2027-03-22", "2027-03-26", [new { skill_id = crane, min_level = 1 }], requireCertificates: false));
        using var open = await client.PostAsJsonAsync(path, Search("2027-03-22", "2027-03-26", []));
        using var readerSearch = await reader.PostAsJsonAsync(path, Search("2027-03-22", "2027-03-26", []));
        using var noRequirements = await client.PostAsJsonAsync(path, new { start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 8 });
        using var nullRequirements = await client.PostAsJsonAsync(path, new { start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 8, requirements = (object?)null });
        using var tooMany = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [.. Enumerable.Range(0, 21).Select(_ => new { skill_id = csharp, min_level = 1 })]));
        using var badLevel = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [new { skill_id = csharp, min_level = 6 }]));
        using var noSkill = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [new { min_level = 1 }]));
        using var unknownSkill = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [new { skill_id = Guid.NewGuid(), min_level = 1 }]));
        using var otherTenantSkill = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [new { skill_id = foreignSkill, min_level = 1 }]));
        using var badLimit = await client.PostAsJsonAsync(path, Search(Week, WeekEnd, [], limit: 51));
        using var noDates = await client.PostAsJsonAsync(path, new { requirements = Array.Empty<object>() });
        using var backwards = await client.PostAsJsonAsync(path, Search(WeekEnd, Week, []));
        using var tooLong = await client.PostAsJsonAsync(path, Search("2020-01-01", "2030-01-01", []));
        using var noHours = await client.PostAsJsonAsync(path, new { start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 0, requirements = Array.Empty<object>() });
        using var wrongType = await client.PostAsJsonAsync(path, new { start_date = Week, end_date = WeekEnd, allocated_hours_per_day = 8, requirements = "x" });
        using var empty = await stranger.PostAsJsonAsync(path, Search(Week, WeekEnd, []));

        Assert.Equal(0, (await busyWeek.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var busy = (await busyAll.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, busy.GetArrayLength());
        Assert.Equal("Ada Rossi", busy[0].GetProperty("employee_name").GetString());
        Assert.False(busy[0].GetProperty("eligible").GetBoolean());
        Assert.Equal(48, busy[0].GetProperty("score").GetInt32());
        Assert.Equal("insufficient_availability", busy[0].GetProperty("blockers")[0].GetProperty("code").GetString());
        Assert.Equal(0m, busy[0].GetProperty("available_hours").AsDecimal());
        Assert.Equal(40m, busy[0].GetProperty("requested_hours").AsDecimal());
        Assert.Equal(1, busy[0].GetProperty("matched_skills").GetArrayLength());
        Assert.Equal("skill_missing", busy[1].GetProperty("blockers")[0].GetProperty("code").GetString());
        Assert.Equal(40, busy[1].GetProperty("score").GetInt32());
        var free = (await freeWeek.ReadJsonAsync()).GetProperty("data");
        Assert.True(free[0].GetProperty("eligible").GetBoolean());
        Assert.Equal(88, free[0].GetProperty("score").GetInt32());
        Assert.Equal(40m, free[0].GetProperty("available_hours").AsDecimal());
        Assert.Equal(8m, free[0].GetProperty("residual_hours_per_day").AsDecimal());
        Assert.Equal(100m, free[0].GetProperty("peak_load_after_percent").AsDecimal());
        Assert.Equal("C#", free[0].GetProperty("matched_skills")[0].GetProperty("skill_name").GetString());
        Assert.Equal("not_required", free[0].GetProperty("matched_skills")[0].GetProperty("certification_status").GetString());
        Assert.False(free[1].GetProperty("eligible").GetBoolean());
        Assert.Equal(1, (await limited.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await tooJunior.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await certified.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("Ada Rossi", (await uncertified.ReadJsonAsync()).GetProperty("data")[0].GetProperty("employee_name").GetString());
        var everyone = (await open.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, everyone.GetArrayLength());
        Assert.Equal(100, everyone[0].GetProperty("score").GetInt32());
        Assert.Equal("Ada Rossi", everyone[0].GetProperty("employee_name").GetString());
        Assert.Equal(HttpStatusCode.OK, readerSearch.StatusCode);
        foreach (var response in new[] { noRequirements, nullRequirements, tooMany, badLevel, noSkill, unknownSkill, otherTenantSkill, badLimit, noDates, backwards, tooLong, noHours, wrongType })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>The billable utilization compares the committed hours with the targets.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Utilization_ComparesActualWithTarget()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpUtilization");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpUtilizationOther")).OwnerEmail);
        var team = await ResourceAllocationTests.TeamAsync(client, world);
        _ = await Book(client, team, team.Ada, "HardCommitted", 8m);
        var report = $"{Root}/reports/billable-utilization";

        using var byResource = await client.GetAtAsync($"{report}?from={Week}&to={WeekEnd}");
        var resources = (await byResource.ReadJsonAsync()).GetProperty("data");
        var ada = resources.GetProperty("rows").EnumerateArray().First(r => string.Equals(r.GetProperty("key_name").GetString(), "Ada Rossi", StringComparison.Ordinal));
        var bo = resources.GetProperty("rows").EnumerateArray().First(r => string.Equals(r.GetProperty("key_name").GetString(), "Bo Neri", StringComparison.Ordinal));
        Assert.Equal(Week, resources.GetProperty("from").GetString());
        Assert.Equal("2027-03-07", resources.GetProperty("to").GetString());
        Assert.Equal("resource", resources.GetProperty("group_by").GetString());
        Assert.Equal(75m, resources.GetProperty("default_target_percent").AsDecimal());
        Assert.Equal(team.Ada, ada.GetProperty("key_id").GetString());
        Assert.Equal(40m, ada.GetProperty("net_available_hours").AsDecimal());
        Assert.Equal(40m, ada.GetProperty("billable_committed_hours").AsDecimal());
        Assert.Equal(100m, ada.GetProperty("actual_billable_percent").AsDecimal());
        Assert.Equal(100m, ada.GetProperty("forecast_billable_percent").AsDecimal());
        Assert.Equal(75m, ada.GetProperty("target_percent").AsDecimal());
        Assert.Equal(25m, ada.GetProperty("gap_percent").AsDecimal());
        Assert.Equal("above_target", ada.GetProperty("status").GetString());
        Assert.Equal("below_target", bo.GetProperty("status").GetString());
        var totals = resources.GetProperty("totals");
        Assert.Equal("total", totals.GetProperty("key_name").GetString());
        Assert.Equal(JsonValueKind.Null, totals.GetProperty("key_id").ValueKind);
        Assert.Equal(80m, totals.GetProperty("net_available_hours").AsDecimal());
        Assert.Equal(50m, totals.GetProperty("actual_billable_percent").AsDecimal());

        using var tenantTarget = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { target_percent = 50 });
        using var departmentTarget = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { department_id = team.Department, target_percent = 20 });
        using var byDepartment = await client.GetAtAsync($"{report}?from={Week}&to={WeekEnd}&group_by=department");
        using var byCostCenter = await client.GetAtAsync($"{report}?from={Week}&to={WeekEnd}&group_by=cost_center");
        using var targeted = await client.GetAtAsync($"{report}?from={Week}&to={WeekEnd}");
        Assert.Equal(HttpStatusCode.OK, tenantTarget.StatusCode);
        Assert.Equal(HttpStatusCode.OK, departmentTarget.StatusCode);
        var departments = (await byDepartment.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(50m, departments.GetProperty("default_target_percent").AsDecimal());
        Assert.Equal(2, departments.GetProperty("rows").GetArrayLength());
        Assert.Equal("Engineering", departments.GetProperty("rows")[0].GetProperty("key_name").GetString());
        Assert.Equal(20m, departments.GetProperty("rows")[0].GetProperty("target_percent").AsDecimal());
        Assert.Equal("unassigned", departments.GetProperty("rows")[1].GetProperty("key_name").GetString());
        Assert.Equal(JsonValueKind.Null, departments.GetProperty("rows")[1].GetProperty("key_id").ValueKind);
        Assert.Equal(50m, departments.GetProperty("rows")[1].GetProperty("target_percent").AsDecimal());
        var centers = (await byCostCenter.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, centers.GetProperty("rows").GetArrayLength());
        Assert.Equal("unassigned", centers.GetProperty("rows")[0].GetProperty("key_name").GetString());
        var rows = (await targeted.ReadJsonAsync()).GetProperty("data").GetProperty("rows");
        Assert.Equal(20m, rows.EnumerateArray().First(r => string.Equals(r.GetProperty("key_name").GetString(), "Bo Neri", StringComparison.Ordinal)).GetProperty("target_percent").AsDecimal());
        Assert.Equal("on_target", (await ReadAsync(client, $"{report}?from={Week}&to={WeekEnd}&group_by=cost_center")).GetProperty("rows")[0].GetProperty("status").GetString());

        using var defaults = await client.GetAtAsync(report);
        using var backwards = await client.GetAtAsync($"{report}?from=2027-03-10&to=2027-03-01");
        using var badGrouping = await client.GetAtAsync($"{report}?group_by=team");
        using var readerView = await reader.GetAtAsync($"{report}?from={Week}&to={WeekEnd}");
        using var foreign = await stranger.GetAtAsync($"{report}?from={Week}&to={WeekEnd}");
        using var unknownEmployee = await client.GetAtAsync($"{report}?employee_id={Guid.NewGuid()}");
        var current = (await defaults.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(DayOfWeek.Monday, DateOnly.ParseExact(current.GetProperty("from").GetString()!, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture).DayOfWeek);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badGrouping.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerView.StatusCode);
        Assert.Equal(0, (await foreign.ReadJsonAsync()).GetProperty("data").GetProperty("rows").GetArrayLength());
    }

    private static async Task<JsonElement> ReadAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> Book(HttpClient client, ResourceAllocationTests.Team team, string employee, string type, decimal hours)
    {
        object body = string.Equals(type, "HardCommitted", StringComparison.Ordinal)
            ? new { employee_id = employee, booking_type = type, project_id = team.Project, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = hours }
            : new { employee_id = employee, booking_type = type, project_id = team.Project, start_date = Week, end_date = WeekEnd, allocated_hours_per_day = hours, is_billable = false };
        using var response = await client.PostAsJsonAsync($"{Root}/allocations", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static object Search(string start, string end, object[] requirements, bool includeIneligible = false, bool requireCertificates = true, int? limit = null) => new
    {
        start_date = start,
        end_date = end,
        allocated_hours_per_day = 8,
        requirements,
        include_ineligible = includeIneligible,
        require_valid_certificates = requireCertificates,
        limit,
    };
}

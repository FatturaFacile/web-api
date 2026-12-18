// <copyright file="ResourcePlanningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ResourceCapacity;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The skill matrix, the resources, the targets and the holiday calendars of the resource planning over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ResourcePlanningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/resource-planning";
    private const string Skills = Root + "/skills";
    private const string Profiles = Root + "/employee-skill-profiles";
    private const string Hr = "/api/v1/hr";

    /// <summary>Skills are created, changed, listed and deleted, and stay in their tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Skills_AreManaged_AndIsolated()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpSkills");
        var other = await factory.SeedPurchasesWorldAsync("RpSkillsOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient();

        var created = await client.CreateAsync(Skills, new { category = "Engineering", skill_name = "C#" });
        var second = await client.CreateAsync(Skills, new { category = "Engineering", skill_name = "SQL" });
        var item = $"{Skills}/{created.Id()}";
        using var duplicate = await client.PostAsJsonAsync(Skills, new { category = "Engineering", skill_name = "C#" });
        using var sameNameOtherCategory = await client.PostAsJsonAsync(Skills, new { category = "Design", skill_name = "C#" });
        using var noCode = await client.PostAsJsonAsync(Skills, new { category = "Safety", skill_name = "Crane", requires_certification = true });
        using var empty = await client.PostAsJsonAsync(Skills, new { });
        using var wrongType = await client.PostAsJsonAsync(Skills, new { category = "Safety", skill_name = "Crane", requires_certification = "yes" });
        using var tooLong = await client.PostAsJsonAsync(Skills, new { category = new string('c', 61), skill_name = "x", certification_code = new string('x', 61) });
        using var certified = await client.PutAsJsonAsync(item, new { category = "Engineering", skill_name = "C# 14", requires_certification = true, certification_code = "CS14" });
        using var clash = await client.PutAsJsonAsync($"{Skills}/{second.Id()}", new { category = "Engineering", skill_name = "C# 14" });
        using var plain = await client.PutAsJsonAsync($"{Skills}/{second.Id()}", new { category = "Engineering", skill_name = "SQL", requires_certification = false, certification_code = "IGNORED" });
        using var missingChange = await client.PutAsJsonAsync($"{Skills}/{Guid.NewGuid()}", new { category = "A", skill_name = "B" });
        using var foreignChange = await stranger.PutAsJsonAsync(item, new { category = "A", skill_name = "B" });
        using var listed = await client.GetAtAsync($"{Skills}?category=Engineering");
        using var all = await client.GetAtAsync(Skills);
        using var none = await client.GetAtAsync($"{Skills}?category=Absent");
        using var foreignList = await stranger.GetAtAsync(Skills);
        using var readerList = await reader.GetAtAsync(Skills);
        using var readerCreate = await reader.PostAsJsonAsync(Skills, new { category = "A", skill_name = "B" });
        using var unauthenticated = await anonymous.GetAtAsync(Skills);
        using var foreignDelete = await stranger.DeleteAtAsync(item);
        using var deleted = await client.DeleteAtAsync(item);
        using var again = await client.DeleteAtAsync(item);
        using var recreated = await client.PostAsJsonAsync(Skills, new { category = "Engineering", skill_name = "C# 14" });

        Assert.Equal("C#", created.GetProperty("skill_name").GetString());
        Assert.False(created.GetProperty("requires_certification").GetBoolean());
        foreach (var response in new[] { duplicate, noCode, empty, wrongType, tooLong, clash })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Created, sameNameOtherCategory.StatusCode);
        var changed = (await certified.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("CS14", changed.GetProperty("certification_code").GetString());
        Assert.True(changed.GetProperty("requires_certification").GetBoolean());
        Assert.Equal(JsonValueKind.Null, (await plain.ReadJsonAsync()).GetProperty("data").GetProperty("certification_code").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, missingChange.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignChange.StatusCode);
        var names = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(s => s.GetProperty("skill_name").GetString()).ToList();
        Assert.Equal<string?>(["C# 14", "SQL"], names);
        Assert.Equal(3, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
    }

    /// <summary>Skill profiles are recorded, updated, filtered and removed with their skill.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profiles_AreRecorded_AndFollowTheirSkill()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpProfiles");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpProfilesOther")).OwnerEmail);
        var employee = await HireAsync(client, "Ada", "Rossi");
        var colleague = await HireAsync(client, "Bo", "Neri");
        var skill = await client.CreateAsync(Skills, new { category = "Safety", skill_name = "Crane", requires_certification = true, certification_code = "CRANE" });
        var plain = await client.CreateAsync(Skills, new { category = "Engineering", skill_name = "C#" });

        var profile = await client.CreateAsync(Profiles, new { employee_id = employee, skill_id = skill.Id(), proficiency_level = 3 });
        var tracked = await client.CreateAsync(Profiles, new { employee_id = colleague, skill_id = plain.Id(), proficiency_level = 5, valid_until_date = "2020-01-01" });
        using var again = await client.PostAsJsonAsync(Profiles, new { employee_id = employee, skill_id = skill.Id(), proficiency_level = 4, valid_until_date = "2099-01-01" });
        using var invalid = await client.PostAsJsonAsync(Profiles, new { employee_id = employee, skill_id = plain.Id(), proficiency_level = 6 });
        using var empty = await client.PostAsJsonAsync(Profiles, new { });
        using var unknown = await client.PostAsJsonAsync(Profiles, new { employee_id = Guid.NewGuid(), skill_id = Guid.NewGuid(), proficiency_level = 1 });
        using var foreign = await stranger.PostAsJsonAsync(Profiles, new { employee_id = employee, skill_id = skill.Id(), proficiency_level = 1 });
        var item = $"{Profiles}/{profile.Id()}";
        using var changed = await client.PutAsJsonAsync(item, new { proficiency_level = 2 });
        using var prohibited = await client.PutAsJsonAsync(item, new { employee_id = employee, skill_id = skill.Id(), proficiency_level = 2 });
        using var tooHigh = await client.PutAsJsonAsync(item, new { proficiency_level = 0 });
        using var missing = await client.PutAsJsonAsync($"{Profiles}/{Guid.NewGuid()}", new { proficiency_level = 2 });
        using var byEmployee = await client.GetAtAsync($"{Profiles}?employee_id={colleague}");
        using var byAlias = await client.GetAtAsync($"{Profiles}?employee_id[]={colleague}");
        using var bySkill = await client.GetAtAsync($"{Profiles}?skill_id={skill.Id()}");
        using var everyone = await client.GetAtAsync(Profiles);
        using var badFilter = await client.GetAtAsync($"{Profiles}?employee_id=nonsense&skill_id=nonsense");
        using var unknownEmployee = await client.GetAtAsync($"{Profiles}?employee_id={Guid.NewGuid()}");
        using var removeSkill = await client.DeleteAtAsync($"{Skills}/{skill.Id()}");
        using var afterSkill = await client.GetAtAsync($"{Profiles}?skill_id={skill.Id()}");
        using var deleted = await client.DeleteAtAsync($"{Profiles}/{tracked.Id()}");
        using var gone = await client.DeleteAtAsync($"{Profiles}/{tracked.Id()}");

        Assert.Equal("missing", profile.GetProperty("certification_status").GetString());
        Assert.Equal("CRANE", profile.GetProperty("certification_code").GetString());
        Assert.Equal("Ada Rossi", profile.GetProperty("employee_name").GetString());
        Assert.Equal("Crane", profile.GetProperty("skill_name").GetString());
        Assert.True(profile.GetProperty("is_valid").GetBoolean());
        Assert.Equal("not_required", tracked.GetProperty("certification_status").GetString());
        Assert.False(tracked.GetProperty("is_valid").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        var upserted = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(profile.Id(), upserted.Id());
        Assert.Equal(4, upserted.GetProperty("proficiency_level").GetInt32());
        Assert.Equal("2099-01-01", upserted.GetProperty("valid_until_date").GetString());
        foreach (var response in new[] { invalid, empty, unknown, foreign, prohibited, tooHigh, badFilter, unknownEmployee })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var updated = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, updated.GetProperty("proficiency_level").GetInt32());
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("valid_until_date").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(tracked.Id(), (await byEmployee.ReadJsonAsync()).GetProperty("data")[0].Id());
        Assert.Equal(1, (await byAlias.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await bySkill.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await everyone.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, removeSkill.StatusCode);
        Assert.Equal(0, (await afterSkill.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>The plannable resources and the utilization targets.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Resources_AndTargets_AreServed()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpResources");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var department = (await client.CreateAsync($"{Hr}/departments", new { code = "ENG", name = "Engineering" })).Id();
        var other = (await client.CreateAsync($"{Hr}/departments", new { code = "OPS", name = "Operations" })).Id();
        var employee = await HireAsync(client, "Ada", "Rossi", department);
        var unassigned = await HireAsync(client, "Zed", "Zorn");
        _ = await client.CreateAsync($"{Hr}/employees/{employee}/contracts", Contract("2026-03-01"));
        _ = await client.CreateAsync($"{Hr}/employees/{unassigned}/contracts", Contract("2026-03-01"));
        var hiredLater = await HireAsync(client, "Late", "Comer");
        _ = await client.CreateAsync($"{Hr}/employees/{hiredLater}/contracts", Contract("2099-01-01"));

        using var resources = await client.GetAtAsync($"{Root}/resources");
        using var filtered = await client.GetAtAsync($"{Root}/resources?department_id={department}");
        using var empty = await client.GetAtAsync($"{Root}/resources?department_id={other}");
        using var invalid = await client.GetAtAsync($"{Root}/resources?department_id=nonsense");
        var tenantWide = await Put(client, new { target_percent = 80 });
        using var raised = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { target_percent = 82.555 });
        using var forDepartment = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { department_id = department, target_percent = 70 });
        using var both = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { department_id = department, cost_center_id = Guid.NewGuid(), target_percent = 70 });
        using var unknown = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { department_id = Guid.NewGuid(), target_percent = 70 });
        using var unknownCenter = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { cost_center_id = Guid.NewGuid(), target_percent = 70 });
        using var outOfRange = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { target_percent = 101 });
        using var missing = await client.PutAsJsonAsync($"{Root}/utilization-targets", new { });
        using var listed = await client.GetAtAsync($"{Root}/utilization-targets");

        var rows = (await resources.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("Ada Rossi", rows[0].GetProperty("full_name").GetString());
        Assert.Equal("Engineering", rows[0].GetProperty("department_name").GetString());
        Assert.Equal(32m, rows[0].GetProperty("weekly_contract_hours").AsDecimal());
        Assert.Equal(0.8m, rows[0].GetProperty("fte_ratio").AsDecimal());
        Assert.False(string.IsNullOrEmpty(rows[0].GetProperty("country").GetString()));
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(82.56m, (await raised.ReadJsonAsync()).GetProperty("data").GetProperty("target_percent").AsDecimal());
        Assert.Equal(tenantWide, (await raised.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.OK, forDepartment.StatusCode);
        foreach (var response in new[] { both, unknown, unknownCenter, outOfRange, missing })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>Holidays are resolved for a location and the local holidays are recorded and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Holidays_AreResolved_AndRecorded()
    {
        var world = await factory.SeedPurchasesWorldAsync("RpHolidays");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("RpHolidaysOther")).OwnerEmail);
        var generic = Guid.NewGuid();
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var holiday = new RpLocalHoliday { Country = "IT", Month = 9, Day = 8, Name = "Generic feast" };
            ctx.Set<RpLocalHoliday>().Add(holiday);
            generic = holiday.Id;
            return await ctx.SaveChangesAsync();
        });

        var created = await client.CreateAsync($"{Root}/local-holidays", new { country = "it", region_code = "va", municipality = "Luino", month = 9, day = 22, name = "San Maurizio" });
        var half = await client.CreateAsync($"{Root}/local-holidays", new { country = "IT", month = 12, day = 24, name = "Vigilia", day_fraction = 0.5 });
        _ = await client.CreateAsync($"{Root}/local-holidays", new { country = "IT", month = 2, day = 30, name = "Impossible" });
        using var swiss = await client.GetAtAsync($"{Root}/holidays?country=ch&region=ZH&year=2026");
        using var defaults = await client.GetAtAsync($"{Root}/holidays");
        using var italian = await client.GetAtAsync($"{Root}/holidays?country=IT&region=VA&municipality=luino&year=2026");
        using var milan = await client.GetAtAsync($"{Root}/holidays?country=IT&region=MI&municipality=Milano&year=2026");
        using var elsewhere = await client.GetAtAsync($"{Root}/holidays?country=IT&region=VA&municipality=Varese&year=2026");
        using var strangerView = await stranger.GetAtAsync($"{Root}/holidays?country=IT&region=VA&municipality=Luino&year=2026");
        using var badYear = await client.GetAtAsync($"{Root}/holidays?year=1999");
        using var textYear = await client.GetAtAsync($"{Root}/holidays?year=abc");
        using var badCountry = await client.GetAtAsync($"{Root}/holidays?country=ITA");
        using var longRegion = await client.GetAtAsync($"{Root}/holidays?region=0123456789A&municipality={new string('m', 121)}");
        using var empty = await client.PostAsJsonAsync($"{Root}/local-holidays", new { });
        using var invalid = await client.PostAsJsonAsync($"{Root}/local-holidays", new { country = "ITA", month = 13, day = 32, year = 1999, name = "x", day_fraction = 2 });
        using var listed = await client.GetAtAsync($"{Root}/local-holidays");
        using var removeGeneric = await client.DeleteAtAsync($"{Root}/local-holidays/{generic}");
        using var foreignRemove = await stranger.DeleteAtAsync($"{Root}/local-holidays/{created.Id()}");
        using var removed = await client.DeleteAtAsync($"{Root}/local-holidays/{created.Id()}");
        using var again = await client.DeleteAtAsync($"{Root}/local-holidays/{created.Id()}");
        using var afterRemoval = await client.GetAtAsync($"{Root}/holidays?country=IT&region=VA&municipality=Luino&year=2026");

        Assert.Equal("IT", created.GetProperty("country").GetString());
        Assert.Equal("VA", created.GetProperty("region_code").GetString());
        Assert.False(created.GetProperty("is_generic").GetBoolean());
        Assert.Equal(1m, created.GetProperty("day_fraction").AsDecimal());
        Assert.Equal(0.5m, half.GetProperty("day_fraction").AsDecimal());
        Assert.Contains("San Bertoldo", Names(await swiss.ReadJsonAsync()));
        Assert.DoesNotContain("SS. Pietro e Paolo", Names(await swiss.ReadJsonAsync()));
        var current = (await defaults.ReadJsonAsync()).GetProperty("data");
        Assert.StartsWith(DateTime.UtcNow.Year.ToString(System.Globalization.CultureInfo.InvariantCulture), current[0].GetProperty("date").GetString(), StringComparison.Ordinal);
        var luino = Names(await italian.ReadJsonAsync());
        Assert.Contains("San Maurizio", luino);
        Assert.Contains("Generic feast", luino);
        Assert.Contains("Vigilia", luino);
        Assert.DoesNotContain("Impossible", luino);
        Assert.Contains("Sant'Ambrogio", Names(await milan.ReadJsonAsync()));
        Assert.DoesNotContain("San Maurizio", Names(await elsewhere.ReadJsonAsync()));
        Assert.Contains("Generic feast", Names(await strangerView.ReadJsonAsync()));
        Assert.DoesNotContain("San Maurizio", Names(await strangerView.ReadJsonAsync()));
        foreach (var response in new[] { badYear, textYear, badCountry, longRegion, empty, invalid })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Contains(rows, r => string.Equals(r.Id(), generic.ToString(), StringComparison.Ordinal) && r.GetProperty("is_generic").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, removeGeneric.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRemove.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.DoesNotContain("San Maurizio", Names(await afterRemoval.ReadJsonAsync()));
    }

    private static List<string?> Names(JsonElement body) =>
        [.. body.GetProperty("data").EnumerateArray().Select(h => h.GetProperty("name").GetString())];

    private static object Contract(string start) => new
    {
        contract_type = "permanent",
        job_title = "Developer",
        start_date = start,
        weekly_hours = 32,
        fte_percentage = 80,
        base_annual_salary = 41600,
        salary_components = Array.Empty<object>(),
    };

    private static async Task<string> HireAsync(HttpClient client, string first, string last, string? department = null)
    {
        var hired = await client.CreateAsync($"{Hr}/employees", new
        {
            first_name = first,
            last_name = last,
            work_email = $"{first}.{last}@example.test".ToLowerInvariant(),
            base_annual_salary = 52000,
            hire_date = "2026-01-01",
            department_id = department,
        });
        return hired.Id();
    }

    private static async Task<string> Put(HttpClient client, object body)
    {
        using var response = await client.PutAsJsonAsync($"{Root}/utilization-targets", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}

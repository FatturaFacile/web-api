// <copyright file="HumanResourcesMasterDataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Employee master data and organisation structure over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesMasterDataTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Employees = "/api/v1/hr/employees";
    private const string Departments = "/api/v1/hr/departments";
    private const string Positions = "/api/v1/hr/positions";
    private const string OrgChart = "/api/v1/hr/org-chart";
    private const string Forecast = "/api/v1/hr/payroll-forecast";

    /// <summary>An employee is hired, read, changed, confirmed and archived.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Employees_AreHired_Changed_Confirmed_AndArchived()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrEmployees");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { first_name = "Ada", last_name = "Rossi", work_email = "ada@example.test", base_annual_salary = 52000, user_id = world.Owner, hire_date = "2026-01-01" };

        var hired = await client.CreateAsync(Employees, body);
        var item = $"{Employees}/{hired.Id()}";
        using var linked = await client.PostAsJsonAsync(Employees, body);
        var second = await client.CreateAsync(Employees, new { first_name = "Bo", last_name = "Neri", work_email = "bo@example.test", base_annual_salary = 0, employee_number = "E-2", probation_months = 0 });
        using var taken = await client.PostAsJsonAsync(Employees, new { first_name = "Cy", last_name = "Blu", work_email = "cy@example.test", base_annual_salary = 1, employee_number = "E-2" });
        using var invalid = await client.PostAsJsonAsync(Employees, new
        {
            work_email = "nope",
            department_id = Guid.NewGuid(),
            team_id = Guid.NewGuid(),
            business_unit_id = Guid.NewGuid(),
            cost_center_id = Guid.NewGuid(),
            position_id = Guid.NewGuid(),
            job_grade_id = Guid.NewGuid(),
            manager_id = Guid.NewGuid(),
            user_id = Guid.NewGuid(),
            employment_type = "x",
            contract_type = "x",
            weekly_hours = 99,
            probation_months = 13,
        });
        using var denied = await reader.GetAtAsync(Employees);
        using var changed = await client.PutAsJsonAsync(item, new { last_name = "Bianchi", phone = "+41 79 000 00 00", personal_email = "a@example.test", emergency_contact = new { name = "Eva" }, metadata = new { a = 1 }, is_eu_eea_ch_citizen = true });
        using var cleared = await client.PutAsJsonAsync(item, new { phone = (string?)null, metadata = (object?)null });
        using var badChange = await client.PutAsJsonAsync(item, new { first_name = string.Empty, personal_email = "x", metadata = 3 });
        using var confirmed = await client.PostAtAsync($"{item}/complete-probation");
        using var dated = await client.PostAsJsonAsync($"{item}/complete-probation", new { confirmation_date = "2026-04-01" });
        using var badDate = await client.PostAsJsonAsync($"{item}/complete-probation", new { confirmation_date = "soon" });
        using var listed = await client.GetAtAsync($"{Employees}?employment_status=active&sort_by=last_name");
        using var none = await client.GetAtAsync($"{Employees}?department_id=nonsense");
        using var values = await client.GetAtAsync($"{Employees}?grid_values=employment_status");
        using var shown = await client.GetAtAsync(item);
        using var deleted = await client.DeleteAtAsync($"{Employees}/{second.Id()}");
        using var gone = await client.GetAtAsync($"{Employees}/{second.Id()}");
        using var missingChange = await client.PutAsJsonAsync($"{Employees}/{Guid.NewGuid()}", new { });
        using var missingConfirm = await client.PostAtAsync($"{Employees}/{Guid.NewGuid()}/complete-probation");
        using var missingDelete = await client.DeleteAtAsync($"{Employees}/{Guid.NewGuid()}");

        Assert.Equal("probation", hired.GetProperty("employment_status").GetString());
        Assert.Equal("2026-04-01", hired.GetProperty("probation_end_date").GetString());
        Assert.Equal(33.75m, hired.GetProperty("hourly_cost_rate").AsDecimal());
        Assert.Equal("onboarding", second.GetProperty("employment_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, linked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[]
        {
            "first_name", "last_name", "work_email", "base_annual_salary", "department_id", "team_id", "business_unit_id", "cost_center_id",
            "position_id", "job_grade_id", "manager_id", "user_id", "employment_type", "contract_type", "weekly_hours", "probation_months",
        })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("Ada Bianchi", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("full_name").GetString());
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        var changeErrors = await badChange.ReadJsonAsync();
        foreach (var key in new[] { "first_name", "personal_email", "metadata" })
        {
            Assert.True(changeErrors.HasError(key), key);
        }

        Assert.Equal("active", (await confirmed.ReadJsonAsync()).GetProperty("data").GetProperty("employment_status").GetString());
        Assert.Equal(HttpStatusCode.OK, dated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(["Bianchi"], (await listed.ReadJsonAsync()).Strings("last_name"));
        Assert.Empty((await none.ReadJsonAsync()).Strings("last_name"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingChange.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
    }

    /// <summary>Departments and positions build the organisation chart and the forecast.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Organisation_IsBuilt_Charted_AndForecast()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOrganisation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (team, grade, unit) = await factory.InGlobalScopeAsync(async context =>
        {
            var grade = new JobGrade { Code = "G1", Name = "Grade 1" };
            var unit = new BusinessUnit { Code = "BU", Name = "Unit" };
            var team = new Team { Code = "T1", Name = "Team" };
            grade.AssignTenant(world.Tenant);
            unit.AssignTenant(world.Tenant);
            team.AssignTenant(world.Tenant);
            context.AddRange(grade, unit, team);
            await context.SaveChangesAsync();
            return (team.Id, grade.Id, unit.Id);
        });

        var root = (await client.CreateAsync(Departments, new { code = "DEP-EXEC", name = "Executive", business_unit_id = unit })).Id();
        var child = (await client.CreateAsync(Departments, new { code = "IT", name = "IT", parent_id = root })).Id();
        using var duplicate = await client.PostAsJsonAsync(Departments, new { code = "IT", name = "Again" });
        using var invalid = await client.PostAsJsonAsync(Departments, new { parent_id = Guid.NewGuid(), manager_employee_id = Guid.NewGuid() });
        using var cycle = await client.PutAsJsonAsync($"{Departments}/{root}", new { parent_id = child });
        using var renamed = await client.PutAsJsonAsync($"{Departments}/{child}", new { name = "Technology" });
        using var codeClash = await client.PutAsJsonAsync($"{Departments}/{child}", new { code = "DEP-EXEC" });
        using var missingDepartment = await client.PutAsJsonAsync($"{Departments}/{Guid.NewGuid()}", new { name = "x" });

        var position = (await client.CreateAsync(Positions, new { code = "P1", title = "Developer", department_id = child, job_grade_id = grade, headcount_budget = 2 })).Id();
        using var samePosition = await client.PostAsJsonAsync(Positions, new { code = "P1", title = "Again" });
        using var invalidPosition = await client.PostAsJsonAsync(Positions, new { headcount_budget = -1, department_id = Guid.NewGuid() });
        var other = (await client.CreateAsync(Positions, new { code = "P2", title = "Lead" })).Id();
        using var updated = await client.PutAsJsonAsync($"{Positions}/{position}", new { is_critical_role = true, reports_to_position_id = other });
        using var self = await client.PutAsJsonAsync($"{Positions}/{position}", new { reports_to_position_id = position });
        using var positionClash = await client.PutAsJsonAsync($"{Positions}/{other}", new { code = "P1" });
        using var missingPosition = await client.PutAsJsonAsync($"{Positions}/{Guid.NewGuid()}", new { title = "x" });

        var employee = (await client.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = "ada@example.test", base_annual_salary = 48000, department_id = child, position_id = position, team_id = team })).Id();
        using var successor = await client.PatchAsJsonAsync($"{Positions}/{position}/successor", new { successor_employee_id = employee });
        using var badSuccessor = await client.PatchAsJsonAsync($"{Positions}/{position}/successor", new { readiness_level = "x" });
        using var unknownSuccessor = await client.PatchAsJsonAsync($"{Positions}/{position}/successor", new { successor_employee_id = Guid.NewGuid() });
        using var missingSuccessor = await client.PatchAsJsonAsync($"{Positions}/{Guid.NewGuid()}/successor", new { successor_employee_id = employee });
        using var departments = await client.GetAtAsync(Departments);
        using var departmentValues = await client.GetAtAsync($"{Departments}?grid_values=code");
        using var positions = await client.GetAtAsync($"{Positions}?sort_by=title");
        using var positionValues = await client.GetAtAsync($"{Positions}?grid_values=code");
        using var chart = await client.GetAtAsync(OrgChart);
        using var forecast = await client.PostAtAsync(Forecast);
        using var dated = await client.PostAsJsonAsync(Forecast, new { period_code = "2027-01" });
        using var badPeriod = await client.PostAsJsonAsync(Forecast, new { period_code = "2027-13" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "parent_id", "manager_employee_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, cycle.StatusCode);
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, codeClash.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDepartment.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, samePosition.StatusCode);
        var positionErrors = await invalidPosition.ReadJsonAsync();
        foreach (var key in new[] { "code", "title", "headcount_budget", "department_id" })
        {
            Assert.True(positionErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, positionClash.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPosition.StatusCode);
        Assert.Equal("ready_1_2_years", (await successor.ReadJsonAsync()).GetProperty("data").GetProperty("readiness_level").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSuccessor.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSuccessor.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingSuccessor.StatusCode);
        Assert.Equal(["DEP-EXEC", "IT"], (await departments.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.OK, departmentValues.StatusCode);
        Assert.Equal(["Developer", "Lead"], (await positions.ReadJsonAsync()).Strings("title"));
        Assert.Equal(HttpStatusCode.OK, positionValues.StatusCode);
        var nodes = (await chart.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, nodes[1].GetProperty("headcount").GetInt32());
        Assert.Equal(1, nodes[1].GetProperty("positions_count").GetInt32());
        var summary = (await forecast.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5400m, summary.GetProperty("estimated_payroll_outflow").AsDecimal());
        Assert.Equal(600m, summary.GetProperty("accrual_amount").AsDecimal());
        Assert.Equal("2027-01", (await dated.ReadJsonAsync()).GetProperty("data").GetProperty("period_code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
    }
}

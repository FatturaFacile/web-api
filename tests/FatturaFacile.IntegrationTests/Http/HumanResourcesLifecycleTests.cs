// <copyright file="HumanResourcesLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Lifecycle, status periods, contracts and salary components over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Employees = "/api/v1/hr/employees";
    private const string Contracts = "/api/v1/hr/contracts";
    private const string Components = "/api/v1/hr/salary-components";

    /// <summary>An employee is promoted, transferred, terminated and rehired.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Employee_IsPromoted_Transferred_Terminated_AndRehired()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrLifecycle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var department = (await client.CreateAsync("/api/v1/hr/departments", new { code = "IT", name = "IT" })).Id();
        var item = await HireAsync(client);

        var promotion = new { new_base_annual_salary = 62400, effective_date = "2026-06-01" };
        var promoted = await client.CreateAsync($"{item}/promote", promotion);
        using var duplicate = await client.PostAsJsonAsync($"{item}/promote", promotion);
        using var badPromotion = await client.PostAsJsonAsync($"{item}/promote", new { new_position_id = Guid.NewGuid(), new_job_grade_id = Guid.NewGuid() });
        var transferred = await client.CreateAsync($"{item}/transfer", new { to_department_id = department, reason = "Move" });
        using var badTransfer = await client.PostAsJsonAsync($"{item}/transfer", new { to_department_id = Guid.NewGuid(), to_team_id = Guid.NewGuid(), to_business_unit_id = Guid.NewGuid(), to_cost_center_id = Guid.NewGuid(), to_position_id = Guid.NewGuid(), to_manager_id = Guid.NewGuid() });
        using var denied = await reader.PostAsJsonAsync($"{item}/transfer", new { });
        using var early = await client.PostAsJsonAsync($"{item}/rehire", new { });
        using var badTermination = await client.PostAsJsonAsync($"{item}/terminate", new { terminated_by = "x", offboarding_template_id = Guid.NewGuid() });
        using var terminated = await client.PostAsJsonAsync($"{item}/terminate", new { termination_date = "2026-09-30", reason = "Leaving", start_offboarding = false, terminated_by = "employee" });
        using var again = await client.PostAsJsonAsync($"{item}/terminate", new { termination_date = "2026-09-30", reason = "Leaving" });
        using var promoteGone = await client.PostAsJsonAsync($"{item}/promote", new { new_base_annual_salary = 1 });
        using var transferGone = await client.PostAsJsonAsync($"{item}/transfer", new { });
        using var contractGone = await client.PostAsJsonAsync($"{item}/contracts", Contract("2027-01-01"));
        using var rehired = await client.PostAsJsonAsync($"{item}/rehire", new { rehire_date = "2027-01-01" });
        using var missing = await client.PostAsJsonAsync($"{Employees}/{Guid.NewGuid()}/transfer", new { });

        Assert.Equal("promoted", promoted.GetProperty("to_status").GetString());
        Assert.Equal(52000m, promoted.GetProperty("from_salary").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        var errors = await badPromotion.ReadJsonAsync();
        foreach (var key in new[] { "new_base_annual_salary", "new_position_id", "new_job_grade_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(department, transferred.GetProperty("to_department_id").GetString());
        var transferErrors = await badTransfer.ReadJsonAsync();
        foreach (var key in new[] { "to_department_id", "to_team_id", "to_business_unit_id", "to_cost_center_id", "to_position_id", "to_manager_id" })
        {
            Assert.True(transferErrors.HasError(key), key);
        }

        var terminationErrors = await badTermination.ReadJsonAsync();
        foreach (var key in new[] { "termination_date", "reason", "terminated_by", "offboarding_template_id" })
        {
            Assert.True(terminationErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("terminated", await StatusAsync(terminated));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, promoteGone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, transferGone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, contractGone.StatusCode);
        Assert.Equal("active", await StatusAsync(rehired));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>Suspension and parental leave start and end with their transition rules.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task StatusPeriods_Start_AndEnd()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrStatusPeriods");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = await HireAsync(client);

        using var noReason = await client.PostAsJsonAsync($"{item}/suspend", new { });
        using var backwards = await client.PostAsJsonAsync($"{item}/suspend", new { reason = "Inquiry", effective_date = "2026-05-02", ends_on = "2026-05-01" });
        using var suspended = await client.PostAsJsonAsync($"{item}/suspend", new { reason = "Inquiry", effective_date = "2026-05-02" });
        using var twice = await client.PostAsJsonAsync($"{item}/parental-leave/start", new { });
        using var wrongEnd = await client.PostAsJsonAsync($"{item}/parental-leave/end", new { });
        using var tooEarly = await client.PostAsJsonAsync($"{item}/reinstate", new { effective_date = "2026-05-01" });
        using var reinstated = await client.PostAsJsonAsync($"{item}/reinstate", new { effective_date = "2026-05-09", reason = "ab" });
        using var back = await client.PostAsJsonAsync($"{item}/reinstate", new { effective_date = "2026-05-09" });
        using var leave = await client.PostAtAsync($"{item}/parental-leave/start");
        using var ended = await client.PostAtAsync($"{item}/parental-leave/end");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal("suspended", await StatusAsync(suspended));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongEnd.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reinstated.StatusCode);
        Assert.Equal("probation", await StatusAsync(back));
        Assert.Equal("parental_leave", await StatusAsync(leave));
        Assert.Equal("probation", await StatusAsync(ended));
    }

    /// <summary>A new contract supersedes the active one and its salary components follow it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contracts_SupersedeEachOther_WithSalaryComponents()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrContracts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = await HireAsync(client);
        var component = new { wage_type_code = "1000", description = "Allowance", amount = 100.5m };

        var contract = await client.CreateAsync($"{item}/contracts", Contract("2026-03-01", new[] { component }));
        var id = contract.Id();
        var componentId = contract.GetProperty("salary_components")[0].GetProperty("id").GetString();
        using var notAfter = await client.PostAsJsonAsync($"{item}/contracts", Contract("2026-03-01"));
        using var invalid = await client.PostAsJsonAsync($"{item}/contracts", new
        {
            end_date = "2026-01-01",
            start_date = "2026-02-01",
            currency = "X",
            weekly_hours = 0,
            fte_percentage = 101,
            base_annual_salary = 1.234m,
            job_grade_id = Guid.NewGuid(),
            collective_agreement_id = Guid.NewGuid(),
            collective_agreement_level_id = Guid.NewGuid(),
            notice_period_value = 1,
            notice_period_employer_unit = "days",
            installments_per_year = 16,
            salary_components = new[] { new { amount = "x" } },
        });
        using var changed = await client.PutAsJsonAsync($"{Contracts}/{id}", new { job_title = "Lead", terms = new { car = true }, notice_period_value = 2, notice_period_unit = "months" });
        using var badDate = await client.PutAsJsonAsync($"{Contracts}/{id}", new { end_date = "2026-01-01" });
        var added = await client.CreateAsync($"{Contracts}/{id}/salary-components", component);
        using var updated = await client.PutAsJsonAsync($"{Components}/{added.Id()}", new { amount = 120, frequency = "annual" });
        using var badRange = await client.PutAsJsonAsync($"{Components}/{added.Id()}", new { valid_to = "2026-01-01" });
        using var deleted = await client.DeleteAtAsync($"{Components}/{added.Id()}");
        using var gone = await client.DeleteAtAsync($"{Components}/{added.Id()}");
        _ = await client.CreateAsync($"{item}/contracts", Contract("2026-07-01"));
        using var oldChange = await client.PutAsJsonAsync($"{Contracts}/{id}", new { notes = "x" });
        using var oldAdd = await client.PostAsJsonAsync($"{Contracts}/{id}/salary-components", component);
        using var oldComponent = await client.PutAsJsonAsync($"{Components}/{componentId}", new { amount = 1 });
        using var taken = await client.PostAsJsonAsync($"{item}/contracts", new { contract_number = contract.GetProperty("contract_number").GetString(), contract_type = "permanent", job_title = "Dev", start_date = "2026-08-01", weekly_hours = 40, base_annual_salary = 1 });
        using var listed = await client.GetAtAsync($"{item}/contracts");
        using var values = await client.GetAtAsync($"{item}/contracts?grid_values=status");
        using var missing = await client.GetAtAsync($"{Employees}/{Guid.NewGuid()}/contracts");
        using var missingContract = await client.PutAsJsonAsync($"{Contracts}/{Guid.NewGuid()}", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAfter.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[]
        {
            "contract_type", "job_title", "end_date", "currency", "weekly_hours", "fte_percentage", "base_annual_salary", "collective_agreement_id",
            "collective_agreement_level_id", "notice_period_unit", "notice_period_employer_value", "installments_per_year", "salary_components.0.amount",
        })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRange.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, oldChange.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, oldAdd.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, oldComponent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, rows.GetArrayLength());
        Assert.Equal("2026-06-30", rows[1].GetProperty("end_date").GetString());
        Assert.Equal("amended", rows[1].GetProperty("status").GetString());
        Assert.Equal("2026-06-30", rows[1].GetProperty("salary_components")[0].GetProperty("valid_to").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingContract.StatusCode);
    }

    private static object Contract(string start, object? components = null) => new
    {
        contract_type = "permanent",
        job_title = "Developer",
        start_date = start,
        weekly_hours = 32,
        fte_percentage = 80,
        base_annual_salary = 41600,
        salary_components = components ?? Array.Empty<object>(),
    };

    private static async Task<string> HireAsync(HttpClient client)
    {
        var hired = await client.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = "ada@example.test", base_annual_salary = 52000, hire_date = "2026-01-01" });
        return $"{Employees}/{hired.Id()}";
    }

    private static async Task<string?> StatusAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        return body.GetProperty("data").GetProperty("employment_status").GetString();
    }
}

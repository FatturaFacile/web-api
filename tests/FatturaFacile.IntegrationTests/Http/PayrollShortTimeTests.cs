// <copyright file="PayrollShortTimeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The short-time work cases and claims over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollShortTimeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll/short-time";

    /// <summary>A case gets a claim that is calculated, recalculated, applied to the payroll and exported.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Claim_IsCalculated_Applied_AndExported()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollShortTime");
        var other = await factory.SeedPurchasesWorldAsync("PayrollShortTimeOther");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cleo = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri");
        var dave = await factory.SeedEmployeeAsync(world.Tenant, "Dave", "Gialli");
        await factory.UpdateEmployeeAsync(anna, e => e.BaseAnnualSalary = 120_000m);
        await factory.UpdateEmployeeAsync(ben, e => e.BaseAnnualSalary = 60_000m);
        await factory.UpdateEmployeeAsync(cleo, e => e.BaseAnnualSalary = 60_000m);
        await factory.UpdateEmployeeAsync(dave, e => e.BaseAnnualSalary = 200_000m);
        var department = await factory.SeedDepartmentAsync(world.Tenant, "Production");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var created = await owner.PostAsJsonAsync($"{Root}/cases", new
        {
            kind = "economic",
            department_id = department,
            cause = "Fewer orders",
            notified_on = "2026-02-20",
            is_urgent = true,
            starts_on = "2026-03-01",
            ends_on = "2026-05-31",
            authority_reference = "KA-2026-1",
        });
        var shortTimeCase = (await created.ReadJsonAsync()).GetProperty("data");
        var caseId = shortTimeCase.GetProperty("id").GetString();
        using var plain = await owner.PostAsJsonAsync($"{Root}/cases", new { kind = "weather", cause = "Snow", starts_on = "2026-01-10" });
        using var listed = await owner.GetAsync($"{Root}/cases");
        var firstList = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        using var calculated = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new
        {
            year = 2026,
            month = 3,
            employees = new object[]
            {
                new { employee_id = anna, target_hours = 160, worked_hours = 100, absence_hours = 0, overtime_hours = 0, regular_allowances = 0, consented = true },
                new { employee_id = ben, target_hours = 160, worked_hours = 120, absence_hours = 10, overtime_hours = 10, consented = true },
                new { employee_id = cleo, target_hours = 160, worked_hours = 0, consented = false },
                new { employee_id = dave, target_hours = 160, worked_hours = 0, consented = true },
            },
        });
        var claim = (await calculated.ReadJsonAsync()).GetProperty("data");
        var claimId = claim.GetProperty("id").GetString();
        var lines = claim.GetProperty("lines").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("economic", shortTimeCase.GetProperty("kind").GetString());
        Assert.Equal(department.ToString(), shortTimeCase.GetProperty("department_id").GetString());
        Assert.True(shortTimeCase.GetProperty("is_urgent").GetBoolean());
        Assert.Equal("2026-05-31", shortTimeCase.GetProperty("ends_on").GetString());
        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        Assert.Equal(2, firstList.Length);
        Assert.Equal(0, firstList[0].GetProperty("claims").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, calculated.StatusCode);
        Assert.Equal("calculated", claim.GetProperty("status").GetString());
        Assert.Equal("240.00", claim.GetProperty("total_lost_hours").GetString());
        Assert.Equal("13380.00", claim.GetProperty("total_compensation").GetString());
        Assert.Equal(4, lines.Length);
        var annaLine = Line(lines, "Anna Verdi");
        Assert.Equal("10000.00", annaLine.GetProperty("insured_salary").GetString());
        Assert.Equal("62.5000", annaLine.GetProperty("hourly_wage").GetString());
        Assert.Equal("60.00", annaLine.GetProperty("lost_hours").GetString());
        Assert.Equal("3000.00", annaLine.GetProperty("compensation").GetString());
        Assert.Equal("20.00", Line(lines, "Ben Rossi").GetProperty("lost_hours").GetString());
        Assert.Equal("500.00", Line(lines, "Ben Rossi").GetProperty("compensation").GetString());
        Assert.Equal("0.00", Line(lines, "Cleo Neri").GetProperty("compensation").GetString());
        Assert.False(Line(lines, "Cleo Neri").GetProperty("consented").GetBoolean());
        Assert.Equal("12350.00", Line(lines, "Dave Gialli").GetProperty("insured_salary").GetString());
        Assert.Equal("9880.00", Line(lines, "Dave Gialli").GetProperty("compensation").GetString());

        using var recalculated = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new
        {
            year = 2026,
            month = 3,
            employees = new object[] { new { employee_id = anna, target_hours = 160, worked_hours = 80, regular_allowances = 500, consented = true } },
        });
        var again = (await recalculated.ReadJsonAsync()).GetProperty("data");
        using var shown = await owner.GetAsync($"{Root}/claims/{claimId}");
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        using var caseList = await owner.GetAsync($"{Root}/cases");
        var claimsOfCase = (await caseList.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(c => string.Equals(c.GetProperty("id").GetString(), caseId, StringComparison.Ordinal)).GetProperty("claims");
        Assert.Equal(claimId, again.GetProperty("id").GetString());
        Assert.Equal(1, again.GetProperty("lines").GetArrayLength());
        Assert.Equal("10500.00", again.GetProperty("lines")[0].GetProperty("insured_salary").GetString());
        Assert.Equal("4200.00", again.GetProperty("total_compensation").GetString());
        Assert.Equal("4200.00", detail.GetProperty("total_compensation").GetString());
        Assert.Equal(1, claimsOfCase.GetArrayLength());
        Assert.Equal(0, claimsOfCase[0].GetProperty("lines").GetArrayLength());

        using var otherMonth = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { year = 2026, month = 4, employees = new[] { new { employee_id = ben, target_hours = 160, worked_hours = 0, consented = true } } });
        using var defaultMonth = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = new[] { new { employee_id = ben } } });
        var defaulted = (await defaultMonth.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, otherMonth.StatusCode);
        Assert.Equal(DateTime.UtcNow.Year, defaulted.GetProperty("year").GetInt32());
        Assert.Equal("0.00", defaulted.GetProperty("total_compensation").GetString());

        using var applied = await owner.PostAsync($"{Root}/claims/{claimId}/apply", content: null);
        var appliedClaim = (await applied.ReadJsonAsync()).GetProperty("data");
        using var appliedAgain = await owner.PostAsync($"{Root}/claims/{claimId}/apply", content: null);
        using var locked = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { year = 2026, month = 3, employees = new[] { new { employee_id = anna } } });
        using var inputs = await owner.GetAsync($"{PayrollTestSupport.Root}/payroll/inputs?year=2026&month=3&employee_id={anna}");
        var input = (await inputs.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(i => string.Equals(i.GetProperty("wage_type_code").GetString(), "2030", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        Assert.Equal("applied", appliedClaim.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, appliedClaim.GetProperty("applied_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, appliedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal("4200.00", input.GetProperty("amount").GetString());
        Assert.Equal("80.0000", input.GetProperty("quantity").GetString());

        using var export = await owner.GetAsync($"{Root}/claims/{claimId}/export");
        var csv = await export.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.Equal("text/csv", export.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Short_time_claim_2026-03.csv", export.Content.Headers.ContentDisposition?.FileName);
        Assert.StartsWith("employee;consented;target_hours", csv.TrimStart('\uFEFF'), StringComparison.Ordinal);
        Assert.Contains("\"Anna Verdi\";1;160.00;80.00", csv, StringComparison.Ordinal);

        using var otherCases = await otherOwner.GetAsync($"{Root}/cases");
        using var foreignShow = await otherOwner.GetAsync($"{Root}/claims/{claimId}");
        using var foreignApply = await otherOwner.PostAsync($"{Root}/claims/{claimId}/apply", content: null);
        using var foreignExport = await otherOwner.GetAsync($"{Root}/claims/{claimId}/export");
        using var foreignClaim = await otherOwner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = new[] { new { employee_id = anna } } });
        Assert.Equal(0, (await otherCases.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignApply.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignExport.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignClaim.StatusCode);
    }

    /// <summary>The short-time work routes answer 404, 422, 403 and 401 as they should.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task ShortTime_RejectsBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollShortTimeErrors");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknown = Guid.NewGuid();
        using var created = await owner.PostAsJsonAsync($"{Root}/cases", new { kind = "other", cause = "Audit", starts_on = "2026-03-01" });
        var caseId = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var noBody = await owner.PostAsync($"{Root}/cases", content: null);
        using var badCase = await owner.PostAsJsonAsync($"{Root}/cases", new
        {
            kind = "holiday",
            cause = new string('c', 2001),
            starts_on = "2026-03-10",
            ends_on = "2026-03-01",
            authority_reference = new string('r', 121),
            is_urgent = (bool?)null,
        });
        var caseErrors = await badCase.ReadJsonAsync();
        using var unknownDepartment = await owner.PostAsJsonAsync($"{Root}/cases", new { kind = "other", cause = "Audit", starts_on = "2026-03-01", department_id = unknown });
        using var badDate = await owner.PostAsJsonAsync($"{Root}/cases", new { kind = "other", cause = "Audit", starts_on = "March" });
        using var noEmployees = await owner.PostAsync($"{Root}/cases/{caseId}/claims", content: null);
        using var emptyEmployees = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = Array.Empty<object>() });
        using var badClaim = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new
        {
            year = 1999,
            month = 13,
            employees = new object[]
            {
                new { employee_id = anna, target_hours = 401, worked_hours = -1, absence_hours = 500, overtime_hours = 401, regular_allowances = -1 },
                new { employee_id = anna },
                new { target_hours = 100 },
            },
        });
        var claimErrors = await badClaim.ReadJsonAsync();
        using var typedClaim = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = new object[] { new { employee_id = "x", target_hours = "many", consented = "yes" } } });
        using var textEmployees = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = 5 });
        using var unknownEmployee = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = new[] { new { employee_id = unknown } } });
        var tooMany = Enumerable.Range(0, 1001).Select(_ => new { employee_id = Guid.NewGuid() }).ToArray();
        using var manyEmployees = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = tooMany });
        using var unknownCase = await owner.PostAsJsonAsync($"{Root}/cases/{unknown}/claims", new { employees = new[] { new { employee_id = anna } } });
        using var unknownShow = await owner.GetAsync($"{Root}/claims/{unknown}");
        using var unknownApply = await owner.PostAsync($"{Root}/claims/{unknown}/apply", content: null);
        using var unknownExport = await owner.GetAsync($"{Root}/claims/{unknown}/export");
        using var forbiddenList = await member.GetAsync($"{Root}/cases");
        using var forbiddenStore = await member.PostAsJsonAsync($"{Root}/cases", new { kind = "other", cause = "Audit", starts_on = "2026-03-01" });
        using var forbiddenClaim = await member.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { employees = new[] { new { employee_id = anna } } });
        using var forbiddenShow = await member.GetAsync($"{Root}/claims/{unknown}");
        using var forbiddenApply = await member.PostAsync($"{Root}/claims/{unknown}/apply", content: null);
        using var forbiddenExport = await member.GetAsync($"{Root}/claims/{unknown}/export");
        using var unauthorized = await anonymous.GetAsync($"{Root}/cases");
        using var unauthorizedStore = await anonymous.PostAsJsonAsync($"{Root}/cases", new { kind = "other" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.True((await noBody.ReadJsonAsync()).HasError("kind"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCase.StatusCode);
        foreach (var field in new[] { "kind", "cause", "ends_on", "authority_reference", "is_urgent" })
        {
            Assert.True(caseErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownDepartment.StatusCode);
        Assert.True((await unknownDepartment.ReadJsonAsync()).HasError("department_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noEmployees.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyEmployees.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badClaim.StatusCode);
        foreach (var field in new[]
        {
            "year", "month", "employees.0.target_hours", "employees.0.worked_hours", "employees.0.absence_hours", "employees.0.overtime_hours",
            "employees.0.regular_allowances", "employees.1.employee_id", "employees.2.employee_id",
        })
        {
            Assert.True(claimErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typedClaim.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, textEmployees.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.True((await unknownEmployee.ReadJsonAsync()).HasError("employees.0.employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, manyEmployees.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownCase.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownApply.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownExport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenClaim.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenApply.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenExport.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedStore.StatusCode);
    }

    private static JsonElement Line(IEnumerable<JsonElement> lines, string name) =>
        lines.Single(l => string.Equals(l.GetProperty("employee_name").GetString(), name, StringComparison.Ordinal));
}

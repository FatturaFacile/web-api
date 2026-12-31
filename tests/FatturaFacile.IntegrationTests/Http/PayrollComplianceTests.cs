// <copyright file="PayrollComplianceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The child allowance overview, the permit alerts and the salary declaration of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollComplianceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>The overview prices the children with the family allowance rate of the canton of work.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task ChildAllowances_UseTheRateOfTheCanton()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollAllowances");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cara = await factory.SeedEmployeeAsync(world.Tenant, "Cara", "Neri");
        await factory.SeedProfileAsync(world.Tenant, anna, p => p.WorkCanton = "ti");
        await factory.SeedProfileAsync(world.Tenant, ben, p => p.WorkCanton = "XX");
        await factory.SeedRateAsync(world.Tenant, "TI", "2020-01-01", 200m, 250m);
        await factory.SeedRateAsync(world.Tenant, "TI", "2025-01-01", 215m, 268m);
        await factory.SeedRateAsync(null, "TI", "2026-07-01", 999m, 999m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        foreach (var child in new object[]
        {
            new { employee_id = anna, first_name = "Luca", date_of_birth = "2018-05-05" },
            new { employee_id = anna, first_name = "Mia", date_of_birth = "2009-03-03", in_education = true, education_end_date = "2030-01-01" },
            new { employee_id = anna, first_name = "Old", date_of_birth = "2000-03-03" },
            new { employee_id = anna, first_name = "Skipped", date_of_birth = "2018-05-05", allowance_eligible = false },
            new { employee_id = ben, first_name = "Zoe", date_of_birth = "2020-01-01" },
            new { employee_id = cara, first_name = "Kim", date_of_birth = "2020-01-01" },
        })
        {
            using var created = await owner.PostAsJsonAsync($"{Root}/children", child);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        }

        using var response = await owner.GetAsync($"{Root}/children/allowances?year=2026&month=6");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(6, data.GetProperty("month").GetInt32());
        Assert.Equal(3, data.GetProperty("child_count").GetInt32());
        Assert.Equal(1, data.GetProperty("education_count").GetInt32());
        Assert.Equal("483.00", data.GetProperty("monthly_total").GetString());
        var employees = data.GetProperty("employees");
        Assert.Equal(3, employees.GetArrayLength());
        Assert.Equal("Anna Verdi", employees[0].GetProperty("employee_name").GetString());
        Assert.Equal("TI", employees[0].GetProperty("work_canton").GetString());
        Assert.True(employees[0].GetProperty("rate_found").GetBoolean());
        Assert.Equal(1, employees[0].GetProperty("child_count").GetInt32());
        Assert.Equal(1, employees[0].GetProperty("education_count").GetInt32());
        Assert.Equal("483.00", employees[0].GetProperty("monthly_total").GetString());
        var annaChildren = employees[0].GetProperty("children");
        Assert.Equal(3, annaChildren.GetArrayLength());
        Assert.Equal("none", annaChildren[0].GetProperty("category").GetString());
        Assert.Equal(JsonValueKind.Null, annaChildren[0].GetProperty("monthly_amount").ValueKind);
        Assert.Equal("education", annaChildren[1].GetProperty("category").GetString());
        Assert.Equal("268.00", annaChildren[1].GetProperty("monthly_amount").GetString());
        Assert.Equal("child", annaChildren[2].GetProperty("category").GetString());
        Assert.Equal(8, annaChildren[2].GetProperty("age").GetInt32());
        Assert.Equal("Ben Rossi", employees[1].GetProperty("employee_name").GetString());
        Assert.False(employees[1].GetProperty("rate_found").GetBoolean());
        Assert.Equal("0.00", employees[1].GetProperty("monthly_total").GetString());
        Assert.Equal("Cara Neri", employees[2].GetProperty("employee_name").GetString());
        Assert.Equal(JsonValueKind.Null, employees[2].GetProperty("work_canton").ValueKind);

        using var later = await owner.GetAsync($"{Root}/children/allowances?year=2026&month=7&employee_id={anna}");
        var laterData = (await later.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, laterData.GetProperty("employees").GetArrayLength());
        Assert.Equal("1998.00", laterData.GetProperty("monthly_total").GetString());

        using var unborn = await owner.GetAsync($"{Root}/children/allowances?year=2000&month=1&employee_id={anna}");
        Assert.Equal(0, (await unborn.ReadJsonAsync()).GetProperty("data").GetProperty("employees").GetArrayLength());

        using var missing = await owner.GetAsync($"{Root}/children/allowances");
        var missingErrors = await missing.ReadJsonAsync();
        using var badRange = await owner.GetAsync($"{Root}/children/allowances?year=1999&month=13");
        using var badType = await owner.GetAsync($"{Root}/children/allowances?year=x&month=1");
        using var unknownEmployee = await owner.GetAsync($"{Root}/children/allowances?year=2026&month=1&employee_id={Guid.NewGuid()}");
        using var forbidden = await member.GetAsync($"{Root}/children/allowances?year=2026&month=1");
        using var unauthorized = await anonymous.GetAsync($"{Root}/children/allowances?year=2026&month=1");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True(missingErrors.HasError("year"));
        Assert.True(missingErrors.HasError("month"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRange.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The permit alerts list the expired permits and those that end inside the window.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task PermitAlerts_ListExpiredAndExpiringPermits()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollPermits");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cara = await factory.SeedEmployeeAsync(world.Tenant, "Cara", "Neri");
        var dan = await factory.SeedEmployeeAsync(world.Tenant, "Dan", "Blu");
        await factory.SeedProfileAsync(world.Tenant, anna, p =>
        {
            p.SwissPermitType = "G";
            p.SwissPermitValidUntil = new DateOnly(2026, 5, 1);
        });
        await factory.SeedProfileAsync(world.Tenant, ben, p =>
        {
            p.SwissPermitType = "B";
            p.SwissPermitValidUntil = new DateOnly(2026, 6, 30);
        });
        await factory.SeedProfileAsync(world.Tenant, cara, p => p.SwissPermitValidUntil = new DateOnly(2027, 1, 1));
        await factory.SeedProfileAsync(world.Tenant, dan, p => p.SwissPermitType = "C");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await owner.GetAsync($"{Root}/compliance/permit-alerts?as_of=2026-06-01&warning_days=60");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("2026-06-01", data.GetProperty("as_of").GetString());
        Assert.Equal(60, data.GetProperty("warning_days").GetInt32());
        Assert.Equal(1, data.GetProperty("expired_count").GetInt32());
        Assert.Equal(1, data.GetProperty("expiring_count").GetInt32());
        var alerts = data.GetProperty("alerts");
        Assert.Equal(2, alerts.GetArrayLength());
        Assert.Equal("Anna Verdi", alerts[0].GetProperty("employee_name").GetString());
        Assert.Equal("expired", alerts[0].GetProperty("status").GetString());
        Assert.Equal(-31, alerts[0].GetProperty("days_remaining").GetInt32());
        Assert.Equal("G", alerts[0].GetProperty("permit_type").GetString());
        Assert.Equal("expiring", alerts[1].GetProperty("status").GetString());
        Assert.Equal(29, alerts[1].GetProperty("days_remaining").GetInt32());

        using var clamped = await owner.GetAsync($"{Root}/compliance/permit-alerts?as_of=2026-06-01&warning_days=9999");
        using var tiny = await owner.GetAsync($"{Root}/compliance/permit-alerts?as_of=2026-06-01&warning_days=0");
        using var defaults = await owner.GetAsync($"{Root}/compliance/permit-alerts");
        Assert.Equal(365, (await clamped.ReadJsonAsync()).GetProperty("data").GetProperty("warning_days").GetInt32());
        Assert.Equal(3, (await clamped.ReadJsonAsync()).GetProperty("data").GetProperty("alerts").GetArrayLength());
        Assert.Equal(1, (await tiny.ReadJsonAsync()).GetProperty("data").GetProperty("warning_days").GetInt32());
        Assert.Equal(90, (await defaults.ReadJsonAsync()).GetProperty("data").GetProperty("warning_days").GetInt32());

        using var badDate = await owner.GetAsync($"{Root}/compliance/permit-alerts?as_of=06/01/2026");
        using var forbidden = await member.GetAsync($"{Root}/compliance/permit-alerts");
        using var unauthorized = await anonymous.GetAsync($"{Root}/compliance/permit-alerts");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The salary declaration is built from the final payroll runs, downloaded as XML and checked.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SalaryDeclaration_IsBuilt_Downloaded_AndChecked()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollDeclaration");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), PayrollRunStatuses.Final, 5000m);
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 2), PayrollRunStatuses.Final, 5100.5m);
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 3), PayrollRunStatuses.Draft, 9999m);
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2025, 3), PayrollRunStatuses.Final, 1m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var download = await owner.GetAsync($"{Root}/compliance/salary-declaration/xml?year=2026&version=5.0");
        var xml = await download.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/xml", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal("salary-declaration-2026.xml", download.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("version=\"5.0\"", xml, StringComparison.Ordinal);
        Assert.Contains("<MonthsPaid>2</MonthsPaid>", xml, StringComparison.Ordinal);
        Assert.Contains("<GrossSalary>10100.50</GrossSalary>", xml, StringComparison.Ordinal);

        using var empty = await owner.GetAsync($"{Root}/compliance/salary-declaration/xml?year=2024");
        Assert.Contains("version=\"6.0\"", await empty.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var built = await owner.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { year = 2026 });
        var builtData = (await built.ReadJsonAsync()).GetProperty("data");
        using var sent = await owner.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { xml, year = 2026 });
        using var blankXml = await owner.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { xml = "  ", year = 2026, version = "5.0" });
        using var broken = await owner.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { xml = "<SalaryDeclaration version=\"9\"/>" });
        var brokenData = (await broken.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, built.StatusCode);
        Assert.True(builtData.GetProperty("valid").GetBoolean());
        Assert.Equal("6.0", builtData.GetProperty("version").GetString());
        Assert.Equal(0, builtData.GetProperty("errors").GetArrayLength());
        Assert.True((await sent.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
        Assert.Equal("5.0", (await blankXml.ReadJsonAsync()).GetProperty("data").GetProperty("version").GetString());
        Assert.False(brokenData.GetProperty("valid").GetBoolean());
        Assert.Equal("version_invalid", brokenData.GetProperty("errors")[0].GetProperty("code").GetString());

        using var none = await owner.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { });
        var noneErrors = await none.ReadJsonAsync();
        using var badVersion = await owner.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { year = 2026, version = "7.0" });
        using var badType = await owner.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { year = "x", xml = 5 });
        using var noYear = await owner.GetAsync($"{Root}/compliance/salary-declaration/xml");
        using var badExportVersion = await owner.GetAsync($"{Root}/compliance/salary-declaration/xml?year=2026&version=7.0");
        using var forbidden = await member.GetAsync($"{Root}/compliance/salary-declaration/xml?year=2026");
        using var forbiddenValidate = await member.PostAsJsonAsync($"{Root}/compliance/salary-declaration/validate", new { year = 2026 });
        using var unauthorized = await anonymous.GetAsync($"{Root}/compliance/salary-declaration/xml?year=2026");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True(noneErrors.HasError("year"));
        Assert.True(noneErrors.HasError("xml"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badVersion.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badExportVersion.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenValidate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}

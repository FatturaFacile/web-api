// <copyright file="PayrollConstructionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The work calendar, the hours balance and the joint commission report of the construction part of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollConstructionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll/construction";

    /// <summary>The calendar is saved and replaced by month, and the balance compares the planned hours with the clocked hours.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Calendar_IsSaved_AndTheBalanceUsesTheClockedHours()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollConstruction");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        await factory.SeedProfileAsync(world.Tenant, anna, p => p.HourlyWage = 30m);
        await factory.SeedProfileAsync(world.Tenant, ben, p => p.HourlyWage = null);
        await factory.SeedClockedDaysAsync(world.Tenant, anna, ("2026-03-02", 480, null), ("2026-03-03", 450, null), ("2025-12-31", 600, null), ("2027-01-02", 600, null));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var saved = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = new object[] { new { year = 2026, month = 3, planned_hours = 168 }, new { year = 2026, month = 4, planned_hours = 160.5 } } });
        using var replaced = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = new object[] { new { year = 2026, month = 4, planned_hours = 100 }, new { year = 2027, month = 1, planned_hours = 50 } } });
        using var otherAgreement = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "OTHER", months = new object[] { new { year = 2026, month = 3, planned_hours = 999 } } });
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(2, (await saved.ReadJsonAsync()).GetProperty("data").GetProperty("saved").GetInt32());
        Assert.Equal(2, (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("saved").GetInt32());
        Assert.Equal(HttpStatusCode.OK, otherAgreement.StatusCode);

        using var balance = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026&employee_id={anna}");
        var data = (await balance.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, balance.StatusCode);
        Assert.Equal("LMV", data.GetProperty("agreement_code").GetString());
        Assert.Equal("2026-01-01", data.GetProperty("period_start").GetString());
        Assert.Equal("2026-12-31", data.GetProperty("period_end").GetString());
        Assert.Equal("2112.00", data.GetProperty("annual_hours").GetString());
        Assert.Equal("268.00", data.GetProperty("planned_hours").GetString());
        Assert.Equal("15.50", data.GetProperty("worked_hours").GetString());
        Assert.Equal("-252.50", data.GetProperty("balance_hours").GetString());
        Assert.Equal("30.00", data.GetProperty("hourly_wage").GetString());
        Assert.Equal("5280.00", data.GetProperty("constant_monthly_wage").GetString());
        Assert.Equal("Anna Verdi", data.GetProperty("employee_name").GetString());

        using var withoutEmployee = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026");
        var plain = (await withoutEmployee.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("268.00", plain.GetProperty("planned_hours").GetString());
        Assert.Equal("0.00", plain.GetProperty("worked_hours").GetString());
        Assert.Equal("0.00", plain.GetProperty("constant_monthly_wage").GetString());

        using var benBalance = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026&employee_id={ben}");
        Assert.Equal("0.00", (await benBalance.ReadJsonAsync()).GetProperty("data").GetProperty("hourly_wage").GetString());

        await factory.SeedConstructionParametersAsync(world.Tenant, "LMV", "2025-01-01", 2000m, 1);
        await factory.SeedConstructionParametersAsync(world.Tenant, "LMV", "2026-10-01", 1800m, 10);
        using var shifted = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026&employee_id={anna}");
        var shiftedData = (await shifted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("1800.00", shiftedData.GetProperty("annual_hours").GetString());
        Assert.Equal(10, shiftedData.GetProperty("accounting_year_start_month").GetInt32());
        Assert.Equal("2026-10-01", shiftedData.GetProperty("period_start").GetString());
        Assert.Equal("2027-09-30", shiftedData.GetProperty("period_end").GetString());
        Assert.Equal("50.00", shiftedData.GetProperty("planned_hours").GetString());
        Assert.Equal("10.00", shiftedData.GetProperty("worked_hours").GetString());
        Assert.Equal("4500.00", shiftedData.GetProperty("constant_monthly_wage").GetString());

        using var older = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2025&employee_id={anna}");
        var olderData = (await older.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2000.00", olderData.GetProperty("annual_hours").GetString());
        Assert.Equal("10.00", olderData.GetProperty("worked_hours").GetString());

        using var report = await owner.GetAsync($"{Root}/joint-commission-report?agreement_code=LMV&accounting_year=2025");
        var reportData = (await report.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.Equal("2025-01-01", reportData.GetProperty("period_start").GetString());
        Assert.Equal("0.00", reportData.GetProperty("total_planned_hours").GetString());
        Assert.Equal("10.00", reportData.GetProperty("total_worked_hours").GetString());
        Assert.Equal("10.00", reportData.GetProperty("total_balance_hours").GetString());
        var employees = reportData.GetProperty("employees");
        Assert.Equal(1, employees.GetArrayLength());
        Assert.Equal("Anna Verdi", employees[0].GetProperty("employee_name").GetString());

        using var forbidden = await member.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026");
        using var forbiddenReport = await member.GetAsync($"{Root}/joint-commission-report?agreement_code=LMV&accounting_year=2026");
        using var forbiddenSave = await member.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = new object[] { new { year = 2026, month = 3, planned_hours = 1 } } });
        using var unauthorized = await anonymous.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenReport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenSave.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The construction routes reject missing or invalid fields.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task ConstructionRoutes_RejectInvalidInput()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollConstructionRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PutAsJsonAsync($"{Root}/calendar", new { });
        var emptyErrors = await empty.ReadJsonAsync();
        using var noMonths = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = Array.Empty<object>() });
        using var invalid = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = new object[] { new { year = 1999, month = 13, planned_hours = 401 }, new { } } });
        var invalidErrors = await invalid.ReadJsonAsync();
        using var duplicate = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = new object[] { new { year = 2026, month = 3, planned_hours = 1 }, new { year = 2026, month = 3, planned_hours = 2 } } });
        using var badTypes = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = new object[] { new { year = "x", month = "y", planned_hours = "z" }, 5 } });
        using var notArray = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = "x" });
        using var nullMonths = await owner.PutAsJsonAsync($"{Root}/calendar", new { agreement_code = "LMV", months = (object?)null });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyErrors.HasError("agreement_code"));
        Assert.True(emptyErrors.HasError("months"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMonths.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidErrors.HasError("months.0.year"));
        Assert.True(invalidErrors.HasError("months.0.month"));
        Assert.True(invalidErrors.HasError("months.0.planned_hours"));
        Assert.True(invalidErrors.HasError("months.1.year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullMonths.StatusCode);

        using var noQuery = await owner.GetAsync($"{Root}/hours");
        var noQueryErrors = await noQuery.ReadJsonAsync();
        using var badYear = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=1999");
        using var longCode = await owner.GetAsync($"{Root}/hours?agreement_code={new string('a', 31)}&accounting_year=2026");
        using var unknownEmployee = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026&employee_id={Guid.NewGuid()}");
        using var badEmployee = await owner.GetAsync($"{Root}/hours?agreement_code=LMV&accounting_year=2026&employee_id=x");
        using var reportNoQuery = await owner.GetAsync($"{Root}/joint-commission-report");
        using var emptyReport = await owner.GetAsync($"{Root}/joint-commission-report?agreement_code=LMV&accounting_year=2026");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noQuery.StatusCode);
        Assert.True(noQueryErrors.HasError("agreement_code"));
        Assert.True(noQueryErrors.HasError("accounting_year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longCode.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reportNoQuery.StatusCode);
        Assert.Equal(HttpStatusCode.OK, emptyReport.StatusCode);
        Assert.Equal(0, (await emptyReport.ReadJsonAsync()).GetProperty("data").GetProperty("employees").GetArrayLength());
    }
}

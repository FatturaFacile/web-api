// <copyright file="PayrollExportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The declarations and the exchange files of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollExportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll/exports";

    /// <summary>The tax certificate, the F24 form and the social security declaration add up the final payslips.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Declarations_AddUp_TheFinalPayslips()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollDeclarations");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        await factory.SeedProfileAsync(world.Tenant, anna, p =>
        {
            p.WorkCanton = "ZH";
            p.ItalianTaxCode = "VRDNNA85A41F205Z";
        });
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), PayrollRunStatuses.Final, 5_000m, ("9050", -300m), ("9000", -250m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 2), PayrollRunStatuses.Final, 5_100.5m, ("9050", -310m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 3), PayrollRunStatuses.Draft, 9_999m);
        _ = await factory.SeedPayslipAsync(world.Tenant, ben, (2026, 1), PayrollRunStatuses.Final, 4_000m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var certificate = await owner.GetAsync($"{Root}/cu?year=2026&version=5.0");
        var cu = (await certificate.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, certificate.StatusCode);
        Assert.Equal("certificazione_unica", cu.GetProperty("kind").GetString());
        Assert.Equal("5.0", cu.GetProperty("version").GetString());
        Assert.Equal(2, cu.GetProperty("employees").GetArrayLength());
        Assert.Equal("Anna Verdi", cu.GetProperty("employees")[0].GetProperty("employee_name").GetString());
        Assert.Equal("10100.50", cu.GetProperty("employees")[0].GetProperty("gross_salary").GetString());
        Assert.Equal("610.00", cu.GetProperty("employees")[0].GetProperty("withholding_tax").GetString());
        Assert.Equal("VRDNNA85A41F205Z", cu.GetProperty("employees")[0].GetProperty("italian_tax_code").GetString());
        Assert.Equal("14100.50", cu.GetProperty("total_gross_salary").GetString());
        Assert.Equal("610.00", cu.GetProperty("total_withholding_tax").GetString());
        using var defaultVersion = await owner.GetAsync($"{Root}/cu?year=2026");
        Assert.Equal("6.0", (await defaultVersion.ReadJsonAsync()).GetProperty("data").GetProperty("version").GetString());

        using var f24 = await owner.GetAsync($"{Root}/f24?year=2026&month=1");
        var form = (await f24.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("f24", form.GetProperty("kind").GetString());
        Assert.Equal(1, form.GetProperty("month").GetInt32());
        Assert.Equal("1001", form.GetProperty("payments")[0].GetProperty("tax_code").GetString());
        Assert.Equal("300.00", form.GetProperty("payments")[0].GetProperty("amount").GetString());
        using var emptyMonth = await owner.GetAsync($"{Root}/f24?year=2026&month=5");
        Assert.Equal(0, (await emptyMonth.ReadJsonAsync()).GetProperty("data").GetProperty("payments").GetArrayLength());

        using var uniemens = await owner.GetAsync($"{Root}/uniemens?year=2026&month=2");
        var declaration = (await uniemens.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("uniemens", declaration.GetProperty("kind").GetString());
        Assert.Equal(1, declaration.GetProperty("employees").GetArrayLength());
        Assert.Equal("5100.50", declaration.GetProperty("employees")[0].GetProperty("gross_salary").GetString());

        using var noYear = await owner.GetAsync($"{Root}/cu");
        using var badVersion = await owner.GetAsync($"{Root}/cu?year=2026&version=7.0");
        using var noMonth = await owner.GetAsync($"{Root}/f24?year=2026");
        using var badMonth = await owner.GetAsync($"{Root}/uniemens?year=2026&month=13");
        using var badYear = await owner.GetAsync($"{Root}/uniemens?year=1999&month=1");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badVersion.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);

        foreach (var path in new[] { "cu?year=2026", "f24?year=2026&month=1", "uniemens?year=2026&month=1", "salary-declaration?year=2026", "frontier-exchange?year=2026", "joint-commission-report?agreement_code=LMV&accounting_year=2026", "withholding-statement?year=2026&period_type=annual&period=1&canton=ZH" })
        {
            using var forbidden = await member.GetAsync($"{Root}/{path}");
            using var unauthorized = await anonymous.GetAsync($"{Root}/{path}");
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        }
    }

    /// <summary>The salary declaration and the withholding statement are downloaded as files.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SalaryDeclaration_AndWithholdingStatement_AreDownloaded()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollStatements");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        await factory.SeedProfileAsync(world.Tenant, anna, p => p.WorkCanton = "ZH");
        await factory.SeedProfileAsync(world.Tenant, ben, p => p.WorkCanton = "BE");
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), PayrollRunStatuses.Final, 5_000m, ("9050", -300m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 5), PayrollRunStatuses.Final, 6_000m, ("9050", -400m));
        _ = await factory.SeedPayslipAsync(world.Tenant, ben, (2026, 1), PayrollRunStatuses.Final, 4_000m, ("9050", -200m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var xml = await owner.GetAsync($"{Root}/salary-declaration?year=2026&version=5.0");
        var text = await xml.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, xml.StatusCode);
        Assert.Equal("application/xml", xml.Content.Headers.ContentType?.MediaType);
        Assert.Equal("salary-declaration-2026.xml", xml.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("<GrossSalary>11000.00</GrossSalary>", text, StringComparison.Ordinal);

        using var monthly = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=monthly&period=1&canton=ZH");
        var monthlyCsv = await monthly.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, monthly.StatusCode);
        Assert.Equal("text/csv", monthly.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Withholding_statement_ZH_2026_monthly_1.csv", monthly.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("Anna Verdi", monthlyCsv, StringComparison.Ordinal);
        Assert.Contains("5000.00", monthlyCsv, StringComparison.Ordinal);
        Assert.DoesNotContain("Ben Rossi", monthlyCsv, StringComparison.Ordinal);

        using var quarterly = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=quarterly&period=1&canton=ZH");
        using var secondQuarter = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=quarterly&period=2&canton=ZH");
        using var annual = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=annual&period=1&canton=ZH");
        Assert.DoesNotContain("6000.00", await quarterly.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("6000.00", await secondQuarter.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("11000.00", await annual.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var invalidPeriod = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=monthly&period=13&canton=ZH");
        using var invalidAnnual = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=annual&period=2&canton=ZH");
        using var zeroPeriod = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=quarterly&period=0&canton=ZH");
        using var noParameters = await owner.GetAsync($"{Root}/withholding-statement");
        using var badType = await owner.GetAsync($"{Root}/withholding-statement?year=2026&period_type=weekly&period=1&canton=XX");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidAnnual.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zeroPeriod.StatusCode);
        var none = await noParameters.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noParameters.StatusCode);
        Assert.True(none.HasError("year"));
        Assert.True(none.HasError("period_type"));
        Assert.True(none.HasError("period"));
        Assert.True(none.HasError("canton"));
        var bad = await badType.ReadJsonAsync();
        Assert.True(bad.HasError("period_type"));
        Assert.True(bad.HasError("canton"));
    }

    /// <summary>The frontier exchange file lists the covered workers and the joint commission report lists the workers paid by the hour.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task FrontierExchange_AndJointCommissionReport_AreDownloaded()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollExchange");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var cleo = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri");
        await factory.SeedProfileAsync(world.Tenant, anna, p =>
        {
            p.ResidenceCountry = "IT";
            p.WorkCanton = "TI";
            p.SwissPermitType = "G";
            p.FrontierMunicipalityIstat = "013075";
            p.FrontierContinuousSince = new DateOnly(2019, 1, 1);
            p.ItalianTaxCode = "VRDNNA85A41F205Z";
            p.HourlyWage = 30m;
        });
        await factory.SeedProfileAsync(world.Tenant, cleo, p => p.ResidenceCountry = "CH");
        await factory.SeedWorkLogsAsync(world.Tenant, anna, ("2026-03-02", "swiss_office", 1m), ("2026-03-03", "swiss_office", 0.5m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), PayrollRunStatuses.Final, 5_000m, ("9050", -450m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var exchange = await owner.GetAsync($"{Root}/frontier-exchange?year=2026");
        var csv = await exchange.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, exchange.StatusCode);
        Assert.Equal("Frontier_exchange_2026.csv", exchange.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("Anna Verdi", csv, StringComparison.Ordinal);
        Assert.Contains("VRDNNA85A41F205Z", csv, StringComparison.Ordinal);
        Assert.Contains("1.5", csv, StringComparison.Ordinal);
        Assert.Contains("5000.00", csv, StringComparison.Ordinal);
        Assert.Contains("450.00", csv, StringComparison.Ordinal);
        Assert.DoesNotContain("Cleo Neri", csv, StringComparison.Ordinal);

        using var report = await owner.GetAsync($"{Root}/joint-commission-report?agreement_code=LMV&accounting_year=2026");
        var reportCsv = await report.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.Equal("Joint_commission_LMV_2026.csv", report.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("Anna Verdi", reportCsv, StringComparison.Ordinal);
        Assert.Contains("30.00", reportCsv, StringComparison.Ordinal);

        using var noYear = await owner.GetAsync($"{Root}/frontier-exchange");
        using var noAgreement = await owner.GetAsync($"{Root}/joint-commission-report");
        using var unknownEmployee = await owner.GetAsync($"{Root}/joint-commission-report?agreement_code=LMV&accounting_year=2026&employee_id={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAgreement.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unknownEmployee.StatusCode);
    }
}

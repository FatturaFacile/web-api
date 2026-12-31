// <copyright file="PayrollFrontierStatementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The payslip breakdown, the Art. 165 statement and the municipal compensation of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollFrontierStatementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root;

    /// <summary>The statement is calculated, frozen, replaced by a second freeze and validated.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Statement_IsCalculated_AndFrozen()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollStatement");
        var bruno = await factory.SeedEmployeeAsync(world.Tenant, "Bruno", "Neri", hired: "2024-02-01");
        await factory.SeedProfileAsync(world.Tenant, bruno, p =>
        {
            p.ResidenceCountry = "IT";
            p.WorkCanton = "TI";
            p.SwissPermitType = "G";
            p.FrontierMunicipalityIstat = "012133";
            p.FrontierStatusValidFrom = new DateOnly(2024, 2, 1);
        });
        _ = await factory.SeedPayslipAsync(world.Tenant, bruno, (2026, 1), "Final", 40_000m, ("9000", -2_000m), ("9050", -3_000m));
        var erik = await factory.SeedEmployeeAsync(world.Tenant, "Erik", "Gialli");
        var url = $"{Root}/frontier-workers/{bruno}/tax-statement-art165";
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var shown = await owner.GetAsync($"{url}?year=2026&exchange_rate=1");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        using var noRate = await owner.GetAsync($"{url}?year=2026");
        using var badRate = await owner.GetAsync($"{url}?year=2026&exchange_rate=-1");
        using var frozen = await owner.PostAsync($"{url}?year=2026&exchange_rate=1", new StringContent("{}", Encoding.UTF8, "application/json"));
        var frozenData = (await frozen.ReadJsonAsync()).GetProperty("data");
        using var again = await owner.PostAsync($"{url}?year=2026&exchange_rate=1", new StringContent(/*lang=json,strict*/ "{\"other_income_eur\":1000}", Encoding.UTF8, "application/json"));
        var shownAfter = (await (await owner.GetAsync($"{url}?year=2026&exchange_rate=1")).ReadJsonAsync()).GetProperty("data");
        var stored = await factory.ReadStatementsAsync(bruno);
        using var missing = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/tax-statement-art165?exchange_rate=1");
        using var forbidden = await member.GetAsync($"{url}?exchange_rate=1");
        using var unauthorized = await anonymous.GetAsync($"{url}?exchange_rate=1");
        using var empty = await owner.GetAsync($"{Root}/frontier-workers/{erik}/tax-statement-art165?year=2026&exchange_rate=1");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal("new", data.GetProperty("regime").GetString());
        Assert.Equal(bruno.ToString(), data.GetProperty("employee_id").GetString());
        Assert.Equal("request", data.GetProperty("exchange_rate_source").GetString());
        Assert.Equal("3000.00", data.GetProperty("credit_art165_eur").GetString());
        Assert.Equal("3440.00", data.GetProperty("residual_irpef_eur").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("frozen").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRate.StatusCode);
        Assert.True(frozen.StatusCode is HttpStatusCode.OK or HttpStatusCode.Created);
        Assert.Equal(JsonValueKind.Object, frozenData.GetProperty("frozen").ValueKind);
        Assert.True(again.IsSuccessStatusCode);
        Assert.Equal(JsonValueKind.Object, shownAfter.GetProperty("frozen").ValueKind);
        _ = Assert.Single(stored);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
    }

    /// <summary>The payslip breakdown splits the Swiss payslip and rejects unknown payslips.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Breakdown_SplitsThePayslip()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollBreakdown");
        var bruno = await factory.SeedEmployeeAsync(world.Tenant, "Bruno", "Neri", hired: "2024-02-01");
        await factory.SeedProfileAsync(world.Tenant, bruno, p =>
        {
            p.ResidenceCountry = "IT";
            p.SwissPermitType = "G";
            p.FrontierMunicipalityIstat = "012133";
            p.FrontierStatusValidFrom = new DateOnly(2024, 2, 1);
            p.WorkCanton = "TI";
        });
        var payslip = await factory.SeedPayslipAsync(world.Tenant, bruno, (2026, 1), "Final", 40_000m, ("9000", -2_000m), ("9050", -3_000m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await owner.GetAsync($"{Root}/frontier-workers/{bruno}/payslips/{payslip}/cross-border-breakdown?exchange_rate=1.05");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var plain = await owner.GetAsync($"{Root}/frontier-workers/{bruno}/payslips/{payslip}/cross-border-breakdown");
        using var unknown = await owner.GetAsync($"{Root}/frontier-workers/{bruno}/payslips/{Guid.NewGuid()}/cross-border-breakdown");
        using var wrongEmployee = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/payslips/{payslip}/cross-border-breakdown");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/{bruno}/payslips/{payslip}/cross-border-breakdown");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(payslip.ToString(), data.GetProperty("payslip_id").GetString());
        Assert.Equal("new", data.GetProperty("regime").GetString());
        Assert.Equal("40000.00", data.GetProperty("gross_chf").GetString());
        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>The compensation lists the old regime workers per municipality and exports them as CSV.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Compensation_ListsAndExports_ThePerMunicipalityTotals()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollCompensation");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        await factory.SeedProfileAsync(world.Tenant, anna, p =>
        {
            p.ResidenceCountry = "IT";
            p.SwissPermitType = "G";
            p.FrontierMunicipalityIstat = "013075";
            p.FrontierContinuousSince = new DateOnly(2019, 1, 1);
            p.WorkCanton = "TI";
        });
        var lia = await factory.SeedEmployeeAsync(world.Tenant, "Lia", "Senza");
        await factory.SeedProfileAsync(world.Tenant, lia, p =>
        {
            p.ResidenceCountry = "IT";
            p.WorkCanton = "TI";
            p.SwissPermitType = "G";
            p.FrontierContinuousSince = new DateOnly(2019, 1, 1);
        });
        await factory.SeedWorkLogsAsync(world.Tenant, anna, ("2026-03-02", "swiss_office", 1m), ("2026-03-03", "swiss_office", 0.5m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), "Final", 5_000m, ("9050", -450m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 2), "Final", 6_000m, ("9050", -600m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await owner.GetAsync($"{Root}/frontier-workers/municipal-compensation?year=2026");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var export = await owner.GetAsync($"{Root}/frontier-workers/municipal-compensation-export?year=2026");
        var csv = await export.Content.ReadAsStringAsync();
        using var newRegime = await owner.GetAsync($"{Root}/frontier-workers/municipal-compensation?year=2026&regime=new");
        using var invalid = await owner.GetAsync($"{Root}/frontier-workers/municipal-compensation?regime=bogus");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/municipal-compensation");
        using var unauthorized = await anonymous.GetAsync($"{Root}/frontier-workers/municipal-compensation-export");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("old", data.GetProperty("regime").GetString());
        var row = Assert.Single(data.GetProperty("rows").EnumerateArray(), x => string.Equals(x.GetProperty("istat_code").GetString(), "013075", StringComparison.Ordinal));
        Assert.Equal(1, row.GetProperty("workers_count").GetInt32());
        Assert.Equal(1.5d, row.GetProperty("days_worked_ch").GetDouble());
        Assert.Equal("11000.00", row.GetProperty("gross_chf").GetString());
        Assert.Equal("1050.00", row.GetProperty("withholding_tax_chf").GetString());
        Assert.Equal(1, data.GetProperty("totals").GetProperty("unassigned_workers").GetInt32());
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.StartsWith("text/csv", export.Content.Headers.ContentType?.MediaType, StringComparison.Ordinal);
        Assert.Contains("013075", csv, StringComparison.Ordinal);
        Assert.True(export.Headers.Contains("X-Filing-Summary"));
        Assert.Equal(HttpStatusCode.OK, newRegime.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}

// <copyright file="PayrollFrontierDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The teleworking dashboard, the border return attestation and the salary certificate of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollFrontierDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root;

    /// <summary>The dashboard lists the frontier workers with the highest teleworking ratio first and counts them by level.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Dashboard_ListsTheWorkers_ByRatio()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollDashboard");
        var anna = await SeedOldWorkerAsync(world.Tenant, "Anna", "Verdi");
        var bruno = await factory.SeedEmployeeAsync(world.Tenant, "Bruno", "Neri", hired: "2024-02-01", terminated: "2026-01-30");
        await factory.SeedProfileAsync(world.Tenant, bruno, p => Frontier(p, "012133", statusFrom: new DateOnly(2024, 2, 1)));
        await factory.SeedWorkLogsAsync(
            world.Tenant,
            bruno,
            ("2026-01-05", PayrollFrontierWorkLocations.ItalyRemote, 1m),
            ("2026-01-06", PayrollFrontierWorkLocations.ItalyRemote, 1m),
            ("2026-01-07", PayrollFrontierWorkLocations.ItalyRemote, 1m),
            ("2026-01-08", PayrollFrontierWorkLocations.ItalyRemote, 1m),
            ("2026-01-09", PayrollFrontierWorkLocations.ItalyRemote, 1m),
            ("2026-01-12", PayrollFrontierWorkLocations.ItalyRemote, 1m));
        var carla = await factory.SeedEmployeeAsync(world.Tenant, "Carla", "Blu");
        await factory.SeedProfileAsync(world.Tenant, carla, p => p.ResidenceCountry = "CH");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await owner.GetAsync($"{Root}/frontier-workers/telework-dashboard?year=2026");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var invalid = await owner.GetAsync($"{Root}/frontier-workers/telework-dashboard?year=2101");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/telework-dashboard");
        using var unauthorized = await anonymous.GetAsync($"{Root}/frontier-workers/telework-dashboard");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(25d, data.GetProperty("thresholds").GetProperty("breach").GetDouble());
        Assert.Equal(23d, data.GetProperty("thresholds").GetProperty("critical").GetDouble());
        Assert.Equal(20d, data.GetProperty("thresholds").GetProperty("warning").GetDouble());
        var kpis = data.GetProperty("kpis");
        Assert.Equal((2, 1, 1, 1, 1, 1), (kpis.GetProperty("total_frontier_workers").GetInt32(), kpis.GetProperty("old_regime").GetInt32(), kpis.GetProperty("new_regime").GetInt32(), kpis.GetProperty("warning_zone").GetInt32(), kpis.GetProperty("at_risk").GetInt32(), kpis.GetProperty("breached").GetInt32()));
        var workers = data.GetProperty("workers").EnumerateArray().ToArray();
        Assert.Equal(2, workers.Length);
        Assert.Equal(bruno.ToString(), workers[0].GetProperty("employee_id").GetString());
        Assert.Equal("Bruno Neri", workers[0].GetProperty("employee_name").GetString());
        Assert.Equal("new", workers[0].GetProperty("regime").GetString());
        Assert.Equal("breach", workers[0].GetProperty("level").GetString());
        Assert.Equal(22d, workers[0].GetProperty("expected_working_days").GetDouble());
        Assert.Equal(6d, workers[0].GetProperty("remote_days").GetDouble());
        Assert.Equal(27.27d, workers[0].GetProperty("projected_ratio_percent").GetDouble());
        Assert.Equal(5.5d, workers[0].GetProperty("allowed_remote_days").GetDouble());
        Assert.Equal(0d, workers[0].GetProperty("remaining_remote_days").GetDouble());
        Assert.Equal(anna.ToString(), workers[1].GetProperty("employee_id").GetString());
        Assert.Equal("old", workers[1].GetProperty("regime").GetString());
        Assert.Equal("ok", workers[1].GetProperty("level").GetString());
        Assert.Equal(261d, workers[1].GetProperty("expected_working_days").GetDouble());
        Assert.Equal(2d, workers[1].GetProperty("remote_days").GetDouble());
        Assert.Equal(6.5d, workers[1].GetProperty("ch_days").GetDouble());
        Assert.Equal(1d, workers[1].GetProperty("leave_days").GetDouble());
        Assert.Equal(0.77d, workers[1].GetProperty("projected_ratio_percent").GetDouble());
        Assert.Equal(63d, workers[1].GetProperty("remaining_remote_days").GetDouble());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The attestation counts the days by location and checks the daily return.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Attestation_CountsTheDays_AndChecksTheReturn()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollAttestation");
        var anna = await SeedOldWorkerAsync(world.Tenant, "Anna", "Verdi");
        await factory.SeedNightsAsync(world.Tenant, anna, 2026, 10);
        var carla = await factory.SeedEmployeeAsync(world.Tenant, "Carla", "Blu");
        await factory.SeedProfileAsync(world.Tenant, carla, p => p.FrontierReturnsDaily = false);
        var dora = await factory.SeedEmployeeAsync(world.Tenant, "Dora", "Rosa");
        await factory.SeedProfileAsync(world.Tenant, dora, _ => { });
        await factory.SeedNightsAsync(world.Tenant, dora, 2026, 46);
        var erik = await factory.SeedEmployeeAsync(world.Tenant, "Erik", "Gialli");
        var foreign = await factory.SeedEmployeeAsync(world.Foreign, "Fritz", "Fremd");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var attested = (await (await owner.GetAsync($"{Root}/frontier-workers/{anna}/attendance-attestation?year=2026")).ReadJsonAsync()).GetProperty("data");
        var weekly = (await (await owner.GetAsync($"{Root}/frontier-workers/{carla}/attendance-attestation?year=2026")).ReadJsonAsync()).GetProperty("data");
        var tired = (await (await owner.GetAsync($"{Root}/frontier-workers/{dora}/attendance-attestation?year=2026")).ReadJsonAsync()).GetProperty("data");
        var empty = (await (await owner.GetAsync($"{Root}/frontier-workers/{erik}/attendance-attestation?year=2026")).ReadJsonAsync()).GetProperty("data");
        using var missing = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/attendance-attestation");
        using var otherCompany = await owner.GetAsync($"{Root}/frontier-workers/{foreign}/attendance-attestation");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/{anna}/attendance-attestation");
        using var unauthorized = await anonymous.GetAsync($"{Root}/frontier-workers/{anna}/attendance-attestation");
        using var invalid = await owner.GetAsync($"{Root}/frontier-workers/{anna}/attendance-attestation?year=1");

        Assert.Equal(2026, attested.GetProperty("year").GetInt32());
        Assert.Equal(6.5d, attested.GetProperty("days_in_switzerland").GetDouble());
        Assert.Equal(2d, attested.GetProperty("remote_days_italy").GetDouble());
        Assert.Equal(2d, attested.GetProperty("business_travel_days").GetDouble());
        Assert.Equal(1d, attested.GetProperty("leave_days").GetDouble());
        Assert.Equal(6.5d, attested.GetProperty("daily_return_days").GetDouble());
        Assert.Equal(10, attested.GetProperty("nights_away").GetInt32());
        Assert.True(attested.GetProperty("daily_return_compliant").GetBoolean());
        Assert.False(attested.GetProperty("weekly_return").GetBoolean());
        Assert.Equal(0d, weekly.GetProperty("daily_return_days").GetDouble());
        Assert.True(weekly.GetProperty("weekly_return").GetBoolean());
        Assert.False(weekly.GetProperty("daily_return_compliant").GetBoolean());
        Assert.False(tired.GetProperty("daily_return_compliant").GetBoolean());
        Assert.Equal(46, tired.GetProperty("nights_away").GetInt32());
        Assert.False(tired.GetProperty("weekly_return").GetBoolean());
        Assert.Equal(0d, empty.GetProperty("days_in_switzerland").GetDouble());
        Assert.True(empty.GetProperty("daily_return_compliant").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>The attestation is downloaded as a PDF.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Attestation_IsDownloaded_AsPdf()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollAttestationPdf");
        var anna = await SeedOldWorkerAsync(world.Tenant, "Anna", "Verdi");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await owner.GetAsync($"{Root}/frontier-workers/{anna}/attendance-attestation/pdf?year=2026");
        using var missing = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/attendance-attestation/pdf");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/{anna}/attendance-attestation/pdf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Attestazione_presenza_2026.pdf", response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName);
        Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString((await response.Content.ReadAsByteArrayAsync())[..4]), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>The salary certificate adds up the closed payslips and annotates box 15 with the regime, the teleworking ratio and the municipality.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Certificate_AddsUpTheClosedPayslips()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollCertificate");
        var anna = await SeedOldWorkerAsync(world.Tenant, "Anna", "Verdi");
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 1), "Final", 5000m, ("9000", -265m), ("9010", -55m), ("9020", -40m), ("9030", -20m), ("9040", -300m), ("9050", -450m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 2), "Final", 6000m, ("9000", -318m), ("9040", -300m), ("9050", -600m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 3), "Draft", 100_000m, ("9050", -9000m));
        var erik = await factory.SeedEmployeeAsync(world.Tenant, "Erik", "Gialli", hired: "2026-03-15", terminated: "2026-09-30");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await owner.GetAsync($"{Root}/frontier-workers/{anna}/salary-certificate?year=2026");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var plain = (await (await owner.GetAsync($"{Root}/frontier-workers/{erik}/salary-certificate?year=2026")).ReadJsonAsync()).GetProperty("data");
        using var missing = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/salary-certificate");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/{anna}/salary-certificate");
        using var unauthorized = await anonymous.GetAsync($"{Root}/frontier-workers/{anna}/salary-certificate");
        using var invalid = await owner.GetAsync($"{Root}/frontier-workers/{anna}/salary-certificate?year=x");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal("Anna Verdi", data.GetProperty("employee").GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("employee").GetProperty("birth_date").ValueKind);
        Assert.Equal("G", data.GetProperty("employee").GetProperty("permit_type").GetString());
        Assert.Equal("Como", data.GetProperty("employee").GetProperty("residence_municipality").GetString());
        Assert.False(string.IsNullOrWhiteSpace(data.GetProperty("employer").GetProperty("name").GetString()));
        Assert.Equal("2026-01-01", data.GetProperty("period").GetProperty("from").GetString());
        Assert.Equal("2026-12-31", data.GetProperty("period").GetProperty("to").GetString());
        var boxes = data.GetProperty("boxes");
        Assert.Equal("11000.00", boxes.GetProperty("gross_chf").GetString());
        Assert.Equal("1278.00", boxes.GetProperty("social_chf").GetString());
        Assert.Equal("1050.00", boxes.GetProperty("withholding_tax_chf").GetString());
        Assert.Equal("8672.00", boxes.GetProperty("net_chf").GetString());
        var box15 = data.GetProperty("box_15");
        Assert.Equal("old", box15.GetProperty("regime").GetString());
        Assert.Equal(0.77d, box15.GetProperty("telework_ratio_percent").GetDouble());
        Assert.Equal("013075", box15.GetProperty("residence_municipality").GetProperty("istat_code").GetString());
        Assert.Equal(["frontier_old_regime", "teleworking_ratio", "residence_municipality"], box15.GetProperty("codes").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("2026-03-15", plain.GetProperty("period").GetProperty("from").GetString());
        Assert.Equal("2026-09-30", plain.GetProperty("period").GetProperty("to").GetString());
        Assert.Equal("0.00", plain.GetProperty("boxes").GetProperty("gross_chf").GetString());
        Assert.Equal("not_covered", plain.GetProperty("box_15").GetProperty("regime").GetString());
        Assert.Equal(["teleworking_ratio"], plain.GetProperty("box_15").GetProperty("codes").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(JsonValueKind.Null, plain.GetProperty("box_15").GetProperty("residence_municipality").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>The certificate is downloaded as a PDF, also for a worker of the new regime and without municipality.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Certificate_IsDownloaded_AsPdf()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollCertificatePdf");
        var anna = await SeedOldWorkerAsync(world.Tenant, "Anna", "Verdi");
        var bruno = await factory.SeedEmployeeAsync(world.Tenant, "Bruno", "Neri", hired: "2024-02-01");
        await factory.SeedProfileAsync(world.Tenant, bruno, p => Frontier(p, "012133", statusFrom: new DateOnly(2024, 2, 1)));
        var erik = await factory.SeedEmployeeAsync(world.Tenant, "Erik", "Gialli");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var old = await owner.GetAsync($"{Root}/frontier-workers/{anna}/salary-certificate/pdf?year=2026");
        using var current = await owner.GetAsync($"{Root}/frontier-workers/{bruno}/salary-certificate/pdf?year=2026");
        using var plain = await owner.GetAsync($"{Root}/frontier-workers/{erik}/salary-certificate/pdf?year=2026");
        using var missing = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/salary-certificate/pdf");
        using var forbidden = await member.GetAsync($"{Root}/frontier-workers/{anna}/salary-certificate/pdf");

        foreach (var response in new[] { old, current, plain })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
            Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString((await response.Content.ReadAsByteArrayAsync())[..4]), StringComparison.Ordinal);
        }

        Assert.Equal("Certificato_salario_2026.pdf", old.Content.Headers.ContentDisposition?.FileNameStar ?? old.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static void Frontier(PayrollEmployeeProfile profile, string istat, DateOnly? statusFrom = null, DateOnly? continuousSince = null)
    {
        profile.ResidenceCountry = "IT";
        profile.WorkCanton = "TI";
        profile.SwissPermitType = "G";
        profile.FrontierMunicipalityIstat = istat;
        profile.FrontierStatusValidFrom = statusFrom;
        profile.FrontierContinuousSince = continuousSince;
    }

    private async Task<Guid> SeedOldWorkerAsync(Guid tenant, string first, string last)
    {
        var employee = await factory.SeedEmployeeAsync(tenant, first, last);
        await factory.SeedProfileAsync(tenant, employee, p => Frontier(p, "013075", continuousSince: new DateOnly(2019, 1, 1)));
        await factory.SeedWorkLogsAsync(
            tenant,
            employee,
            ("2026-03-02", PayrollFrontierWorkLocations.SwissOffice, 1m),
            ("2026-03-03", PayrollFrontierWorkLocations.SwissOffice, 1m),
            ("2026-03-04", PayrollFrontierWorkLocations.SwissOffice, 1m),
            ("2026-03-05", PayrollFrontierWorkLocations.SwissOffice, 1m),
            ("2026-03-06", PayrollFrontierWorkLocations.SwissOffice, 1m),
            ("2026-03-09", PayrollFrontierWorkLocations.ItalyRemote, 1m),
            ("2026-03-10", PayrollFrontierWorkLocations.ItalyRemote, 1m),
            ("2026-03-11", PayrollFrontierWorkLocations.LeaveHoliday, 1m),
            ("2026-03-12", PayrollFrontierWorkLocations.BusinessTravelCh, 1m),
            ("2026-03-13", PayrollFrontierWorkLocations.BusinessTravelOther, 1m),
            ("2026-03-16", PayrollFrontierWorkLocations.SwissOffice, 0.5m));
        return employee;
    }
}

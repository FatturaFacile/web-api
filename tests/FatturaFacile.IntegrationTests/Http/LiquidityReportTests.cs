// <copyright file="LiquidityReportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LiquidityForecastTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The board and bank report of the liquidity planning and its PDF and Excel exports.</summary>
/// <param name="factory">The API host.</param>
public sealed class LiquidityReportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string Query = $"?as_of={AsOf}";

    [Fact]
    public async Task Report_HoldsTheOverview_AndTheSixEbaSections()
    {
        var world = await SeedForecastAsync("LpReport");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await client.GetAtAsync($"{Root}/report{Query}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((AsOf, Currency), (data.LpStr("as_of"), data.LpStr("currency")));
        Assert.Equal(JsonValueKind.String, data.GetProperty("generated_at").ValueKind);
        Assert.Equal(JsonValueKind.String, data.GetProperty("company").GetProperty("name").ValueKind);
        Assert.Equal("50000.00", data.GetProperty("overview").LpStr("opening_cash"));
        var sections = data.GetProperty("eba").GetProperty("sections").EnumerateArray().ToList();
        Assert.Equal(["cash_flow_sustainability", "debt_service_capacity", "capital_adequacy", "leverage", "stress_resilience", "governance_oversight"], sections.Select(s => s.LpStr("key")));
        Assert.All(sections, s => Assert.Equal("lpApi.eba." + s.LpStr("key"), s.LpStr("title_key")));
        Assert.All(sections, s => Assert.Equal("ok", s.LpStr("status")));
        Assert.Equal(
            ["lpApi.eba.cash_flow.ok", "lpApi.eba.dscr.not_applicable", "lpApi.eba.capital.not_configured", "lpApi.eba.leverage.not_applicable", "lpApi.eba.stress.summary", "lpApi.eba.governance.summary"],
            sections.Select(s => s.LpStr("summary_key")));
        var cash = sections[0].GetProperty("params");
        Assert.Equal(("44000.00", "44000.00", "2027-06-15", "-", Currency), (cash.LpStr("closing"), cash.LpStr("min"), cash.LpStr("min_date"), cash.LpStr("date"), cash.LpStr("currency")));
        Assert.Equal("0", sections[5].GetProperty("params").LpStr("alerts"));
        Assert.Equal("44000.00", sections[4].GetProperty("params").LpStr("closing"));
    }

    [Fact]
    public async Task Report_FlagsTheCriticalSections_OfACompanyThatRunsOutOfCash()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpReportNegative");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 1000m);
        _ = await factory.AddManualItemAsync(world.Tenant, "Machine", "outflow", 5000m, new DateOnly(2027, 1, 20));
        _ = await SeedAlertAsync(world.Tenant, "critical");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/report{Query}");

        var sections = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("eba").GetProperty("sections").EnumerateArray().ToDictionary(s => s.LpStr("key"));
        Assert.Equal(("critical", "lpApi.eba.cash_flow.negative"), (sections["cash_flow_sustainability"].LpStr("status"), sections["cash_flow_sustainability"].LpStr("summary_key")));
        Assert.Equal("2027-01-20", sections["cash_flow_sustainability"].GetProperty("params").LpStr("date"));
        Assert.Equal("critical", sections["stress_resilience"].LpStr("status"));
        Assert.Equal(("critical", "1"), (sections["governance_oversight"].LpStr("status"), sections["governance_oversight"].GetProperty("params").LpStr("alerts")));
    }

    [Fact]
    public async Task Report_JudgesCapitalAndLeverage_WithTheSettingsOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpReportCapital");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 100m);
        _ = await SeedAlertAsync(world.Tenant, "warning");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutAsJsonAsync($"{Root}/settings", new
        {
            jurisdiction = "CH",
            share_capital = 100000,
            minimum_liquidity = 500,
            dscr_critical_threshold = 1,
            dscr_warning_threshold = 1.2,
            max_pfn_ebitda = 3.5,
            ebitda_override = 10,
            net_equity_override = 40000,
            alert_cooldown_hours = 24,
            email_alerts_enabled = true,
            collection_behavior_days = 0,
            payroll_pay_day = 27,
        });

        using var response = await client.GetAtAsync($"{Root}/report{Query}");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var sections = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("eba").GetProperty("sections").EnumerateArray().ToDictionary(s => s.LpStr("key"));
        Assert.Equal(("critical", "lpApi.eba.capital.half_capital_lost"), (sections["capital_adequacy"].LpStr("status"), sections["capital_adequacy"].LpStr("summary_key")));
        Assert.Equal(("40.00", "CH_CO_725"), (sections["capital_adequacy"].GetProperty("params").LpStr("coverage"), sections["capital_adequacy"].GetProperty("params").LpStr("regime")));
        Assert.Equal(("watch", "lpApi.eba.cash_flow.watch"), (sections["cash_flow_sustainability"].LpStr("status"), sections["cash_flow_sustainability"].LpStr("summary_key")));
        Assert.Equal("watch", sections["governance_oversight"].LpStr("status"));
        Assert.Equal("lpApi.eba.leverage.ok", sections["leverage"].LpStr("summary_key"));
    }

    [Fact]
    public async Task Report_IsRefused_WhenTheParametersAreWrong_OrTheModuleIsDenied()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpReportRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var wrong = await client.GetAtAsync($"{Root}/report?locale=xx&as_of=nope");
        using var denied = await member.GetAtAsync($"{Root}/report");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("locale", "as_of");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Pdf_IsDownloaded_InTheLanguageAsked()
    {
        var world = await SeedForecastAsync("LpReportPdf");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var german = await client.GetAtAsync($"{Root}/report/pdf{Query}&locale=de");
        using var english = await client.GetAtAsync($"{Root}/report/pdf?as_of={AsOf}&locale=en&levers[collection_delay_days]=15");
        using var defaulted = await client.GetAtAsync($"{Root}/report/pdf{Query}");

        Assert.Equal(HttpStatusCode.OK, german.StatusCode);
        Assert.Equal(("application/pdf", $"liquidity-report-{AsOf}.pdf"), (german.Content.Headers.ContentType?.MediaType, german.Content.Headers.ContentDisposition?.FileName));
        Assert.True(german.Headers.CacheControl?.NoStore);
        var bytes = await german.Content.ReadAsByteArrayAsync();
        Assert.StartsWith("%PDF-1.4", Encoding.Latin1.GetString(bytes), StringComparison.Ordinal);
        Assert.Contains("%%EOF", Encoding.Latin1.GetString(bytes), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, english.StatusCode);
        Assert.Equal(HttpStatusCode.OK, defaulted.StatusCode);
    }

    [Fact]
    public async Task Xlsx_IsDownloaded_WithTheScenarioColumnsWhenALeverIsSet()
    {
        var world = await SeedForecastAsync("LpReportXlsx");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var plain = await client.GetAtAsync($"{Root}/export/xlsx{Query}&locale=it");
        using var scenario = await client.GetAtAsync($"{Root}/export/xlsx{Query}&levers[collection_delay_days]=30&levers[collection_delay_share_percent]=50");

        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        Assert.Equal(("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"liquidity-forecast-{AsOf}.xlsx"), (plain.Content.Headers.ContentType?.MediaType, plain.Content.Headers.ContentDisposition?.FileName));
        Assert.Equal((5, 8), Shape(await plain.Content.ReadAsByteArrayAsync()));
        Assert.Equal((5, 9), Shape(await scenario.Content.ReadAsByteArrayAsync()));
    }

    [Fact]
    public async Task Exports_AreRefused_WhenTheParametersAreWrong_OrTheModuleIsDenied()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpReportExportRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var pdf = await client.GetAtAsync($"{Root}/report/pdf?scenario_id={Guid.NewGuid()}");
        using var xlsx = await client.GetAtAsync($"{Root}/export/xlsx?locale=xx");
        using var pdfDenied = await member.GetAtAsync($"{Root}/report/pdf");
        using var xlsxDenied = await member.GetAtAsync($"{Root}/export/xlsx");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, pdf.StatusCode);
        (await pdf.ReadJsonAsync()).AssertErrors("scenario_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, xlsx.StatusCode);
        (await xlsx.ReadJsonAsync()).AssertErrors("locale");
        Assert.Equal(HttpStatusCode.Forbidden, pdfDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, xlsxDenied.StatusCode);
    }

    private static (int Sheets, int DailyColumns) Shape(byte[] workbook)
    {
        using var archive = new ZipArchive(new MemoryStream(workbook), ZipArchiveMode.Read);
        var sheets = archive.Entries.Count(e => e.FullName.StartsWith("xl/worksheets/sheet", StringComparison.Ordinal));
        using var reader = new StreamReader(archive.GetEntry("xl/worksheets/sheet2.xml")!.Open());
        var header = reader.ReadToEnd().Split("<row r=\"1\"", 2)[1].Split("</row>", 2)[0];
        return (sheets, header.Split("<c ", StringSplitOptions.None).Length - 1);
    }

    private async Task<PurchasesWorld> SeedForecastAsync(string label)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        _ = await factory.AddBankBalanceAsync(world.Tenant, 50000m);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA", country: "CH");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-LP-R1", new DateOnly(2026, 12, 20), new DateOnly(2027, 1, 20), 12000m, currency: Currency);
        _ = await factory.AddManualItemAsync(world.Tenant, "Rent", "outflow", 3000m, new DateOnly(2027, 1, 15), "monthly");
        return world;
    }

    private Task<Guid> SeedAlertAsync(Guid tenantId, string severity) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var alert = new LiquidityAlert
            {
                Type = "negative_balance",
                Severity = severity,
                Status = LiquidityAlertStatuses.Open,
                Fingerprint = Guid.NewGuid().ToString("N"),
                TitleKey = "lpApi.alert.negative_balance.title",
                MessageKey = "lpApi.alert.negative_balance.message",
                ParamsJson = /*lang=json,strict*/ """{"amount":"-1.00","currency":"CHF"}""",
                DetectedAt = DateTime.UtcNow,
            };
            alert.AssignTenant(tenantId);
            _ = ctx.Set<LiquidityAlert>().Add(alert);
            _ = await ctx.SaveChangesAsync();
            return alert.Id;
        });
}

// <copyright file="TransferPricingDossierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.IntercompanyTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Covers the corridor monitor, the year-end adjustments and the benefit test dossiers.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TransferPricingDossierTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/transfer-pricing";
    private const string Agreements = Root + "/agreements";
    private const string Runs = Root + "/runs";
    private const string Dossiers = Root + "/dossiers";

    private static readonly string[] Checks =
    [
        "service_actually_rendered", "commercial_benefit_demonstrated", "no_duplicate_service", "no_shareholder_activity",
        "cost_base_documented", "driver_certified", "arm_length_markup_documented",
    ];

    /// <summary>A margin below the range is monitored, trued up, documented and exported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TrueUp_IsMonitoredInvoicedAndDocumented()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpTrueUp");
        using var http = client;
        await client.AddPartyLinksAsync(world);
        await BenchmarkAsync(client, q1: 6, median: 8, q3: 10);
        var agreementId = await InvoicedAgreementAsync(client, world, "TPU-1");
        var adjustment = $"{Agreements}/{agreementId}/year-end-adjustment";
        var body = new { fiscal_year = 2026 };

        var monitor = await DataAsync(await client.GetAtAsync($"{Root}/corridor-monitor?fiscal_year=2026&as_of=2026-01-31"));
        var preview = await DataAsync(await client.PostJsonAsync(adjustment + "/preview", body));
        var created = await DataAsync(await client.PostJsonAsync(adjustment, body), HttpStatusCode.Created);
        using var again = await client.PostJsonAsync(adjustment, body);
        var approved = await DataAsync(await client.PostJsonAsync($"{Runs}/{created.GetProperty("id").GetString()}/approve", new { }));

        var entry = monitor.GetProperty("entries")[0];
        Assert.Equal(1, monitor.GetProperty("months_elapsed").GetInt32());
        Assert.True(entry.GetProperty("alert").GetBoolean());
        var primary = entry.GetProperty("indicators")[0];
        Assert.Equal("OUT_OF_RANGE_BELOW_Q1", primary.GetProperty("ytd").GetProperty("status").GetString());
        Assert.Equal("15000.00", primary.GetProperty("projected").GetProperty("revenue").GetString());
        Assert.Equal("30.00", preview.GetProperty("adjustment").GetProperty("adjustment_amount").GetString());
        Assert.Equal("TRUE_UP", preview.GetProperty("adjustment").GetProperty("direction").GetString());
        Assert.Equal("YEAR_END_ADJUSTMENT", created.GetProperty("run_type").GetString());
        Assert.Equal("30.00", created.GetProperty("total_recharge_amount").GetString());
        Assert.Equal("adjustment_exists", await CodeAsync(again, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("30.00", approved.GetProperty("invoices")[0].GetProperty("net_amount").GetString());
        Assert.Equal("LOCKED", approved.GetProperty("dossier").GetProperty("status").GetString());
    }

    /// <summary>The capital of a responsibility center linked to a shared cost center gives the ROCE.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Monitor_MeasuresRoce_WithInvestedCapital()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpRoce");
        using var http = client;
        await client.AddPartyLinksAsync(world);
        var agreementId = await InvoicedAgreementAsync(client, world, "TPR-1");
        var agreement = await DataAsync(await client.GetAtAsync($"{Agreements}/{agreementId}"));
        var monitor = $"{Root}/corridor-monitor?fiscal_year=2026&as_of=2026-01-31";
        var before = await DataAsync(await client.GetAtAsync(monitor));

        _ = await DataAsync(
            await client.PostJsonAsync("/api/v1/responsibility-centers", new
            {
                code = "INV",
                name = "Investment center",
                center_type = "INVESTMENT",
                invested_capital = 10000,
                currency = agreement.GetProperty("currency").GetString(),
                analytical_cost_center_id = agreement.GetProperty("shared_cost_center_ids")[0].GetGuid(),
            }),
            HttpStatusCode.Created);
        var after = await DataAsync(await client.GetAtAsync(monitor));

        Assert.DoesNotContain(
            before.GetProperty("entries")[0].GetProperty("indicators").EnumerateArray(),
            i => string.Equals(i.GetProperty("indicator").GetString(), "ROCE", StringComparison.Ordinal));
        var roce = Assert.Single(
            after.GetProperty("entries")[0].GetProperty("indicators").EnumerateArray(),
            i => string.Equals(i.GetProperty("indicator").GetString(), "ROCE", StringComparison.Ordinal));
        Assert.Equal(JsonValueKind.Number, roce.GetProperty("ytd").GetProperty("value").ValueKind);
    }

    /// <summary>A margin above the range is credited on the latest invoice, after which the run cannot be reversed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TrueDown_RaisesACreditNote()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpTrueDown");
        using var http = client;
        await client.AddPartyLinksAsync(world);
        await BenchmarkAsync(client, q1: 2, median: 3, q3: 4);
        var agreementId = await InvoicedAgreementAsync(client, world, "TPD-1");

        var created = await DataAsync(
            await client.PostJsonAsync($"{Agreements}/{agreementId}/year-end-adjustment", new { fiscal_year = 2026, indicator = "NET_COST_PLUS" }),
            HttpStatusCode.Created);
        var route = $"{Runs}/{created.GetProperty("id").GetString()}";
        var approved = await DataAsync(await client.PostJsonAsync(route + "/approve", new { }));
        using var reversal = await client.PostJsonAsync(route + "/reverse", new { reason = "Wrong" });

        Assert.Equal("-20.00", created.GetProperty("total_recharge_amount").GetString());
        var invoice = approved.GetProperty("invoices")[0];
        Assert.Equal("CREDITED", invoice.GetProperty("status").GetString());
        Assert.Equal("-20.00", invoice.GetProperty("net_amount").GetString());
        Assert.NotEqual(JsonValueKind.Null, invoice.GetProperty("credit_note_id").ValueKind);
        Assert.Equal("run_not_editable", await CodeAsync(reversal, HttpStatusCode.UnprocessableEntity));
    }

    /// <summary>A margin on the median needs no adjustment.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Adjustment_IsRefused_OnTheMedian()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpMedian");
        using var http = client;
        await client.AddPartyLinksAsync(world);
        await BenchmarkAsync(client, q1: 4, median: 5, q3: 6);
        var agreementId = await InvoicedAgreementAsync(client, world, "TPM-1");

        using var refused = await client.PostJsonAsync($"{Agreements}/{agreementId}/year-end-adjustment", new { fiscal_year = 2026 });
        using var invalid = await client.PostJsonAsync($"{Agreements}/{agreementId}/year-end-adjustment/preview", new { indicator = "NOPE" });
        using var missing = await client.PostJsonAsync($"{Agreements}/{Guid.NewGuid()}/year-end-adjustment", new { fiscal_year = 2026 });

        Assert.Equal("no_adjustment_needed", await CodeAsync(refused, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("agreement_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
    }

    /// <summary>Dossiers are generated, verified, listed, exported and locked with their run.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossiers_AreGeneratedVerifiedExportedAndLocked()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpDossier");
        using var http = client;
        await client.AddPartyLinksAsync(world);
        var (agreementId, center) = await ActiveAgreementAsync(client, world, "TPX-1", verified: true);
        await CostsAsync(world.Parent, center);
        var run = await DataAsync(await client.PostJsonAsync(Runs, Request(agreementId)), HttpStatusCode.Created);
        var route = $"{Runs}/{run.GetProperty("id").GetString()}";

        using var none = await client.GetAtAsync(route + "/dossier");
        using var noData = await client.GetAtAsync(Dossiers + "/fiscal-year/2026");
        var generated = await DataAsync(await client.PostJsonAsync(route + "/dossier/generate", new { }));
        var id = generated.GetProperty("id").GetString();
        var verified = await DataAsync(await client.PostJsonAsync($"{Dossiers}/{id}/verify", new { note = "Checked" }));
        var approved = await DataAsync(await client.PostJsonAsync(route + "/approve", new { }));
        using var locked = await client.PostJsonAsync(route + "/dossier/generate", new { });
        var ofRun = await DataAsync(await client.GetAtAsync(route + "/dossier"));
        var preview = await DataAsync(await client.GetAtAsync(Dossiers + "/fiscal-year/2026"));
        var yearly = await DataAsync(await client.PostJsonAsync(Dossiers + "/fiscal-year/2026/generate", new { }));
        _ = await DataAsync(await client.PostJsonAsync(Dossiers + "/fiscal-year/2026/generate", new { }));
        var listed = await DataAsync(await client.GetAtAsync(Dossiers + "?fiscal_year=2026"));
        var onlyLocked = await DataAsync(await client.GetAtAsync(Dossiers + "?status=LOCKED"));
        var shown = await DataAsync(await client.GetAtAsync($"{Dossiers}/{ofRun.GetProperty("id").GetString()}"));
        using var unknown = await client.GetAtAsync($"{Dossiers}/{Guid.NewGuid()}");

        Assert.Equal("dossier_not_found", await CodeAsync(none, HttpStatusCode.NotFound));
        Assert.Equal("no_ledger_data", await CodeAsync(noData, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("GENERATED", generated.GetProperty("status").GetString());
        Assert.Equal("VERIFIED", verified.GetProperty("status").GetString());
        Assert.Equal("Checked", verified.GetProperty("verification_note").GetString());
        Assert.Equal("LOCKED", approved.GetProperty("dossier").GetProperty("status").GetString());
        Assert.Equal("dossier_locked", await CodeAsync(locked, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(JsonValueKind.Null, preview.GetProperty("id").ValueKind);
        Assert.Equal("FISCAL_YEAR", yearly.GetProperty("scope").GetString());
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Equal(1, onlyLocked.GetArrayLength());
        Assert.Equal("dossier_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal(64, shown.GetProperty("checksum").GetString()!.Length);
        var italian = shown.GetProperty("it_country_file");
        Assert.Equal(2, italian.GetProperty("entity_structure").GetArrayLength());
        Assert.Equal("1250.00", italian.GetProperty("transactions")[0].GetProperty("recharge_amount").GetString());
        Assert.Equal("1600.00", shown.GetProperty("cost_base_reconciliation")[0].GetProperty("total_costs").GetString());
        Assert.Equal("0.00", shown.GetProperty("ch_estv_dossier").GetProperty("withholding_tax_risk").GetProperty("exposure_amount").GetString());
        Assert.Equal(1, yearly.GetProperty("benefit_test_evidence").GetProperty("invoice_schedule").GetArrayLength());

        // The second generation replaced the first yearly dossier.
        var listedAfter = await DataAsync(await client.GetAtAsync(Dossiers + "?fiscal_year=2026"));
        var export = $"{Dossiers}/{listedAfter[0].GetProperty("id").GetString()}/export";
        foreach (var format in new[] { "pdf", "csv", "xlsx", "json" })
        {
            foreach (var section in new[] { "all", "it", "ch", "schedule" })
            {
                using var file = await client.GetAtAsync($"{export}?format={format}&section={section}");
                Assert.Equal(HttpStatusCode.OK, file.StatusCode);
                Assert.NotEmpty(await file.Content.ReadAsByteArrayAsync());
            }
        }

        using var badFormat = await client.GetAtAsync(export + "?format=doc");
        Assert.Equal("invalid_export", await CodeAsync(badFormat, HttpStatusCode.UnprocessableEntity));
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var forbidden = await reader.PostJsonAsync(route + "/dossier/generate", new { });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static object Request(string agreementId) =>
        new { period_start = "2026-01-01", period_end = "2026-01-31", agreement_ids = new[] { agreementId } };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private static async Task BenchmarkAsync(HttpClient client, decimal q1, decimal median, decimal q3) =>
        _ = await DataAsync(
            await client.PostJsonAsync(Root + "/benchmarks", new
            {
                service_category = "MANAGEMENT_FEES",
                tp_method = "COST_PLUS",
                profit_level_indicator = "NET_COST_PLUS",
                fiscal_year = 2026,
                jurisdiction_axis = "DOMESTIC",
                study_reference = "Test study",
                sample_size = 20,
                min_value = 1,
                q1_value = q1,
                median_value = median,
                q3_value = q3,
                max_value = 20,
            }),
            HttpStatusCode.Created);

    private async Task<string> InvoicedAgreementAsync(HttpClient client, IntercompanyWorld world, string code)
    {
        var (agreementId, center) = await ActiveAgreementAsync(client, world, code, verified: true);
        await CostsAsync(world.Parent, center);
        var run = await DataAsync(await client.PostJsonAsync(Runs, Request(agreementId)), HttpStatusCode.Created);
        _ = await DataAsync(await client.PostJsonAsync($"{Runs}/{run.GetProperty("id").GetString()}/approve", new { }));
        return agreementId;
    }

    private async Task<(string Id, Guid Center)> ActiveAgreementAsync(HttpClient client, IntercompanyWorld world, string code, bool verified)
    {
        var center = await factory.InGlobalScopeAsync(async context =>
        {
            var created = new ControllingCostCenter { Code = "CC-" + code, Name = "Shared services" };
            created.AssignTenant(world.Parent);
            _ = context.Set<ControllingCostCenter>().Add(created);
            _ = await context.SaveChangesAsync();
            return created.Id;
        });
        var agreement = await DataAsync(
            await client.PostJsonAsync(Agreements, new
            {
                recipient_tenant_id = world.Member,
                recipient_contact_id = world.Customer,
                contract_code = code,
                title = "Management services",
                service_category = "MANAGEMENT_FEES",
                tp_method = "COST_PLUS",
                markup_percentage = 5,
                allocation_driver = "HEADCOUNT",
                driver_certified_values = new { value = 10, certified_by = "CFO", certified_at = "2026-01-15" },
                shared_cost_center_ids = new[] { center },
                currency = "EUR",
                vat_rate = 22,
                jurisdiction_axis = "DOMESTIC",
                effective_from = "2026-01-01",
            }),
            HttpStatusCode.Created);
        var id = agreement.GetProperty("id").GetString()!;
        _ = await DataAsync(await client.PostJsonAsync($"{Agreements}/{id}/activate", new { }));
        if (verified)
        {
            var verdict = new { verified = true, description = "Real services", checklist = Checks.Select(key => new { key, @checked = true }).ToArray() };
            _ = await DataAsync(await client.PostJsonAsync($"{Agreements}/{id}/benefit-test", verdict));
        }

        return (id, center);
    }

    private Task<int> CostsAsync(Guid tenant, Guid center) =>
        factory.InGlobalScopeAsync(async context =>
        {
            foreach (var (description, amount) in new[] { ("Management support", 1000m), ("Board meeting", 400m), ("Licences on behalf of the subsidiary", 200m) })
            {
                var entry = new ControllingLedgerEntry
                {
                    PostingDate = new DateOnly(2026, 1, 15),
                    FiscalYear = 2026,
                    FiscalMonth = 1,
                    NatureType = "services",
                    CostCenterId = center,
                    Amount = amount,
                    Description = description,
                };
                entry.AssignTenant(tenant);
                _ = context.Set<ControllingLedgerEntry>().Add(entry);
            }

            return await context.SaveChangesAsync();
        });
}

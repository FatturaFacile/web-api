// <copyright file="TransferPricingRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.IntercompanyTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Covers the recharge runs: simulation, approval with intercompany invoices and reversal.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TransferPricingRunTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/transfer-pricing";
    private const string Agreements = Root + "/agreements";
    private const string Runs = Root + "/runs";

    private static readonly string[] Checks =
    [
        "service_actually_rendered", "commercial_benefit_demonstrated", "no_duplicate_service", "no_shareholder_activity",
        "cost_base_documented", "driver_certified", "arm_length_markup_documented",
    ];

    /// <summary>A run is simulated, stored, approved, and reversed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Run_IsSimulatedApprovedAndReversed()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpRun");
        using var http = client;
        await client.AddPartyLinksAsync(world);
        var (agreementId, center) = await ActiveAgreementAsync(client, world, "TPR-1", verified: true);
        var body = Request(agreementId);
        await CostsAsync(world.Parent, center);

        var preview = await DataAsync(await client.PostJsonAsync(Runs + "/preview", body));
        var created = await DataAsync(await client.PostJsonAsync(Runs, body), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        var lines = await DataAsync(await client.GetAtAsync($"{Runs}/{id}/lines?cost_classification=ELIGIBLE_INDIRECT&q=support&agreement_id={agreementId}"));
        var source = lines[0].GetProperty("source_reference_id").GetString();
        var reclassified = await DataAsync(await client.PutJsonAsync(
            $"{Runs}/{id}/lines/reclassify",
            new { source_reference_id = source, classification = "PASS_THROUGH_NO_MARKUP", note = "Bought for the subsidiary" }));
        var recalculated = await DataAsync(await client.PostJsonAsync($"{Runs}/{id}/recalculate", new { }));
        _ = await DataAsync(await client.PutJsonAsync(
            $"{Runs}/{id}/lines/reclassify",
            new { source_reference_id = source, classification = "ELIGIBLE_INDIRECT", note = "Ordinary support" }));
        var approved = await DataAsync(await client.PostJsonAsync($"{Runs}/{id}/approve", new { }));
        using var again = await client.PostJsonAsync($"{Runs}/{id}/approve", new { });
        using var locked = await client.PostJsonAsync($"{Runs}/{id}/recalculate", new { });
        using var used = await client.DeleteAtAsync($"{Agreements}/{agreementId}");
        var charged = await DataAsync(await client.PostJsonAsync(Runs + "/preview", body));
        var listed = await DataAsync(await client.GetAtAsync($"{Runs}?status=INVOICED&fiscal_year=2026&run_type=REGULAR"));
        var reversed = await DataAsync(await client.PostJsonAsync($"{Runs}/{id}/reverse", new { reason = "Wrong period" }));
        using var twice = await client.PostJsonAsync($"{Runs}/{id}/reverse", new { reason = "Wrong period" });
        var freed = await DataAsync(await client.PostJsonAsync(Runs + "/preview", body));
        var shown = await DataAsync(await client.GetAtAsync($"{Runs}/{id}"));

        var header = preview.GetProperty("header");
        Assert.Equal("1600.00", header.GetProperty("total_raw_costs").GetString());
        Assert.Equal("400.00", header.GetProperty("excluded_shareholder_costs").GetString());
        Assert.Equal("200.00", header.GetProperty("passthrough_costs").GetString());
        Assert.Equal("1000.00", header.GetProperty("eligible_cost_base").GetString());
        Assert.Equal("50.00", header.GetProperty("applied_markup_amount").GetString());
        Assert.Equal("1250.00", header.GetProperty("total_recharge_amount").GetString());
        Assert.Equal(3, preview.GetProperty("invoices_preview")[0].GetProperty("items").GetArrayLength());
        Assert.Equal("SIMULATED", created.GetProperty("status").GetString());
        Assert.StartsWith("TP-2026-", created.GetProperty("run_code").GetString(), StringComparison.Ordinal);
        Assert.Equal("1200.00", reclassified.GetProperty("passthrough_costs").GetString());
        Assert.Equal("1200.00", recalculated.GetProperty("passthrough_costs").GetString());
        Assert.Equal("INVOICED", approved.GetProperty("status").GetString());
        var invoice = approved.GetProperty("invoices")[0];
        Assert.Equal("ISSUED", invoice.GetProperty("status").GetString());
        Assert.Equal("1250.00", invoice.GetProperty("net_amount").GetString());
        Assert.NotEqual(JsonValueKind.Null, invoice.GetProperty("passive_invoice_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, invoice.GetProperty("transaction_link_id").ValueKind);
        Assert.Equal("run_not_simulated", await CodeAsync(again, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("run_not_editable", await CodeAsync(locked, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("agreement_in_use", await CodeAsync(used, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("0.00", charged.GetProperty("header").GetProperty("total_raw_costs").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("REVERSED", reversed.GetProperty("status").GetString());
        Assert.Equal("CREDITED", reversed.GetProperty("invoices")[0].GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, reversed.GetProperty("invoices")[0].GetProperty("credit_note_id").ValueKind);
        Assert.Equal("run_not_editable", await CodeAsync(twice, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("1600.00", freed.GetProperty("header").GetProperty("total_raw_costs").GetString());
        Assert.Equal("Wrong period", shown.GetProperty("reversal_reason").GetString());
    }

    /// <summary>A refused approval writes nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approval_IsRefused_WithoutPartyLinkOrBenefitTest()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpRefused");
        using var http = client;
        var (unverifiedId, center) = await ActiveAgreementAsync(client, world, "TPF-1", verified: false);
        await CostsAsync(world.Parent, center);
        var first = await DataAsync(await client.PostJsonAsync(Runs, Request(unverifiedId)), HttpStatusCode.Created);
        var route = $"{Runs}/{first.GetProperty("id").GetString()}";

        using var benefit = await client.PostJsonAsync(route + "/approve", new { });
        _ = await DataAsync(await client.PostJsonAsync($"{Agreements}/{unverifiedId}/benefit-test", Verdict()));
        using var link = await client.PostJsonAsync(route + "/approve", new { });
        var shown = await DataAsync(await client.GetAtAsync(route));
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var forbidden = await reader.PostJsonAsync(route + "/approve", new { });
        var discarded = await DataAsync(await client.PostJsonAsync(route + "/reverse", new { reason = "Not needed" }));

        Assert.Equal("benefit_test_not_verified", await CodeAsync(benefit, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("party_link_missing", await CodeAsync(link, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("SIMULATED", shown.GetProperty("status").GetString());
        Assert.Equal(0, shown.GetProperty("invoices").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("REVERSED", discarded.GetProperty("status").GetString());
    }

    /// <summary>Invalid input is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Input_IsChecked()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpInput");
        using var http = client;
        var (agreementId, center) = await ActiveAgreementAsync(client, world, "TPI-1", verified: true);
        await CostsAsync(world.Parent, center);
        var run = await DataAsync(await client.PostJsonAsync(Runs, Request(agreementId)), HttpStatusCode.Created);
        var route = $"{Runs}/{run.GetProperty("id").GetString()}";

        using var empty = await client.PostJsonAsync(Runs + "/preview", new { });
        using var unknown = await client.PostJsonAsync(Runs, Request(Guid.NewGuid().ToString()));
        using var currency = await client.PostJsonAsync(Runs, new { period_start = "2026-01-01", period_end = "2026-01-31", agreement_ids = new[] { agreementId }, currency = "CHF" });
        using var period = await client.PostJsonAsync(Runs, new { period_start = "2025-01-01", period_end = "2025-01-31", agreement_ids = new[] { agreementId } });
        using var source = await client.PutJsonAsync(route + "/lines/reclassify", new { source_reference_id = "nothing", classification = "ELIGIBLE_DIRECT", note = "Because" });
        using var note = await client.PutJsonAsync(route + "/lines/reclassify", new { });
        using var reason = await client.PostJsonAsync(route + "/reverse", new { });
        using var missing = await client.GetAtAsync($"{Runs}/{Guid.NewGuid()}");
        using var lines = await client.GetAtAsync($"{Runs}/{Guid.NewGuid()}/lines");

        Assert.True((await empty.ReadJsonAsync()).HasError("agreement_ids"));
        Assert.Equal("agreement_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal("currency_mismatch", await CodeAsync(currency, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("agreement_period_not_covered", await CodeAsync(period, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("source_not_in_run", await CodeAsync(source, HttpStatusCode.UnprocessableEntity));
        Assert.True((await note.ReadJsonAsync()).HasError("note"));
        Assert.True((await reason.ReadJsonAsync()).HasError("reason"));
        Assert.Equal("run_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
        Assert.Equal("run_not_found", await CodeAsync(lines, HttpStatusCode.NotFound));
    }

    private static object Request(string agreement) => new
    {
        period_start = "2026-01-01",
        period_end = "2026-01-31",
        period_kind = "MONTHLY",
        agreement_ids = new[] { agreement },
    };

    private static object Verdict() => new { verified = true, checklist = Checks.Select(key => new { key, @checked = true }) };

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
            _ = await DataAsync(await client.PostJsonAsync($"{Agreements}/{id}/benefit-test", Verdict()));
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

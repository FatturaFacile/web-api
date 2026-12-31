// <copyright file="TaxPaymentFlowsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>F24 compilation to quietanza, ravvedimento operoso and the Swiss installment plans, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TaxPaymentFlowsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/tax-payments";

    /// <summary>A VAT settlement is compiled, validated, exported, downloaded and reconciled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task F24_IsCompiledExportedAndReconciled()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxFlowF24");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/profile", new { fiscal_code = "12345678901", taxpayer_name = "Acme" }));
        await factory.InGlobalScopeAsync(async context =>
        {
            var settlement = new VatSettlement(VatPeriodicities.Monthly, 2026, 3, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "IT", "EUR", null);
            settlement.ApplyCalculation(new VatSettlementFigures { PayableAmount = 110m }, null);
            settlement.MarkPosted(journalId: Guid.Empty, DateTime.UtcNow, by: null);
            settlement.AssignTenant(world.Tenant);
            _ = context.Set<VatSettlement>().Add(settlement);
            context.Entry(settlement).Property(s => s.SettlementJournalId).CurrentValue = null;
            return await context.SaveChangesAsync();
        });
        var compile = new { year = 2026, period_type = "month", period = 3, sources = new[] { "vat", "withholding", "payroll", "recipients" }, apply_credits = true };

        var compiled = await DataAsync(await client.PostJsonAsync($"{Root}/f24/compile", compile), HttpStatusCode.Created);
        var id = compiled.GetProperty("f24").GetProperty("id").GetString();
        using var again = await client.PostJsonAsync($"{Root}/f24/compile", compile);
        using var early = await client.PostJsonAsync($"{Root}/f24/{id}/export", new { });
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/f24/{id}/validate", new { }));
        var exported = await DataAsync(await client.PostJsonAsync($"{Root}/f24/{id}/export", new { }));
        using var pdf = await client.GetAtAsync($"{Root}/f24/{id}/download/pdf");
        using var telematic = await client.GetAtAsync($"{Root}/f24/{id}/download/telematic");
        using var noReceipt = await client.GetAtAsync($"{Root}/f24/{id}/download/quietanza");
        using var incomplete = await QuietanzaAsync(client, id, "nothing to read");
        var paid = await DataAsync(await QuietanzaAsync(client, id, "Protocollo 26041612345678901 del 16/04/2026"));
        using var receipt = await client.GetAtAsync($"{Root}/f24/{id}/download/quietanza");
        using var twice = await QuietanzaAsync(client, id, "x");

        Assert.Equal("2026-04-16", compiled.GetProperty("f24").GetProperty("payment_due_date").GetString());
        Assert.Equal(110m, compiled.GetProperty("f24").GetProperty("final_net_balance").GetDecimal());
        Assert.Equal("tax_payments_nothing_to_compile", await CodeAsync(again, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("tax_payments_f24_not_validated", await CodeAsync(early, HttpStatusCode.Conflict));
        Assert.Equal("exported", exported.GetProperty("status").GetString());
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal("text/plain", telematic.Content.Headers.ContentType?.MediaType);
        Assert.Equal("tax_payments_f24_file_unavailable", await CodeAsync(noReceipt, HttpStatusCode.NotFound));
        Assert.Equal("tax_payments_quietanza_incomplete", await CodeAsync(incomplete, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("paid_reconciled", paid.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, receipt.StatusCode);
        Assert.Equal("tax_payments_f24_already_reconciled", await CodeAsync(twice, HttpStatusCode.Conflict));
    }

    /// <summary>A ravvedimento is simulated, stored and added to a delegation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ravvedimento_IsSimulatedStoredAndApplied()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxFlowRavvedimento");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/profile", new { fiscal_code = "12345678901" }));
        var input = new { original_tax_code = "6001", original_tax_amount = 1000, original_due_date = "2026-01-16", planned_late_payment_date = "2026-01-26" };

        var simulated = await DataAsync(await client.PostJsonAsync($"{Root}/ravvedimento/simulate", input));
        var stored = await DataAsync(await client.PostJsonAsync($"{Root}/ravvedimento", input), HttpStatusCode.Created);
        using var unknown = await client.PostJsonAsync($"{Root}/ravvedimento", new { original_tax_code = "0000", original_tax_amount = 1, original_due_date = "2026-01-16", planned_late_payment_date = "2026-01-26" });
        var f24 = await DataAsync(
            await client.PostJsonAsync($"{Root}/f24", new { payment_due_date = "2026-02-16", lines = new[] { new { section = "erario", tax_code = "6001", reference_year = "2025", debit_amount = 1000 } } }),
            HttpStatusCode.Created);
        var applied = await DataAsync(await client.PostJsonAsync($"{Root}/f24/{f24.GetProperty("id").GetString()}/ravvedimento", input));

        Assert.Equal("dlgs_87_2024", simulated.GetProperty("regime").GetString());
        Assert.Equal(10, simulated.GetProperty("delay_days_count").GetInt32());
        Assert.Equal(8.33m, simulated.GetProperty("calculated_penalty_amount").GetDecimal());
        Assert.Equal(0.44m, simulated.GetProperty("calculated_interest_amount").GetDecimal());
        Assert.Equal(8.33m, stored.GetProperty("calculated_penalty_amount").GetDecimal());
        Assert.Equal("tax_payments_tax_code_unknown", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.True(applied.GetProperty("lines").GetArrayLength() >= 2);
    }

    /// <summary>A plan is synchronised, linked to a QR-bill, exported as pain.001 and paid.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SwissPlan_IsSyncedExportedAndPaid()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxFlowSwiss");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/profile", new { country = "CH", canton_code = "ZH", taxpayer_name = "Acme AG", debtor_iban = "CH9300762011623852957" }));
        var sync = new { tax_year = 2030, authority_level = "federal_direct_tax_ifd", ytd_profit = 100000, as_of = "2030-06-30" };

        var plan = await DataAsync(await client.PostJsonAsync($"{Root}/swiss/schedules/sync", sync));
        var id = plan.GetProperty("id").GetString();
        var installment = plan.GetProperty("installments")[0].GetProperty("id").GetString();
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/swiss/schedules/sync", sync));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/swiss/schedules?tax_year=2030&authority_level=federal_direct_tax_ifd&canton_code=zh"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/swiss/schedules/{id}"));
        using var noQr = await client.PostJsonAsync($"{Root}/swiss/schedules/{id}/pain001", new { });
        using var badQr = await client.PostJsonAsync($"{Root}/swiss/schedules/{id}/installments/{installment}/qr-bill", new { qr_payload = "no" });
        var linked = await DataAsync(await client.PostJsonAsync($"{Root}/swiss/schedules/{id}/installments/{installment}/qr-bill", new { qr_payload = QrPayload() }));
        var export = await DataAsync(await client.PostJsonAsync($"{Root}/swiss/schedules/{id}/pain001", new { version = "09" }), HttpStatusCode.Created);
        using var xml = await client.GetAtAsync($"{Root}/swiss/pain001/{export.GetProperty("id").GetString()}/download");
        var paid = await DataAsync(await client.PostJsonAsync($"{Root}/swiss/schedules/{id}/payments", new { installment_id = installment, paid_amount = 1949.75, payment_date = "2030-03-01" }));
        var cost = await DataAsync(await client.PostJsonAsync($"{Root}/swiss/late-payment-cost", new { tax_year = 2030, authority_level = "federal_direct_tax_ifd", amount = 3600, due_date = "2030-03-31", payment_date = "2030-04-30" }));
        using var unknown = await client.GetAtAsync($"{Root}/swiss/schedules/{Guid.NewGuid()}");
        using var missingExport = await client.GetAtAsync($"{Root}/swiss/pain001/{Guid.NewGuid()}/download");

        Assert.Equal(8500m, plan.GetProperty("estimated_final_tax_liability").GetDecimal());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.NotEqual(0, shown.GetProperty("issues").GetArrayLength());
        Assert.Equal("tax_payments_pain001_no_installments", await CodeAsync(noQr, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badQr.StatusCode);
        Assert.Equal(1949.75m, linked.GetProperty("installments")[0].GetProperty("billed_amount").GetDecimal());
        Assert.Equal(1949.75m, export.GetProperty("control_sum").GetDecimal());
        Assert.Contains("<Prtry>QRR</Prtry>", await xml.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("paid", paid.GetProperty("installments")[0].GetProperty("status").GetString());
        Assert.Equal(9m, cost.GetProperty("default_interest").GetDecimal());
        Assert.Equal("tax_payments_swiss_schedule_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal("tax_payments_pain001_export_not_found", await CodeAsync(missingExport, HttpStatusCode.NotFound));
    }

    private static string QrPayload()
    {
        var lines = new string[31];
        Array.Fill(lines, string.Empty);
        (int Index, string Value)[] values =
        [
            (0, "SPC"), (1, "0200"), (2, "1"), (3, "CH4431999123000889012"), (4, "S"), (5, "Steueramt"), (6, "Rue du Lac"), (7, "1268"), (8, "2501"), (9, "Biel"), (10, "CH"),
            (18, "1949.75"), (19, "CHF"), (27, "QRR"), (28, "210000000003139471430009017"), (30, "EPD"),
        ];
        foreach (var (index, value) in values)
        {
            lines[index] = value;
        }

        return string.Join('\n', lines);
    }

    private static async Task<HttpResponseMessage> QuietanzaAsync(HttpClient client, string? id, string text)
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(text));
        file.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        form.Add(file, "receipt", "quietanza.txt");
        return await client.PostAsync(new Uri($"{Root}/f24/{id}/quietanza", UriKind.Relative), form);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.ToString());
        return body.GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.ToString());
        return body.GetProperty("code").GetString();
    }
}

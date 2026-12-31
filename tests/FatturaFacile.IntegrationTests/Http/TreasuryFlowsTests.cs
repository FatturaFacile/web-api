// <copyright file="TreasuryFlowsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The payment flows, the scadenzario, the exchange risk and the refusals of an installation without open banking.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryFlowsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Treasury = "/api/v1/treasury";
    private const string ItalianIban = "IT60X0542811101000000123456";
    private const string SwissIban = "CH9300762011623852957";

    private static string Tomorrow => DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public async Task OpenBanking_WithoutProvider_Answers503()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrObRefused");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var status = await client.GetAtAsync($"{Treasury}/open-banking/status");
        using var consent = await client.PostAsJsonAsync($"{Treasury}/open-banking/consents", new { iban = ItalianIban });

        Assert.False((await status.ReadJsonAsync()).GetProperty("data").GetProperty("available").GetBoolean());
        Assert.Equal(HttpStatusCode.ServiceUnavailable, consent.StatusCode);
    }

    [Theory]
    [InlineData("sepa_pain001_03", ItalianIban, "EUR", null)]
    [InlineData("cbi_sepa_03", ItalianIban, "EUR", "ABCD1234")]
    [InlineData("ch_pain001_09", SwissIban, "CHF", null)]
    [InlineData("ch_pain001_03", SwissIban, "CHF", null)]
    public async Task PaymentFlows_PreviewAndStoreABatch(string flow, string iban, string currency, string? cuc)
    {
        var world = await factory.SeedInvoicingWorldAsync("TrFlow" + flow);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client, iban, currency);
        var body = new
        {
            flow,
            bank_account_id = bank,
            execution_date = Tomorrow,
            cuc,
            category_purpose = "SUPP",
            charge_bearer = "SLEV",
            lines = new[]
            {
                new { recipient_name = "Supplier", recipient_iban = "DE89370400440532013000", recipient_bic = "COBADEFFXXX", amount = 10.5m, structured_creditor_ref = "RF18539007547034", end_to_end_id = "E2E-" + flow },
            },
        };

        using var preview = await client.PostAsJsonAsync($"{Treasury}/payment-flows/preview", body);
        using var batch = await client.PostAsJsonAsync($"{Treasury}/payment-flows/batches", body);
        using var again = await client.PostAsJsonAsync($"{Treasury}/payment-flows/batches", body);

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var xml = (await preview.ReadJsonAsync()).GetProperty("data").GetProperty("xml").GetString()!;
        Assert.Contains("RF18539007547034", xml, StringComparison.Ordinal);
        Assert.Equal(cuc is not null, xml.Contains("<Issr>CBI</Issr>", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.Created, batch.StatusCode);
        Assert.Equal("draft", (await batch.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task PaymentFlows_ListTheFlows_ThePayables_AndRefuseBadFiles()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrFlowBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client, ItalianIban, "EUR");
        var line = new { recipient_name = "S", recipient_iban = "nope", amount = 1.005m, currency = "USD", structured_creditor_ref = "123" };

        using var flows = await client.GetAtAsync($"{Treasury}/payment-flows");
        using var payables = await client.GetAtAsync($"{Treasury}/payment-flows/payables?currency=eur");
        using var rules = await client.PostAsJsonAsync($"{Treasury}/payment-flows/preview", new { flow = "cbi_sepa_03", bank_account_id = bank, execution_date = Tomorrow, lines = new[] { line, line } });
        using var form = await client.PostAsJsonAsync($"{Treasury}/payment-flows/preview", new { });
        using var batchForm = await client.PostAsJsonAsync($"{Treasury}/payment-flows/batches", new { execution_date = "2000-01-01", lines = Array.Empty<object>() });
        using var unknownBank = await client.PostAsJsonAsync($"{Treasury}/payment-flows/preview", new { flow = "sepa_pain001_03", bank_account_id = Guid.NewGuid(), execution_date = Tomorrow, lines = new[] { line } });

        Assert.Equal(4, (await flows.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, payables.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, form.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, batchForm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownBank.StatusCode);
    }

    [Fact]
    public async Task Scadenzario_ListsReceivablesAndDeadlines()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrScad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await client.GetAtAsync($"{Treasury}/scadenzario?from=2026-01-01&to=2026-03-31");
        using var deadlines = await client.GetAtAsync($"{Treasury}/scadenzario?from=2026-01-01&to=2026-01-31&sources[]=f24");
        using var byDefault = await client.GetAtAsync($"{Treasury}/scadenzario");
        using var tooLong = await client.GetAtAsync($"{Treasury}/scadenzario?from=2024-01-01&to=2026-01-01");
        using var backwards = await client.GetAtAsync($"{Treasury}/scadenzario?from=2026-02-01&to=2026-01-01");
        using var badSource = await client.GetAtAsync($"{Treasury}/scadenzario?sources=x&from=y");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        var entries = (await deadlines.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, entries.GetArrayLength());
        Assert.Equal("f24_deadline", entries[0].GetProperty("source").GetString());
        Assert.Equal(HttpStatusCode.OK, byDefault.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSource.StatusCode);
    }

    [Fact]
    public async Task Fx_ComputesExposure_AndRefusesRevaluationWithoutWhatItNeeds()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrFx");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var none = await client.PostAsJsonAsync($"{Treasury}/fx/revalue", new { period_end_date = "2026-01-31" });
        _ = await OpenBankAsync(client, "GB82WEST12345698765432", "USD");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "USD", new DateOnly(2026, 1, 30), 1.1m);

        using var exposure = await client.GetAtAsync($"{Treasury}/fx/exposure?as_of_date=2026-01-31");
        using var again = await client.GetAtAsync($"{Treasury}/fx/exposure?as_of_date=2026-01-31");
        using var badDate = await client.GetAtAsync($"{Treasury}/fx/exposure?as_of_date=x&company_id={Guid.CreateVersion7()}");
        using var unlinked = await client.PostAsJsonAsync($"{Treasury}/fx/revalue", new { period_end_date = "2026-01-31", currency = "usd" });
        using var spot = await client.PostAsJsonAsync($"{Treasury}/fx/revalue", new { period_end_date = "2026-01-31", spot_rate = 1.2m });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        var position = (await exposure.ReadJsonAsync()).GetProperty("USD");
        Assert.Equal(1.1m, position.GetProperty("latest_spot_rate").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unlinked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, spot.StatusCode);
    }

    [Fact]
    public async Task Fx_Revaluation_PostsTheUnrealisedDifferencesOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrFxPost");
        var first = await factory.AddLedgerAccountAsync(world.Tenant, "1031", "asset");
        var second = await factory.AddLedgerAccountAsync(world.Tenant, "1032", "asset");
        _ = await factory.AddLedgerAccountAsync(world.Tenant, "7100", "revenue");
        _ = await factory.AddLedgerAccountAsync(world.Tenant, "6810", "expense");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "USD", today.AddDays(-2), 1.1m);
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "USD", today, 1.25m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var source = await client.PostAsJsonAsync($"{Treasury}/bank-accounts", new { bank_name = "A", iban = SwissIban, currency = "USD", gl_account_id = first });
        using var target = await client.PostAsJsonAsync($"{Treasury}/bank-accounts", new { bank_name = "B", iban = ItalianIban, currency = "USD", gl_account_id = second });
        var from = (await source.ReadJsonAsync()).GetProperty("data").Id();
        var to = (await target.ReadJsonAsync()).GetProperty("data").Id();
        using var moved = await client.PostAsJsonAsync($"{Treasury}/transfers", new { from_bank_account_id = from, to_bank_account_id = to, amount = 100m, transfer_date = today.AddDays(-1).Day(), idempotency_key = "fx-1" });
        Assert.Equal(HttpStatusCode.Created, moved.StatusCode);

        var body = new { period_end_date = today.Day() };
        using var unconfigured = await client.PostAsJsonAsync($"{Treasury}/fx/revalue", body);
        using var configure = await client.PutAsJsonAsync("/api/v1/settings/preferences/banking", new { ledger_defaults = new { fx_unrealised_gain_account_code = "7100", fx_unrealised_loss_account_code = "6810" } });
        using var posted = await client.PostAsJsonAsync($"{Treasury}/fx/revalue", body);
        using var repeated = await client.PostAsJsonAsync($"{Treasury}/fx/revalue", body);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfigured.StatusCode);
        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        var rows = (await posted.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, rows.Count);
        Assert.Equal(0m, rows.Sum(r => r.GetProperty("unrealized_gain_loss").AsDecimal()));
        Assert.All(rows, r => Assert.NotEqual(0m, r.GetProperty("unrealized_gain_loss").AsDecimal()));
        var again = (await repeated.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.Id()).ToList();
        Assert.Equal(rows.Select(r => r.Id()), again);
    }

    private static async Task<string> OpenBankAsync(HttpClient client, string iban, string currency)
    {
        using var response = await client.PostAsJsonAsync($"{Treasury}/bank-accounts", new { bank_name = "Bank " + iban[..4], iban, currency, opening_balance = 100m });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}

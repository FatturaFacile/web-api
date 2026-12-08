// <copyright file="QuarterlyVatInterestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;
using static FatturaFacile.IntegrationTests.Support.VatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The quarterly interest is booked when the settlement is posted, so the quarterly communication and the annual reconciliation
/// find on the settlement account exactly what the settlement says is owed, before and after the payment.
/// </summary>
/// <param name="factory">The application factory.</param>
public sealed class QuarterlyVatInterestTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task PostedQuarterReconcilesWithTheLedgerBeforeAndAfterThePayment()
    {
        using var world = await factory.SeedVatWorldAsync("QviReconcile");
        await factory.SetTenantAsync(world.World.Tenant, "IT", fiscalCode: null, "IT12345678903");
        using var configured = await world.Client.PutAsJsonAsync(TaxSettingsRoot, new { periodicity = "quarterly" });
        _ = await factory.PostSaleAsync(world, "2026-03-10", 10000m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 5000m);
        var settlement = await PostAsync(world.Client, TaxSettlementsRoot + "/calculate", new { year = 2026, period = 1, period_type = "quarterly" });

        var journal = await PostAsync(world.Client, $"{TaxSettlementsRoot}/{settlement.Id()}/post", new { });
        var lipe = await PostAsync(world.Client, "/api/v1/italian-vat/lipe", new { year = 2026, quarter = 1 });
        var reconciled = await PostAsync(world.Client, $"/api/v1/italian-vat/lipe/{lipe.Id()}/reconcile", new { });
        var unpaid = await PostAsync(world.Client, "/api/v1/italian-vat/annual-vat/2026/calculate", new { });
        _ = await PostAsync(world.Client, $"{TaxSettlementsRoot}/{settlement.Id()}/pay", new { payment_date = "2026-04-16", bank_account_id = world.Bank });
        var paid = await PostAsync(world.Client, "/api/v1/italian-vat/annual-vat/2026/calculate", new { });

        var interest = Assert.Single(journal.GetProperty("lines").EnumerateArray(), l => string.Equals(l.GetProperty("account_id").GetString(), world.Interest, StringComparison.Ordinal));
        Assert.Equal(11m, interest.GetProperty("debit_amount").AsDecimal());
        var reconciliation = reconciled.GetProperty("reconciliation");
        Assert.Equal(("balanced", "0.00"), (reconciliation.GetProperty("status").GetString(), reconciliation.GetProperty("total_difference").GetString()));
        Assert.Equal(("1111.00", "0.00"), (unpaid.GetProperty("ledger_balance").GetString(), unpaid.GetProperty("difference").GetString()));
        Assert.Equal(("0.00", "0.00"), (paid.GetProperty("ledger_balance").GetString(), paid.GetProperty("difference").GetString()));
    }

    private static async Task<JsonElement> PostAsync(HttpClient client, string path, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, text);
        using var document = JsonDocument.Parse(text);
        return document.RootElement.TryGetProperty("data", out var data) ? data.Clone() : document.RootElement.Clone();
    }
}

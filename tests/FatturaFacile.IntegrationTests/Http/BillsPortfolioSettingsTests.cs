// <copyright file="BillsPortfolioSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The dictionary, the stamp duty rules and calculation, and the accounts of the bills portfolio.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class BillsPortfolioSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/bills-portfolio";

    [Fact]
    public async Task Dictionary_DescribesTheVocabularies()
    {
        var world = await factory.SeedInvoicingWorldAsync("BpDictionary");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/dictionary");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.DataAsync();
        Assert.Equal((5, 2, 12, 4), (data.GetProperty("effect_types").GetArrayLength(), data.GetProperty("directions").GetArrayLength(), data.GetProperty("statuses").GetArrayLength(), data.GetProperty("list_types").GetArrayLength()));
        Assert.Contains("IT", data.GetProperty("countries").EnumerateArray().Select(c => c.GetString()));
    }

    [Fact]
    public async Task StampRules_PreferTheCompanyRule_AndKeepTheDefaultsReadOnly()
    {
        var world = await factory.SeedInvoicingWorldAsync("BpStamps");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var defaults = await CalculateAsync(client, 1000.50m, 10m);
        Assert.Equal((13.20m, "INSUFFICIENTE", 3.20m), (defaults.GetProperty("expected").AsDecimal(), defaults.GetProperty("status").GetString(), defaults.GetProperty("shortfall").AsDecimal()));

        using var created = await client.PostAsJsonAsync($"{Root}/stamp-rules", new { country = "it", effect_type = "PAGHERO", rate_per_mille = 20, rounding_unit = 100, legal_reference = "Company" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var rule = await created.DataAsync();
        var id = rule.GetProperty("id").GetString();
        Assert.Equal(("IT", false), (rule.GetProperty("country").GetString(), rule.GetProperty("is_global").GetBoolean()));
        Assert.Equal(20m, (await CalculateAsync(client, 1000m, 20m)).GetProperty("expected").AsDecimal());

        using var updated = await client.PutAsJsonAsync($"{Root}/stamp-rules/{id}", new { rate_per_mille = 15 });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal((15m, "Company"), ((await updated.DataAsync()).GetProperty("rate_per_mille").AsDecimal(), rule.GetProperty("legal_reference").GetString()));

        using var listed = await client.GetAtAsync($"{Root}/stamp-rules");
        var rows = (await listed.DataAsync()).EnumerateArray().ToList();
        var global = rows.First(r => r.GetProperty("is_global").GetBoolean()).GetProperty("id").GetString();
        using var readOnly = await client.PutAsJsonAsync($"{Root}/stamp-rules/{global}", new { rate_per_mille = 1 });
        using var unknown = await client.PutAsJsonAsync($"{Root}/stamp-rules/{Guid.NewGuid()}", new { rate_per_mille = 1 });
        using var invalid = await client.PostAsJsonAsync($"{Root}/stamp-rules", new { country = "ITA", effect_type = "ASSEGNO_BANCARIO", rate_per_mille = 101, valid_from = "2026-02-01", valid_to = "2026-01-01" });
        using var badCalculation = await client.PostAsJsonAsync($"{Root}/stamp-duty/calculate", new { country = "1" });

        Assert.Equal<HttpStatusCode>([HttpStatusCode.Forbidden, HttpStatusCode.NotFound], [readOnly.StatusCode, unknown.StatusCode]);
        (await invalid.ReadJsonAsync()).AssertErrors("country", "effect_type", "rate_per_mille", "valid_to");
        (await badCalculation.ReadJsonAsync()).AssertErrors("effect_type", "amount", "country");
    }

    [Fact]
    public async Task AccountDefaults_FallBackToTheBuiltInAccounts_AndCanBeOverridden()
    {
        var world = await factory.SeedInvoicingWorldAsync("BpAccounts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { account_code = "1301", account_name = "Effetti", account_type = "asset", normal_balance = "debit" };

        using var saved = await client.PutAsJsonAsync($"{Root}/account-defaults/bills_in_portfolio", body);
        using var again = await client.PutAsJsonAsync($"{Root}/account-defaults/bills_in_portfolio", new { account_code = "1302", account_name = "Effetti", account_type = "asset", normal_balance = "debit", is_active = false });
        using var unknown = await client.PutAsJsonAsync($"{Root}/account-defaults/nothing", body);
        using var invalid = await client.PutAsJsonAsync($"{Root}/account-defaults/bills_in_portfolio", new { account_type = "gold", normal_balance = "left" });
        using var forbidden = await reader.PutAsJsonAsync($"{Root}/account-defaults/bills_in_portfolio", body);
        using var listed = await client.GetAtAsync($"{Root}/account-defaults");

        Assert.Equal<HttpStatusCode>([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.NotFound, HttpStatusCode.Forbidden], [saved.StatusCode, again.StatusCode, unknown.StatusCode, forbidden.StatusCode]);
        (await invalid.ReadJsonAsync()).AssertErrors("account_code", "account_name", "account_type", "normal_balance");
        var rows = (await listed.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(16, rows.Count);
        var row = rows.Single(r => string.Equals(r.GetProperty("role").GetString(), "bills_in_portfolio", StringComparison.Ordinal));
        Assert.Equal(("1302", false, true), (row.GetProperty("account_code").GetString(), row.GetProperty("is_active").GetBoolean(), row.GetProperty("is_custom").GetBoolean()));
    }

    private static async Task<JsonElement> CalculateAsync(HttpClient client, decimal amount, decimal declared)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/stamp-duty/calculate", new { effect_type = "PAGHERO", amount, stamp_duty_declared = declared, country = "IT", issue_date = "2026-03-01" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.DataAsync();
    }
}

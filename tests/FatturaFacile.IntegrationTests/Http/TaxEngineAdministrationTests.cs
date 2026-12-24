// <copyright file="TaxEngineAdministrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The rules, pro rata preview, settings, ledger and VAT rates of the international tax engine, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TaxEngineAdministrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = TaxEngineTestSupport.Root + "/rules";

    private const string ProRata = TaxEngineTestSupport.Root + "/pro-rata";

    private const string Settings = TaxEngineTestSupport.Root + "/settings";

    private const string Transactions = TaxEngineTestSupport.Root + "/transactions";

    private const string VatRates = TaxEngineTestSupport.Root + "/vat-rates";

    /// <summary>The decision matrix comes in evaluation order with its names.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rules_AreListedInPriorityOrder()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxRules");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAtAsync(Rules);
        using var unauthenticated = await anonymous.GetAtAsync(Rules);

        var rules = (await response.DataAsync()).EnumerateArray().ToList();
        var priorities = rules.ConvertAll(r => r.GetProperty("priority_order").GetInt32());
        Assert.Equal(priorities.Order(), priorities);
        Assert.Equal("it_pa_split", rules[0].GetProperty("rule_key").GetString());
        Assert.True(rules[0].GetProperty("is_global").GetBoolean());
        Assert.False(string.IsNullOrEmpty(rules[0].GetProperty("rule_name").GetString()));
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    /// <summary>A period across the Swiss rate change is split; bad input and unknown codes are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ProRata_SplitsAPeriodAndRefusesBadInput()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxProRata");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { vat_code = "CH-STD", service_period_start_date = "2023-07-01", service_period_end_date = "2024-06-30", net_amount = 1000, currency = "chf" };

        using var response = await client.PostJsonAsync(ProRata, body);
        using var unknown = await client.PostJsonAsync(ProRata, new { vat_code = "XX", body.service_period_start_date, body.service_period_end_date, body.net_amount, body.currency });
        using var invalid = await client.PostJsonAsync(ProRata, new { vat_code = "CH-STD", service_period_start_date = "2024-02-01", service_period_end_date = "2024-01-01", net_amount = "x" });

        var data = await response.DataAsync();
        Assert.True(data.GetProperty("is_pro_rata_split").GetBoolean());
        Assert.Equal(2, data.GetProperty("intervals").GetArrayLength());
        Assert.Equal(366, data.GetProperty("total_days").GetInt32());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.Content.ReadAsStringAsync();
        Assert.Contains("net_amount", errors, StringComparison.Ordinal);
        Assert.Contains("currency", errors, StringComparison.Ordinal);
    }

    /// <summary>The settings start from the company profile, change partially and need write access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreReadAndChanged()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var initial = await client.GetAtAsync(Settings);
        using var saved = await client.PutJsonAsync(Settings, new { fiscal_country = "CH", oss_voluntary_opt_in = true, vat_identification_number = "CHE-123" });
        using var partial = await client.PutJsonAsync(Settings, new { ioss_registered = true, ioss_number = "IM0000000001", ch_mail_order_registered_at = "2026-01-01" });
        using var invalid = await client.PutJsonAsync(Settings, new { fiscal_country = "FR", vies_active = (bool?)null });
        using var forbidden = await reader.PutJsonAsync(Settings, new { oss_voluntary_opt_in = false });

        Assert.False((await initial.DataAsync()).GetProperty("oss_voluntary_opt_in").GetBoolean());
        Assert.Equal("CH", (await saved.DataAsync()).GetProperty("fiscal_country").GetString());
        var data = await partial.DataAsync();
        Assert.True(data.GetProperty("oss_voluntary_opt_in").GetBoolean());
        Assert.True(data.GetProperty("ioss_registered").GetBoolean());
        Assert.Equal("CHE-123", data.GetProperty("vat_identification_number").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>A recorded line enters the ledger and the threshold snapshot; a credit note is negative.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transactions_AreRecordedInTheLedger()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxRecord");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var invoice = await client.PostJsonAsync(Transactions, Line("A-1", "DE", "EUR", 1000m));
        using var credit = await client.PostJsonAsync(Transactions, Line("C-1", "DE", "EUR", 100m, "credit_note"));
        using var domestic = await client.PostJsonAsync(Transactions, Line("D-1", "IT", "EUR", 100m));
        using var noRate = await client.PostJsonAsync(Transactions, Line("P-1", "PL", "PLN", 100m));
        using var invalid = await client.PostJsonAsync(Transactions, new { document_type = "quote" });
        using var forbidden = await reader.PostJsonAsync(Transactions, Line("R-1", "DE", "EUR", 100m));
        using var settings = await client.GetAtAsync(Settings);

        var recorded = await invoice.DataAsync(HttpStatusCode.Created);
        Assert.Equal(1000m, recorded.GetProperty("ledger_entries")[0].GetProperty("net_amount_eur").GetDecimal());
        var credited = await credit.DataAsync(HttpStatusCode.Created);
        Assert.Equal(-100m, credited.GetProperty("ledger_entries")[0].GetProperty("net_amount_eur").GetDecimal());
        Assert.Equal(900m, (await settings.DataAsync()).GetProperty("eu_b2c_volume_eur_ytd").GetDecimal());
        Assert.Contains("tax_engine_not_cross_border", await domestic.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("tax_engine_exchange_rate_missing", await noRate.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        var errors = await invalid.Content.ReadAsStringAsync();
        Assert.Contains("document_number", errors, StringComparison.Ordinal);
        Assert.Contains("seller_country", errors, StringComparison.Ordinal);
        Assert.Contains("document_type", errors, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>The rate list filters by country, category, day and text.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task VatRates_AreFiltered()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxRateList");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var swiss = await ListAsync(client, "?country=ch&category=standard&on_date=2023-12-31");
        var union = await ListAsync(client, "?country=EU-27&category=standard&on_date=2026-04-15");
        var natura = await ListAsync(client, "?search=N3.2");
        using var invalid = await client.GetAtAsync(VatRates + "?category=nope&on_date=31/12/2023");

        Assert.Equal(7.7m, Assert.Single(swiss).GetProperty("rate_on_date").GetDecimal());
        Assert.Equal(27, union.Select(c => c.GetProperty("country_jurisdiction").GetString()).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("N3.2", natura[0].GetProperty("intervals")[0].GetProperty("sdi_natura_code_it").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>Changing a shared code copies it into the company; only the copy can be changed or deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task VatRateIntervals_AreCopiedChangedAndDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxRateEdit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var shared = Assert.Single(await ListAsync(client, "?search=DE-STD"));
        var intervals = VatRates + "/" + shared.GetProperty("id").GetString() + "/intervals";
        var sharedInterval = shared.GetProperty("intervals")[0].GetProperty("id").GetString();
        var change = new { valid_from_date = "2028-01-01", percentage_rate = 20, close_previous = true };

        using var readOnly = await client.DeleteAtAsync(VatRates + "/intervals/" + sharedInterval);
        using var forbidden = await reader.PostJsonAsync(intervals, change);
        using var overlap = await client.PostJsonAsync(intervals, new { valid_from_date = "2027-01-01", percentage_rate = 20 });
        using var invalid = await client.PostJsonAsync(intervals, new { valid_from_date = "2027-02-01", valid_to_date = "2027-01-01", percentage_rate = 120, estv_form_code_ch = "999", sdi_natura_code_it = "N9" });
        using var missing = await client.PostJsonAsync(VatRates + "/" + Guid.CreateVersion7() + "/intervals", change);
        using var created = await client.PostJsonAsync(intervals, change);

        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Contains("tax_engine_interval_overlap", await overlap.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var copy = await created.DataAsync(HttpStatusCode.Created);
        Assert.False(copy.GetProperty("is_global").GetBoolean());
        Assert.NotEqual(shared.GetProperty("id").GetString(), copy.GetProperty("id").GetString());
        var added = copy.GetProperty("intervals").EnumerateArray().Single(i => string.Equals(i.GetProperty("valid_from_date").GetString(), "2028-01-01", StringComparison.Ordinal));

        // A second change through the shared identifiers reaches the same copy.
        using var again = await client.PutJsonAsync(intervals + "/" + sharedInterval, new { valid_from_date = "2000-01-01", valid_to_date = "2000-12-31", percentage_rate = 16 });
        using var unknownInterval = await client.PutJsonAsync(intervals + "/" + Guid.CreateVersion7(), change);
        using var deleted = await client.DeleteAtAsync(VatRates + "/intervals/" + added.GetProperty("id").GetString());
        using var gone = await client.DeleteAtAsync(VatRates + "/intervals/" + added.GetProperty("id").GetString());
        var after = Assert.Single(await ListAsync(client, "?search=DE-STD"));

        Assert.Equal(copy.GetProperty("id").GetString(), (await again.DataAsync()).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownInterval.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.False(after.GetProperty("is_global").GetBoolean());
    }

    private static Dictionary<string, object> Line(string number, string shipTo, string currency, decimal net, string documentType = "invoice") =>
        new(StringComparer.Ordinal)
        {
            ["seller_country"] = "IT",
            ["ship_to_country"] = shipTo,
            ["buyer_type"] = "B2C_PrivateConsumer",
            ["product_tax_group"] = "StandardGoods",
            ["net_amount"] = net,
            ["currency"] = currency,
            ["invoice_date"] = "2026-03-01",
            ["document_number"] = number,
            ["document_type"] = documentType,
        };

    private static async Task<List<JsonElement>> ListAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(VatRates + query);
        return [.. (await response.DataAsync()).EnumerateArray()];
    }
}

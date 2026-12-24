// <copyright file="TaxEngineDeterminationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The tax determination, dictionary and reference rates of the international tax engine, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TaxEngineDeterminationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Determine = TaxEngineTestSupport.Root + "/determine";

    private const string Rates = TaxEngineTestSupport.Root + "/exchange-rates";

    /// <summary>A Swiss service across the 2024 rate change is split pro rata with the AFC ciphers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Determine_SwissPeriodAcrossRateChange_IsSplit()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxSplit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Determine, Line("CH", "CH", "B2C_PrivateConsumer", "StandardGoods", "CHF", "2024-03-01", ("2023-07-01", "2024-06-30")));

        var data = await response.DataAsync();
        Assert.Equal("ch_estv", data.GetProperty("strategy").GetString());
        Assert.True(data.GetProperty("is_pro_rata_split").GetBoolean());
        var lines = data.GetProperty("line_items");
        Assert.Equal(2, lines.GetArrayLength());
        Assert.Equal("302", lines[0].GetProperty("estv_form_code_ch").GetString());
        Assert.Equal("303", lines[1].GetProperty("estv_form_code_ch").GetString());
        Assert.Equal(1000m, data.GetProperty("totals").GetProperty("net_amount").GetDecimal());
        Assert.Contains("split_by_service_period", data.GetProperty("flags").EnumerateArray().Select(f => f.GetString()));
        Assert.NotEmpty(data.GetProperty("decision_trace").EnumerateArray());
    }

    /// <summary>A B2B supply with a valid VIES number is not taxable with Natura N3.2 and goes to Intrastat.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Determine_IntraCommunityBusinessSupply_IsNotTaxable()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxB2b");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = Line("IT", "DE", "B2B_ValidViesOrUid", "StandardGoods", "EUR", "2026-03-01");
        body["buyer_vies_valid"] = true;

        using var response = await client.PostJsonAsync(Determine, body);

        var data = await response.DataAsync();
        Assert.Equal("it_sdi", data.GetProperty("strategy").GetString());
        Assert.Equal("IT-N3.2", data.GetProperty("vat_code").GetProperty("code").GetString());
        Assert.Equal("N3.2", data.GetProperty("sdi_natura_code_it").GetString());
        Assert.Equal(0m, data.GetProperty("totals").GetProperty("vat_amount").GetDecimal());
        Assert.Contains("intrastat", data.GetProperty("flags").EnumerateArray().Select(f => f.GetString()));
    }

    /// <summary>A distance sale that crosses EUR 10,000 takes the VAT of the destination.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Determine_SaleCrossingTheOssThreshold_TakesDestinationVat()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxOss");
        _ = await factory.AddTaxTransactionAsync(world.Tenant, "T-1", new DateOnly(2026, 1, 10), 9500m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Determine, Line("IT", "DE", "B2C_PrivateConsumer", "StandardGoods", "EUR", "2026-03-01"));

        var data = await response.DataAsync();
        Assert.Equal("oss_union", data.GetProperty("matched_rule").GetProperty("regime").GetString());
        Assert.Equal("DE", data.GetProperty("destination_country").GetString());
        Assert.Equal(190m, data.GetProperty("totals").GetProperty("vat_amount").GetDecimal());
        Assert.Equal(10_500m, data.GetProperty("thresholds").GetProperty("eu_b2c_volume_eur").GetDecimal());
    }

    /// <summary>Invalid facts are refused and a date without a rate is a 422.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Determine_InvalidLine_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var line = Line("IT", "IT", "B2C_PrivateConsumer", "StandardGoods", "EUR", "2000-01-01");

        using var empty = await client.PostJsonAsync(Determine, new { buyer_type = "nobody", net_amount = -1 });
        using var noRate = await client.PostJsonAsync(Determine, line);
        using var unauthenticated = await anonymous.PostJsonAsync(Determine, line);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await empty.Content.ReadAsStringAsync();
        Assert.Contains("seller_country", errors, StringComparison.Ordinal);
        Assert.Contains("net_amount", errors, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRate.StatusCode);
        Assert.Contains("tax_engine_no_rate_for_date", await noRate.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    /// <summary>The dictionary carries the texts and catalogues of the module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dictionary_ReturnsTextsAndCatalogues()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxDictionary");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(TaxEngineTestSupport.Root + "/dictionary");

        var data = await response.DataAsync();
        Assert.True(data.GetProperty("texts").TryGetProperty("TAXENG.COL.vat", out _));
        Assert.Equal(27, data.GetProperty("eu_members").GetArrayLength());
        Assert.Equal(21, data.GetProperty("catalogs").GetProperty("natura_codes").GetArrayLength());
    }

    /// <summary>Rates are stored, updated by day and currency, and used by the threshold count.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ExchangeRates_AreStoredAndUsed()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxRates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostJsonAsync(Rates, new { rates = new[] { new { rate_date = "2026-03-01", currency = "usd", rate_per_eur = 2m } } });
        using var again = await client.PostJsonAsync(Rates, new { rates = new[] { new { rate_date = "2026-03-01", currency = "USD", rate_per_eur = 1.25m } } });
        using var bad = await client.PostJsonAsync(Rates, new { rates = new[] { new { rate_date = "x", currency = "US", rate_per_eur = 0m } } });
        using var none = await client.PostJsonAsync(Rates, new { rates = Array.Empty<object>() });
        using var determined = await client.PostJsonAsync(Determine, Line("IT", "FR", "B2C_PrivateConsumer", "StandardGoods", "USD", "2026-03-03"));

        Assert.Equal(1, (await first.DataAsync(HttpStatusCode.Created)).GetProperty("stored").GetInt32());
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.Equal(800m, (await determined.DataAsync()).GetProperty("thresholds").GetProperty("eu_b2c_volume_eur").GetDecimal());
    }

    private static Dictionary<string, object?> Line(string seller, string shipTo, string buyer, string group, string currency, string date, (string From, string To)? period = null) => new()
    {
        ["seller_country"] = seller,
        ["ship_to_country"] = shipTo,
        ["buyer_type"] = buyer,
        ["product_tax_group"] = group,
        ["net_amount"] = 1000,
        ["currency"] = currency,
        ["invoice_date"] = date,
        ["service_period_start_date"] = period?.From,
        ["service_period_end_date"] = period?.To,
    };
}

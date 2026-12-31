// <copyright file="MultiCountryTaxEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The nine routes of the multi-country tax engine, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class MultiCountryTaxEngineTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = TaxEngineTestSupport.Root;

    /// <summary>Each case of the resolution gives its regime, country and rate.</summary>
    /// <param name="seller">The seller country.</param>
    /// <param name="buyer">The buyer country.</param>
    /// <param name="type">The buyer type.</param>
    /// <param name="number">The VAT number of the buyer.</param>
    /// <param name="extra">The yearly sales or registration that matters.</param>
    /// <param name="regime">The expected regime.</param>
    /// <param name="rate">The expected rate.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("IT", "IT", "PA", null, null, "SPLIT_PAYMENT", 22)]
    [InlineData("IT", "IT", "B2C", null, null, "DOMESTIC", 22)]
    [InlineData("IT", "DE", "B2B", "DE123456789", null, "INTRA_EU_B2B_RC", 0)]
    [InlineData("IT", "DE", "B2B", "bad", null, "DOMESTIC", 22)]
    [InlineData("IT", "DE", "B2C", null, null, "DOMESTIC", 22)]
    [InlineData("IT", "DE", "B2C", null, "oss", "OSS", 19)]
    [InlineData("IT", "US", "B2C", null, null, "EXPORT_EXEMPT", 0)]
    [InlineData("IT", "CH", "B2C", null, null, "DOMESTIC", 22)]
    [InlineData("IT", "CH", "B2C", null, "mail", "CH_MAIL_ORDER", 8.1)]
    [InlineData("US", "DE", "B2C", null, "ioss", "IOSS", 19)]
    public async Task Resolve_Supply_GivesRegimeAndRate(string seller, string buyer, string type, string? number, string? extra, string regime, double rate)
    {
        var world = await factory.SeedInvoicingWorldAsync("McResolve");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = Supply(seller, buyer, type, 100m);
        body["buyer_vat_number"] = number;
        body["oss_registered"] = string.Equals(extra, "oss", StringComparison.Ordinal);
        body["ioss_registered"] = string.Equals(extra, "ioss", StringComparison.Ordinal);
        body["ch_mail_order_sales_ytd_chf"] = string.Equals(extra, "mail", StringComparison.Ordinal) ? 100_000 : 0;

        using var response = await client.PostJsonAsync(Root + "/resolve", body);

        var data = await response.DataAsync();
        Assert.Equal(regime, data.GetProperty("regime").GetString());
        // An attribute argument cannot be a decimal, and the conversion of a double keeps its binary error
        var percentage = Math.Round((decimal)rate, 2, MidpointRounding.AwayFromZero);
        Assert.Equal(percentage, data.GetProperty("rate_percentage").GetDecimal());
        Assert.Equal(100m + percentage, data.GetProperty("gross_amount").GetDecimal());
    }

    /// <summary>A company rate and rule are stored, win over the shared ones and are listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_CompanyRateAndRule_ApplyToTheResolution()
    {
        var world = await factory.SeedInvoicingWorldAsync("McStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var jurisdictions = await client.GetAsync(new Uri(Root + "/jurisdictions?per_page=100", UriKind.Relative));
        var italy = (await jurisdictions.DataAsync()).EnumerateArray().Single(j => string.Equals(j.GetProperty("country_code").GetString(), "IT", StringComparison.Ordinal));
        Assert.NotEmpty(italy.GetProperty("rate_versions").EnumerateArray());

        using var rate = await client.PostJsonAsync(Root + "/rate-versions", new
        {
            jurisdiction_id = italy.GetProperty("id").GetString(),
            rate_type = "standard",
            rate_percentage = 15,
            uncl5305_category_code = "S",
            valid_from = "2020-01-01",
            description_key = "TAX_ENGINE.RATE.IT_STANDARD_22",
        });
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);
        using var rule = await client.PostJsonAsync(Root + "/rules-matrix", Rule());
        Assert.Equal(HttpStatusCode.Created, rule.StatusCode);

        using var rules = await client.GetAsync(new Uri(Root + "/rules-matrix?per_page=100", UriKind.Relative));
        Assert.Contains("MY_RULE", (await rules.DataAsync()).EnumerateArray().Select(r => r.GetProperty("rule_code").GetString()));
        using var resolved = await client.PostJsonAsync(Root + "/resolve", Supply("IT", "IT", "B2C", 100m));
        var data = await resolved.DataAsync();
        Assert.Equal("CUSTOM", data.GetProperty("regime").GetString());
        Assert.Equal(15m, data.GetProperty("rate_percentage").GetDecimal());
    }

    /// <summary>A second check of the same number comes from the cache and invents no trader data.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ValidateVat_SecondCall_IsCached()
    {
        var world = await factory.SeedInvoicingWorldAsync("McVat");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { country_code = "ch", vat_number = "CHE-123.456.789 MWST" };

        using var first = await client.PostJsonAsync(Root + "/validate-vat", body);
        using var second = await client.PostJsonAsync(Root + "/validate-vat", body);

        var fresh = await first.DataAsync();
        Assert.True(fresh.GetProperty("is_valid").GetBoolean());
        Assert.Equal("UID_CH", fresh.GetProperty("registry_type").GetString());
        Assert.Equal("FORMAT_FALLBACK", fresh.GetProperty("source").GetString());
        Assert.Equal(JsonValueKind.Null, fresh.GetProperty("trader_name").ValueKind);
        Assert.Equal("CACHE", (await second.DataAsync()).GetProperty("source").GetString());
    }

    /// <summary>The UBL document, the recorded submission and the summary agree.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PeppolAndViDa_RecordedSubmission_IsSummarised()
    {
        var world = await factory.SeedInvoicingWorldAsync("McDrr");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = Supply("IT", "DE", "B2C", 200m);
        body["oss_registered"] = true;
        body["invoice_number"] = "INV-<1>";

        using var xml = await client.PostJsonAsync(Root + "/peppol-xml", body);
        using var stored = await client.PostJsonAsync(Root + "/vida-drr", body);
        using var summary = await client.GetAsync(new Uri(Root + "/periodic-summary", UriKind.Relative));

        Assert.Contains("INV-&lt;1&gt;", (await xml.DataAsync()).GetProperty("xml").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        var submission = await stored.DataAsync();
        Assert.Equal("SUBMITTED", submission.GetProperty("status").GetString());
        Assert.Equal("ViDA-DRR-2028-1.0", submission.GetProperty("drr_payload").GetProperty("schema_version").GetString());
        var data = await summary.DataAsync();
        Assert.Equal(38m, data.GetProperty("totals").GetProperty("tax_amount").GetDecimal());
        Assert.Equal("DE", data.GetProperty("oss_country_breakdown")[0].GetProperty("country_code").GetString());
    }

    /// <summary>Invalid bodies are a 422, and readers cannot write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_InvalidOrForbidden_AreRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("McDenied");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var badRate = new { jurisdiction_id = Guid.NewGuid(), rate_percentage = 200, valid_from = "2026-01-02", valid_to = "2026-01-01" };

        foreach (var route in new[] { "/resolve", "/peppol-xml", "/vida-drr", "/validate-vat", "/rules-matrix" })
        {
            using var invalid = await client.PostJsonAsync(Root + route, new { net_amount = "x" });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        }

        using var rate = await client.PostJsonAsync(Root + "/rate-versions", badRate);
        using var readOnly = await reader.PostJsonAsync(Root + "/rules-matrix", Rule());
        using var forbidden = await denied.GetAsync(new Uri(Root + "/jurisdictions", UriKind.Relative));
        using var unknown = await anonymous.GetAsync(new Uri(Root + "/periodic-summary", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
    }

    private static Dictionary<string, object?> Supply(string seller, string buyer, string type, decimal net) => new(StringComparer.Ordinal)
    {
        ["seller_country"] = seller,
        ["buyer_country"] = buyer,
        ["buyer_type"] = type,
        ["product_category"] = "GOODS",
        ["supply_date"] = "2026-06-15",
        ["net_amount"] = net,
    };

    private static object Rule() => new
    {
        rule_code = "MY_RULE",
        seller_country = "IT",
        buyer_country = "IT",
        buyer_type = "B2C",
        vat_validation_status = "ANY",
        product_category = "ANY",
        regime = "CUSTOM",
        rate_type = "standard",
        uncl5305_category_code = "S",
        priority = 1,
        valid_from = "2020-01-01",
    };
}

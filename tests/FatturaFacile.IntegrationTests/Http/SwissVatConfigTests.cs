// <copyright file="SwissVatConfigTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SwissVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissVatConfigTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly object Required = new { accounting_method = "effective", consideration_basis = "agreed", reporting_frequency = "quarterly" };

    [Fact]
    public async Task Show_WithoutASavedConfiguration_ReturnsTheDefaults()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvcDefaults");

        var data = await world.Client.ReadDataAsync(ConfigRoot);

        Assert.Equal(JsonValueKind.Null, data.GetProperty("id").ValueKind);
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(("effective", "agreed", "quarterly", "chf_005", true, "10000.00", "CHF"), (data.GetProperty("accounting_method").GetString(), data.GetProperty("consideration_basis").GetString(), data.GetProperty("reporting_frequency").GetString(), data.GetProperty("rounding_mode").GetString(), data.GetProperty("auto_detect_bezugsteuer").GetBoolean(), data.GetProperty("bezugsteuer_threshold_chf").GetString(), data.GetProperty("default_currency").GetString()));
        Assert.Equal(0, data.GetProperty("gl_accounts").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("sss_rate_primary").ValueKind);
    }

    [Fact]
    public async Task Update_CreatesTheConfigurationAndShowReturnsIt()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvcCreate");

        using var response = await world.Client.PutAsJsonAsync(ConfigRoot, new
        {
            uid_mwst = "CHE-123.456.789 MWST",
            accounting_method = "saldosteuersatz",
            consideration_basis = "received",
            reporting_frequency = "semiannual",
            sss_rate_primary = 6.2,
            sss_sector_primary = "it_consulting",
            rounding_mode = "standard_001",
            auto_detect_bezugsteuer = false,
            bezugsteuer_threshold_chf = 500,
            default_currency = "eur",
            canton = "ZH",
            gl_accounts = new { input_vat = "1170" },
        });
        var json = await response.ReadJsonAsync();
        var shown = await world.Client.ReadDataAsync(ConfigRoot);

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Swiss VAT configuration saved successfully", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("id").ValueKind);
        Assert.Equal(("CHE-123.456.789 MWST", "saldosteuersatz", "received", "semiannual", "6.20", "it_consulting", "standard_001", false, "500.00", "EUR", "ZH"), (data.GetProperty("uid_mwst").GetString(), data.GetProperty("accounting_method").GetString(), data.GetProperty("consideration_basis").GetString(), data.GetProperty("reporting_frequency").GetString(), data.GetProperty("sss_rate_primary").GetString(), data.GetProperty("sss_sector_primary").GetString(), data.GetProperty("rounding_mode").GetString(), data.GetProperty("auto_detect_bezugsteuer").GetBoolean(), data.GetProperty("bezugsteuer_threshold_chf").GetString(), data.GetProperty("default_currency").GetString(), data.GetProperty("canton").GetString()));
        Assert.Equal("1170", data.GetProperty("gl_accounts").GetProperty("input_vat").GetString());
        Assert.Equal(data.GetProperty("id").GetString(), shown.GetProperty("id").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("updated_at").ValueKind);
    }

    [Fact]
    public async Task Update_KeepsWhatIsNotSentAndANullClearsOrResets()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvcUpdate");
        using var first = await world.Client.PutAsJsonAsync(ConfigRoot, new { accounting_method = "saldosteuersatz", consideration_basis = "received", reporting_frequency = "monthly", canton = "ZH", sss_rate_primary = 6.2, rounding_mode = "standard_001", gl_accounts = new[] { "a" } });
        var id = (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var partial = await world.Client.PutAsJsonAsync(ConfigRoot, new { accounting_method = "effective", consideration_basis = "agreed", reporting_frequency = "quarterly", uid_mwst = "CHE-1" });
        var kept = (await partial.ReadJsonAsync()).GetProperty("data");
        using var cleared = await world.Client.PutAsJsonAsync(ConfigRoot, new { accounting_method = "effective", consideration_basis = "agreed", reporting_frequency = "quarterly", canton = (string?)null, sss_rate_primary = (decimal?)null, rounding_mode = (string?)null, gl_accounts = (object?)null });
        var reset = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(id, kept.GetProperty("id").GetString());
        Assert.Equal(("ZH", "6.20", "standard_001", "CHE-1"), (kept.GetProperty("canton").GetString(), kept.GetProperty("sss_rate_primary").GetString(), kept.GetProperty("rounding_mode").GetString(), kept.GetProperty("uid_mwst").GetString()));
        Assert.Equal(JsonValueKind.Null, reset.GetProperty("canton").ValueKind);
        Assert.Equal(JsonValueKind.Null, reset.GetProperty("sss_rate_primary").ValueKind);
        Assert.Equal("chf_005", reset.GetProperty("rounding_mode").GetString());
        Assert.Equal(0, reset.GetProperty("gl_accounts").GetArrayLength());
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvcInvalid");

        using var empty = await world.Client.PutAsJsonAsync(ConfigRoot, new { });
        using var values = await world.Client.PutAsJsonAsync(ConfigRoot, new { accounting_method = "x", consideration_basis = "x", reporting_frequency = "x", rounding_mode = "x", sss_rate_primary = 0.05, sss_rate_secondary = 11, uid_mwst = new string('u', 33), default_currency = "EU", canton = "ZURICH", bezugsteuer_threshold_chf = -1 });
        using var types = await world.Client.PutAsJsonAsync(ConfigRoot, new { accounting_method = 1, consideration_basis = "agreed", reporting_frequency = "monthly", sss_rate_primary = "x", auto_detect_bezugsteuer = "x", gl_accounts = "x" });

        Assert.All(new[] { empty, values, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["accounting_method", "consideration_basis", "reporting_frequency"], await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        Assert.Equal(["accounting_method", "bezugsteuer_threshold_chf", "canton", "consideration_basis", "default_currency", "reporting_frequency", "rounding_mode", "sss_rate_primary", "sss_rate_secondary", "uid_mwst"], await UsTaxTestSupport.UsTaxErrorKeysAsync(values));
        Assert.Equal(["accounting_method", "auto_detect_bezugsteuer", "gl_accounts", "sss_rate_primary"], await UsTaxTestSupport.UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Configuration_OfAnotherTenantIsInvisible()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvcIsolation");
        using var other = await factory.SeedSwissVatWorldAsync("SvcIsolationOther");
        using var theirs = await other.Client.PutAsJsonAsync(ConfigRoot, new { accounting_method = "saldosteuersatz", consideration_basis = "received", reporting_frequency = "monthly", canton = "GE" });

        var own = await world.Client.ReadDataAsync(ConfigRoot);

        Assert.Equal(HttpStatusCode.OK, theirs.StatusCode);
        Assert.Equal(JsonValueKind.Null, own.GetProperty("id").ValueKind);
        Assert.Equal(("effective", JsonValueKind.Null), (own.GetProperty("accounting_method").GetString(), own.GetProperty("canton").ValueKind));
    }

    [Fact]
    public async Task Update_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvcIdem");
        var key = "svc-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PutIdempotentJsonAsync(ConfigRoot, Required, key);
        using var replay = await world.Client.PutIdempotentJsonAsync(ConfigRoot, Required, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }
}

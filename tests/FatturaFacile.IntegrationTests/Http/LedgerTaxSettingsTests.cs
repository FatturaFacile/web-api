// <copyright file="LedgerTaxSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerTaxSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Show_ReturnsTheDefaultsOfATenantThatNeverSavedThem()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(TaxSettingsRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("effective", true), (data.GetProperty("regime").GetString(), data.GetProperty("carry_over_below_minimum").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("periodicity").ValueKind);
        Assert.Equal(0, data.GetProperty("output_vat_account_ids").GetArrayLength());
        Assert.Equal(0, data.GetProperty("input_vat_account_ids").GetArrayLength());
        Assert.False(string.IsNullOrEmpty(data.GetProperty("mwst_basis").GetString()));
    }

    [Fact]
    public async Task Update_SavesEveryFieldAndShowReturnsThem()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxSave");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var output = await http.CreateAccountAsync("2200", type: "liability");
        var input = await http.CreateAccountAsync("1170", type: "asset");
        var settlement = await http.CreateAccountAsync("2201", type: "liability");

        using var response = await http.PutAsJsonAsync(TaxSettingsRoot, new
        {
            periodicity = "quarterly",
            regime = "flat_tax_rate",
            sss_rate_1 = 6.5,
            sss_rate_2 = 7,
            flat_tax_rates = new[] { 1.5, 2 },
            flat_rate_adjustment_account_id = settlement.Id(),
            acquisition_tax_account_id = settlement.Id(),
            output_vat_account_ids = new[] { output.Id() },
            input_vat_account_ids = new[] { input.Id() },
            settlement_account_id = settlement.Id(),
            interest_expense_account_id = settlement.Id(),
            declarant_tax_code = "ABC123",
            declarant_role_code = "1",
            carry_over_below_minimum = false,
            mwst_basis = "received",
            lipe_prorata_percent = 55.5,
            lipe_advance_amount = 100,
        });
        using var show = await http.GetAtAsync(TaxSettingsRoot);
        var data = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("quarterly", "flat_tax_rate", "received", false), (data.GetProperty("periodicity").GetString(), data.GetProperty("regime").GetString(), data.GetProperty("mwst_basis").GetString(), data.GetProperty("carry_over_below_minimum").GetBoolean()));
        Assert.Equal(("6.50", "7.00", "55.50", "100.00"), (data.GetProperty("sss_rate_1").GetString(), data.GetProperty("sss_rate_2").GetString(), data.GetProperty("lipe_prorata_percent").GetString(), data.GetProperty("lipe_advance_amount").GetString()));
        Assert.Equal([output.Id()], data.GetProperty("output_vat_account_ids").EnumerateArray().Select(v => v.GetString()));
        Assert.Equal([input.Id()], data.GetProperty("input_vat_account_ids").EnumerateArray().Select(v => v.GetString()));
        Assert.Equal(settlement.Id(), data.GetProperty("settlement_account_id").GetString());
        Assert.Equal(("ABC123", "1"), (data.GetProperty("declarant_tax_code").GetString(), data.GetProperty("declarant_role_code").GetString()));
        Assert.Equal(JsonValueKind.Array, data.GetProperty("flat_tax_rates").ValueKind);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatAreSentAndClearsNullableOnes()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxPartial");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PutAsJsonAsync(TaxSettingsRoot, new { periodicity = "monthly", declarant_tax_code = "ABC", flat_tax_rates = new { a = 1 }, sss_rate_1 = 5 });

        using var partial = await http.PutAsJsonAsync(TaxSettingsRoot, new { regime = "net_tax_rate" });
        using var cleared = await http.PutAsJsonAsync(TaxSettingsRoot, new { periodicity = (string?)null, declarant_tax_code = (string?)null, flat_tax_rates = (object?)null, sss_rate_1 = (decimal?)null, output_vat_account_ids = (string[]?)null });
        var afterPartial = (await partial.ReadJsonAsync()).GetProperty("data");
        var afterClear = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(("monthly", "net_tax_rate", "ABC"), (afterPartial.GetProperty("periodicity").GetString(), afterPartial.GetProperty("regime").GetString(), afterPartial.GetProperty("declarant_tax_code").GetString()));
        Assert.Equal(JsonValueKind.Object, afterPartial.GetProperty("flat_tax_rates").ValueKind);
        Assert.Equal(JsonValueKind.Null, afterClear.GetProperty("periodicity").ValueKind);
        Assert.Equal(JsonValueKind.Null, afterClear.GetProperty("declarant_tax_code").ValueKind);
        Assert.Equal(JsonValueKind.Null, afterClear.GetProperty("sss_rate_1").ValueKind);
        Assert.Equal("net_tax_rate", afterClear.GetProperty("regime").GetString());
    }

    [Fact]
    public async Task Update_ANullRegimeResetsTheDefault()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxReset");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PutAsJsonAsync(TaxSettingsRoot, new { regime = "flat_tax_rate", carry_over_below_minimum = false });

        // The flag is a boolean: it is changed, not cleared
        using var nullFlag = await http.PutAsJsonAsync(TaxSettingsRoot, new { carry_over_below_minimum = (bool?)null });
        using var response = await http.PutAsJsonAsync(TaxSettingsRoot, new { regime = (string?)null, mwst_basis = (string?)null, carry_over_below_minimum = true, lipe_prorata_percent = (decimal?)null, lipe_advance_amount = (decimal?)null });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullFlag.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("effective", data.GetProperty("regime").GetString());
        Assert.True(data.GetProperty("carry_over_below_minimum").GetBoolean());
    }

    [Fact]
    public async Task Update_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var liability = await http.CreateAccountAsync("2200", type: "liability");
        var asset = await http.CreateAccountAsync("1170", type: "asset");

        using var choices = await http.PutAsJsonAsync(TaxSettingsRoot, new { periodicity = "yearly", regime = "other", mwst_basis = "other" });
        using var ranges = await http.PutAsJsonAsync(TaxSettingsRoot, new { sss_rate_1 = -1, sss_rate_2 = 21, lipe_prorata_percent = 101, lipe_advance_amount = -5 });
        using var codes = await http.PutAsJsonAsync(TaxSettingsRoot, new { declarant_tax_code = "bad code!", declarant_role_code = new string('1', 40) });
        using var longCode = await http.PutAsJsonAsync(TaxSettingsRoot, new { declarant_tax_code = new string('A', 40) });
        using var rates = await http.PutAsJsonAsync(TaxSettingsRoot, new { flat_tax_rates = new { good = 1, bad = "x", high = 99 } });
        using var listRates = await http.PutAsJsonAsync(TaxSettingsRoot, new { flat_tax_rates = new object[] { 1, "y", 50 } });
        using var accounts = await http.PutAsJsonAsync(TaxSettingsRoot, new { settlement_account_id = Guid.NewGuid(), flat_rate_adjustment_account_id = Guid.NewGuid(), acquisition_tax_account_id = Guid.NewGuid(), interest_expense_account_id = Guid.NewGuid() });
        using var lists = await http.PutAsJsonAsync(TaxSettingsRoot, new { output_vat_account_ids = new[] { asset.Id(), Guid.NewGuid().ToString() }, input_vat_account_ids = new[] { liability.Id(), Guid.NewGuid().ToString() } });
        using var wrongTypes = await http.PutAsJsonAsync(TaxSettingsRoot, new { periodicity = 1, sss_rate_1 = "x", flat_tax_rates = 5, settlement_account_id = "no", output_vat_account_ids = "no", carry_over_below_minimum = "x", lipe_advance_amount = "y" });
        using var nullBool = await http.PutAsJsonAsync(TaxSettingsRoot, new { carry_over_below_minimum = "maybe" });

        Assert.All(new[] { choices, ranges, codes, longCode, rates, listRates, accounts, lists, wrongTypes, nullBool }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["mwst_basis", "periodicity", "regime"], await ErrorKeysAsync(choices));
        Assert.Equal(["lipe_advance_amount", "lipe_prorata_percent", "sss_rate_1", "sss_rate_2"], await ErrorKeysAsync(ranges));
        Assert.Equal(["declarant_role_code", "declarant_tax_code"], await ErrorKeysAsync(codes));
        Assert.Equal(["declarant_tax_code"], await ErrorKeysAsync(longCode));
        Assert.Equal(["flat_tax_rates.bad", "flat_tax_rates.high"], await ErrorKeysAsync(rates));
        Assert.Equal(["flat_tax_rates.1", "flat_tax_rates.2"], await ErrorKeysAsync(listRates));
        Assert.Equal(["acquisition_tax_account_id", "flat_rate_adjustment_account_id", "interest_expense_account_id", "settlement_account_id"], await ErrorKeysAsync(accounts));
        // Any account of the company may be picked: only the unknown ones are refused
        Assert.Equal(["input_vat_account_ids.1", "output_vat_account_ids.1"], await ErrorKeysAsync(lists));
        Assert.Contains("carry_over_below_minimum", await ErrorKeysAsync(wrongTypes));
        Assert.Contains("flat_tax_rates", await ErrorKeysAsync(wrongTypes));
        Assert.Equal(["carry_over_below_minimum"], await ErrorKeysAsync(nullBool));
    }

    [Fact]
    public async Task Update_WithAnIdempotencyKey_IsReplayed()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "tax-" + Guid.NewGuid().ToString("N");
        using var request = new HttpRequestMessage(HttpMethod.Put, TaxSettingsRoot) { Content = JsonContent.Create(new { regime = "net_tax_rate" }) };
        request.Headers.Add("Idempotency-Key", key);
        using var replayRequest = new HttpRequestMessage(HttpMethod.Put, TaxSettingsRoot) { Content = JsonContent.Create(new { regime = "net_tax_rate" }) };
        replayRequest.Headers.Add("Idempotency-Key", key);

        using var first = await http.SendAsync(request);
        using var replay = await http.SendAsync(replayRequest);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Settings_OfAnotherTenantAreInvisible()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxIsolation");
        var other = await factory.SeedLedgerWorldAsync("TaxIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await otherHttp.PutAsJsonAsync(TaxSettingsRoot, new { periodicity = "monthly", regime = "flat_tax_rate" });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(TaxSettingsRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(JsonValueKind.Null, data.GetProperty("periodicity").ValueKind);
        Assert.Equal("effective", data.GetProperty("regime").GetString());
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedLedgerWorldAsync("TaxAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousShow = await anonymous.GetAtAsync(TaxSettingsRoot);
        using var anonymousUpdate = await anonymous.PutAsJsonAsync(TaxSettingsRoot, new { });
        using var deniedShow = await denied.GetAtAsync(TaxSettingsRoot);
        using var deniedUpdate = await denied.PutAsJsonAsync(TaxSettingsRoot, new { });
        using var readerShow = await reader.GetAtAsync(TaxSettingsRoot);
        using var readerUpdate = await reader.PutAsJsonAsync(TaxSettingsRoot, new { regime = "net_tax_rate" });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousUpdate.StatusCode);
        Assert.All(new[] { deniedShow, deniedUpdate, readerShow, readerUpdate }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PutAsJsonAsync(TaxSettingsRoot, new { });

        Assert.Equal(419, (int)response.StatusCode);
    }

    private static async Task<List<string>> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
}

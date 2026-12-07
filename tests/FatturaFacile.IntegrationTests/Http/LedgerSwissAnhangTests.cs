// <copyright file="LedgerSwissAnhangTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerSwissAnhangTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Show_ShowsTheDefaultsOfAYearWithoutNotes()
    {
        var (http, year) = await SetUpAsync("SaShow");
        using var client = http;

        var data = await client.ReadDataAsync(NotesPath(year));

        Assert.Equal(JsonValueKind.Null, data.GetProperty("id").ValueKind);
        Assert.Equal((year, "up_to_10", "0.0000", "0.0000"), (data.GetProperty("fiscal_year_id").GetString(), data.GetProperty("fte_band").GetString(), data.GetProperty("pledged_assets_amount").GetString(), data.GetProperty("auditor_fees_audit").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("pension_fund_liabilities_amount").ValueKind);
        Assert.Equal(["up_to_10", "up_to_50", "up_to_250", "over_250"], data.GetProperty("available_fte_bands").EnumerateArray().Select(b => b.GetString()));
    }

    [Fact]
    public async Task Update_CreatesTheNotesAndShowReturnsThem()
    {
        var (http, year) = await SetUpAsync("SaCreate");
        using var client = http;

        using var response = await client.PutAsJsonAsync(NotesPath(year), Full());
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        var reread = await client.ReadDataAsync(NotesPath(year));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Swiss notes updated", json.GetProperty("message").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("id").ValueKind);
        Assert.Equal(data.GetProperty("id").GetString(), reread.GetProperty("id").GetString());
        Assert.Equal(("up_to_250", "Historical cost", "1000.5000", "Mortgage on the building"), (reread.GetProperty("fte_band").GetString(), reread.GetProperty("valuation_principles").GetString(), reread.GetProperty("pledged_assets_amount").GetString(), reread.GetProperty("pledged_assets_details").GetString()));
        Assert.Equal(("200.0000", "Car lease", "0.0000", "Fund"), (reread.GetProperty("leasing_commitments_amount").GetString(), reread.GetProperty("leasing_commitments_details").GetString(), reread.GetProperty("pension_fund_liabilities_amount").GetString(), reread.GetProperty("pension_fund_liabilities_details").GetString()));
        Assert.Equal(("Nothing to report", "5000.0000", "250.0000"), (reread.GetProperty("subsequent_events").GetString(), reread.GetProperty("auditor_fees_audit").GetString(), reread.GetProperty("auditor_fees_other").GetString()));
        Assert.Equal(2_000_000, reread.GetProperty("fire_insurance_values")[0].GetProperty("value").GetInt32());
        Assert.Equal("yes", reread.GetProperty("extra_disclosures").GetProperty("going_concern").GetString());
        Assert.NotEqual(JsonValueKind.Null, reread.GetProperty("updated_by").ValueKind);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatAreSentAndNullsClearThem()
    {
        var (http, year) = await SetUpAsync("SaPartial");
        using var client = http;
        using var created = await client.PutAsJsonAsync(NotesPath(year), Full());
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);

        using var partial = await client.PutAsJsonAsync(NotesPath(year), new { subsequent_events = "A fire" });
        var kept = (await partial.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(("A fire", "up_to_250", "1000.5000"), (kept.GetProperty("subsequent_events").GetString(), kept.GetProperty("fte_band").GetString(), kept.GetProperty("pledged_assets_amount").GetString()));

        using var cleared = await client.PutAsJsonAsync(NotesPath(year), new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["fte_band"] = null,
            ["pledged_assets_amount"] = null,
            ["pension_fund_liabilities_amount"] = null,
            ["subsequent_events"] = null,
            ["fire_insurance_values"] = null,
            ["extra_disclosures"] = null,
        });
        var data = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(("up_to_10", "0.0000"), (data.GetProperty("fte_band").GetString(), data.GetProperty("pledged_assets_amount").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("pension_fund_liabilities_amount").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("subsequent_events").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("fire_insurance_values").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("extra_disclosures").ValueKind);
        Assert.Equal("Mortgage on the building", data.GetProperty("pledged_assets_details").GetString());
    }

    [Fact]
    public async Task Update_RejectsInvalidFieldsWith422()
    {
        var (http, year) = await SetUpAsync("SaInvalid");
        using var client = http;

        using var rules = await client.PutAsJsonAsync(NotesPath(year), new
        {
            fte_band = "huge",
            pledged_assets_amount = -1,
            leasing_commitments_amount = -1,
            pension_fund_liabilities_amount = -1,
            auditor_fees_audit = -1,
            auditor_fees_other = -1,
            pledged_assets_details = new string('a', 5001),
            leasing_commitments_details = new string('a', 5001),
            pension_fund_liabilities_details = new string('a', 5001),
            subsequent_events = new string('a', 10001),
            valuation_principles = new string('a', 20001),
        });
        using var types = await client.PutAsJsonAsync(NotesPath(year), new { fte_band = 5, pledged_assets_amount = "lots", fire_insurance_values = "x", extra_disclosures = 3 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        Assert.Equal(
            [
                "auditor_fees_audit",
                "auditor_fees_other",
                "fte_band",
                "leasing_commitments_amount",
                "leasing_commitments_details",
                "pension_fund_liabilities_amount",
                "pension_fund_liabilities_details",
                "pledged_assets_amount",
                "pledged_assets_details",
                "subsequent_events",
                "valuation_principles",
            ],
            await ErrorKeysAsync(rules));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(["extra_disclosures", "fire_insurance_values", "fte_band", "pledged_assets_amount"], await ErrorKeysAsync(types));
        Assert.Equal(JsonValueKind.Null, (await client.ReadDataAsync(NotesPath(year))).GetProperty("id").ValueKind);
    }

    [Fact]
    public async Task Notes_AnswerAnUnknownYearWith404()
    {
        var (http, _) = await SetUpAsync("SaMissing");
        using var client = http;
        var unknown = NotesPath(Guid.NewGuid().ToString("D"));

        using var show = await client.GetAtAsync(unknown);
        using var update = await client.PutAsJsonAsync(unknown, new { fte_band = "up_to_50" });

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
    }

    [Fact]
    public async Task Notes_AreIsolatedBetweenTenants()
    {
        var (http, year) = await SetUpAsync("SaIsolation");
        using var client = http;
        using var saved = await client.PutAsJsonAsync(NotesPath(year), Full());
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var (otherHttp, otherYear) = await SetUpAsync("SaIsolationOther");
        using var other = otherHttp;

        using var foreignShow = await other.GetAtAsync(NotesPath(year));
        using var foreignUpdate = await other.PutAsJsonAsync(NotesPath(year), new { fte_band = "over_250" });
        var theirs = await other.ReadDataAsync(NotesPath(otherYear));
        var mine = await client.ReadDataAsync(NotesPath(year));

        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(JsonValueKind.Null, theirs.GetProperty("id").ValueKind);
        Assert.Equal("up_to_250", mine.GetProperty("fte_band").GetString());
    }

    [Fact]
    public async Task Update_WithAnIdempotencyKey_SavesOnlyOnce()
    {
        var (http, year) = await SetUpAsync("SaIdem");
        using var client = http;
        var key = "sa-" + Guid.NewGuid().ToString("N");

        using var first = await PutIdempotentAsync(client, NotesPath(year), new { fte_band = "up_to_50" }, key);
        using var replay = await PutIdempotentAsync(client, NotesPath(year), new { fte_band = "up_to_50" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString(), (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("SaAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = (await owner.CreateFiscalYearAsync(2026)).Id();
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousRead = await anonymous.GetAtAsync(NotesPath(year));
        using var deniedRead = await denied.GetAtAsync(NotesPath(year));
        using var readerRead = await reader.GetAtAsync(NotesPath(year));
        using var anonymousWrite = await anonymous.PutAsJsonAsync(NotesPath(year), new { });
        using var deniedWrite = await denied.PutAsJsonAsync(NotesPath(year), new { });
        using var readerWrite = await reader.PutAsJsonAsync(NotesPath(year), new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var put = await client.PutAsJsonAsync(NotesPath(Guid.CreateVersion7().ToString("D")), new { });

        Assert.Equal(419, (int)put.StatusCode);
    }

    private static string NotesPath(string year) => $"{FinancialStatementsRoot}/swiss-anhang/{year}";

    private static object Full() => new
    {
        fte_band = "up_to_250",
        valuation_principles = "Historical cost",
        pledged_assets_amount = 1000.5,
        pledged_assets_details = "Mortgage on the building",
        leasing_commitments_amount = 200,
        leasing_commitments_details = "Car lease",
        pension_fund_liabilities_amount = 0,
        pension_fund_liabilities_details = "Fund",
        fire_insurance_values = new[] { new { asset = "Building", value = 2_000_000 } },
        subsequent_events = "Nothing to report",
        auditor_fees_audit = 5000,
        auditor_fees_other = 250,
        extra_disclosures = new { going_concern = "yes" },
    };

    private static Task<HttpResponseMessage> PutIdempotentAsync(HttpClient client, string path, object body, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private async Task<(HttpClient Client, string Year)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, (await http.CreateFiscalYearAsync(2026)).Id());
    }
}

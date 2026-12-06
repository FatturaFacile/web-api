// <copyright file="LedgerFxRevaluationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerFxRevaluationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_WithoutOpenItems_RecordsNothingAndAnswers201()
    {
        var (client, _) = await SetUpAsync("FxStore");
        using var http = client;

        using var response = await http.PostAsJsonAsync(FxRevaluationsRoot, new { revaluation_date = "2026-03-31", currency = "USD" });
        var json = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Open items revalued", json.GetProperty("message").GetString());
        Assert.Equal(0, json.GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (client, _) = await SetUpAsync("FxInvalid");
        using var http = client;

        using var empty = await http.PostAsJsonAsync(FxRevaluationsRoot, new { });
        using var currency = await http.PostAsJsonAsync(FxRevaluationsRoot, new { revaluation_date = "2026-03-31", currency = "US1" });
        using var types = await http.PostAsJsonAsync(FxRevaluationsRoot, new { revaluation_date = "tomorrow", currency = 5 });

        Assert.All(new[] { empty, currency, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Contains("revaluation_date", await ErrorKeysAsync(empty));
        Assert.Contains("currency", await ErrorKeysAsync(currency));
        Assert.Equal(["currency", "revaluation_date"], await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_AnswersTheReplay()
    {
        var (client, _) = await SetUpAsync("FxIdem");
        using var http = client;
        var key = "fx-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(FxRevaluationsRoot, new { revaluation_date = "2026-03-31" }, key);
        using var replay = await http.PostIdempotentAsync(FxRevaluationsRoot, new { revaluation_date = "2026-03-31" }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Index_ListsFiltersAndPages()
    {
        var (client, _) = await SetUpAsync("FxList");
        using var http = client;

        var all = await http.ReadDataAsync(FxRevaluationsRoot);
        var byDate = await http.ReadDataAsync(FxRevaluationsRoot + "?revaluation_date=2026-03-31");
        using var page = await http.GetAtAsync(FxRevaluationsRoot + "?per_page=5&page=1");
        using var values = await http.GetAtAsync(FxRevaluationsRoot + "?grid_values=currency");
        using var badDate = await http.GetAtAsync(FxRevaluationsRoot + "?revaluation_date=soon");

        Assert.Equal(0, all.GetArrayLength());
        Assert.Equal(0, byDate.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("FxAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousRead = await anonymous.GetAtAsync(FxRevaluationsRoot);
        using var deniedRead = await denied.GetAtAsync(FxRevaluationsRoot);
        using var readerRead = await reader.GetAtAsync(FxRevaluationsRoot);
        using var anonymousWrite = await anonymous.PostAsJsonAsync(FxRevaluationsRoot, new { });
        using var deniedWrite = await denied.PostAsJsonAsync(FxRevaluationsRoot, new { });
        using var readerWrite = await reader.PostAsJsonAsync(FxRevaluationsRoot, new { });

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

        using var response = await client.PostAsJsonAsync(FxRevaluationsRoot, new { });

        Assert.Equal(419, (int)response.StatusCode);
    }

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private async Task<(HttpClient Client, LedgerJournalsTests.JournalAccounts Accounts)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerJournalsTests.SeedAsync(http));
    }
}

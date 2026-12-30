// <copyright file="LedgerFxRevaluationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerFxRevaluationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_WithoutOpenItems_IsRefused()
    {
        var (client, _) = await SetUpAsync("FxStore");
        using var http = client;

        using var response = await http.PostAsJsonAsync(FxRevaluationsRoot, new { revaluation_date = "2026-03-31", currency = "USD" });
        var json = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("No open receivable or payable in a foreign currency", json.GetRawText(), StringComparison.Ordinal);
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
        var world = await factory.SeedLedgerWorldAsync("FxIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        await OpenUsdReceivableAsync(http, world.Tenant, accounts);
        var key = "fx-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(FxRevaluationsRoot, new { revaluation_date = "2026-03-31" }, key);
        using var replay = await http.PostIdempotentAsync(FxRevaluationsRoot, new { revaluation_date = "2026-03-31" }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, (await first.ReadJsonAsync()).GetProperty("data").GetArrayLength());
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

    /// <summary>
    /// Posts a sale in dollars at parity with a closing rate that leaves its value unchanged: nothing to book, one row to record.
    /// </summary>
    /// <param name="client">The signed-in client.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="accounts">The accounts of the journal.</param>
    /// <returns>A task that ends when the journal is posted and the rate seeded.</returns>
    private async Task OpenUsdReceivableAsync(HttpClient client, Guid tenant, LedgerJournalsTests.JournalAccounts accounts)
    {
        var customer = await factory.AddContactAsync(tenant, "Dollar customer");
        var body = LedgerJournalsTests.Body(accounts, "2026-03-10");
        body["status"] = "posted";
        body["lines"] = new object[]
        {
            new { account_id = accounts.Debit, debit_amount = 100, partner_type = "customer", partner_id = customer },
            new { account_id = accounts.Credit, credit_amount = 100 },
        };
        using var posted = await client.PostAsJsonAsync(JournalsRoot, body);
        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);

        // A manual journal is booked in the accounting currency only: the open item is turned into a dollar one, at parity.
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.Set<CustomerSubledgerItem>().IgnoreQueryFilters().SingleAsync(i => i.CustomerId == customer);
            item.UseCurrency("USD");
            return await ctx.SaveChangesAsync();
        });
        await factory.ClearExchangeRatesAsync(tenant);
        await factory.SeedExchangeRateAsync(tenant, "CHF", "USD", new DateOnly(2026, 3, 31), 1m);
    }

    private async Task<(HttpClient Client, LedgerJournalsTests.JournalAccounts Accounts)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerJournalsTests.SeedAsync(http));
    }
}

// <copyright file="LedgerLetteringsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerLetteringsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_LettersLinesThatCancelOut()
    {
        var (client, accounts) = await SetUpAsync("LtStore");
        using var http = client;
        var lines = await CancellingLinesAsync(http, accounts);

        using var response = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = lines, lettered_on = "2026-03-31" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("AA", "2026-03-31", 2), (data.GetProperty("lettering_code").GetString(), data.GetProperty("lettered_on").GetString(), data.GetProperty("lines").GetInt32()));
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (client, accounts) = await SetUpAsync("LtInvalid");
        using var http = client;
        var lines = await CancellingLinesAsync(http, accounts);

        using var empty = await http.PostAsJsonAsync(LetteringsRoot, new { });
        using var single = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = new[] { lines[0] } });
        using var unknown = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = new[] { Guid.NewGuid().ToString(), Guid.NewGuid().ToString() } });
        using var duplicate = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = new[] { lines[0], lines[0] } });
        using var types = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = new object[] { 1, "x" }, lettered_on = "soon" });

        Assert.All(new[] { empty, single, unknown, duplicate, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Contains("journal_line_ids", await ErrorKeysAsync(empty));
        Assert.Contains("journal_line_ids", await ErrorKeysAsync(single));
        Assert.Contains("journal_line_ids", await ErrorKeysAsync(unknown));
        Assert.Contains("journal_line_ids.1", await ErrorKeysAsync(duplicate));
        Assert.Contains("lettered_on", await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Store_RefusesLinesThatAreLetteredAlready()
    {
        var (client, accounts) = await SetUpAsync("LtTwice");
        using var http = client;
        var lines = await CancellingLinesAsync(http, accounts);
        using var first = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = lines });

        using var again = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = lines });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Contains("journal_line_ids", await ErrorKeysAsync(again));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_LettersOnlyOnce()
    {
        var (client, accounts) = await SetUpAsync("LtIdem");
        using var http = client;
        var lines = await CancellingLinesAsync(http, accounts);
        var key = "lt-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(LetteringsRoot, new { journal_line_ids = lines }, key);
        using var replay = await http.PostIdempotentAsync(LetteringsRoot, new { journal_line_ids = lines }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Index_ListsTheLetteringsAndFiltersByAccount()
    {
        var (client, accounts) = await SetUpAsync("LtList");
        using var http = client;
        var lines = await CancellingLinesAsync(http, accounts);
        using var created = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = lines });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var all = await http.ReadDataAsync(LetteringsRoot);
        var mine = await http.ReadDataAsync($"{LetteringsRoot}?account_id={accounts.Debit}");
        var other = await http.ReadDataAsync($"{LetteringsRoot}?account_id={Guid.NewGuid()}");
        using var invalid = await http.GetAtAsync(LetteringsRoot + "?account_id=nope");

        Assert.Equal("AA", Assert.Single(all.EnumerateArray()).GetProperty("lettering_code").GetString());
        Assert.Equal(2, Assert.Single(mine.EnumerateArray()).GetProperty("line_ids").GetArrayLength());
        Assert.Equal(0, other.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Destroy_RemovesTheLetteringOrAnswers404()
    {
        var (client, accounts) = await SetUpAsync("LtDestroy");
        using var http = client;
        var lines = await CancellingLinesAsync(http, accounts);
        using var created = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = lines });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        using var removed = await http.DeleteAsync(new Uri($"{LetteringsRoot}/AA", UriKind.Relative));
        using var again = await http.DeleteAsync(new Uri($"{LetteringsRoot}/AA", UriKind.Relative));
        using var malformed = await http.DeleteAsync(new Uri($"{LetteringsRoot}/aa1", UriKind.Relative));
        var list = await http.ReadDataAsync(LetteringsRoot);

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, malformed.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Letterings_AreIsolatedBetweenTenants()
    {
        var (client, accounts) = await SetUpAsync("LtIsolation");
        using var http = client;
        var lines = await CancellingLinesAsync(http, accounts);
        using var created = await http.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = lines });
        var (otherClient, _) = await SetUpAsync("LtIsolationOther");
        using var other = otherClient;

        var theirs = await other.ReadDataAsync(LetteringsRoot);
        using var cross = await other.PostAsJsonAsync(LetteringsRoot, new { journal_line_ids = lines });
        using var delete = await other.DeleteAsync(new Uri($"{LetteringsRoot}/AA", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(0, theirs.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cross.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("LtAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousRead = await anonymous.GetAtAsync(LetteringsRoot);
        using var deniedRead = await denied.GetAtAsync(LetteringsRoot);
        using var readerRead = await reader.GetAtAsync(LetteringsRoot);
        using var anonymousWrite = await anonymous.PostAsJsonAsync(LetteringsRoot, new { });
        using var deniedWrite = await denied.PostAsJsonAsync(LetteringsRoot, new { });
        using var readerWrite = await reader.PostAsJsonAsync(LetteringsRoot, new { });
        using var anonymousDelete = await anonymous.DeleteAsync(new Uri($"{LetteringsRoot}/AA", UriKind.Relative));
        using var deniedDelete = await denied.DeleteAsync(new Uri($"{LetteringsRoot}/AA", UriKind.Relative));
        using var readerDelete = await reader.DeleteAsync(new Uri($"{LetteringsRoot}/AA", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var post = await client.PostAsJsonAsync(LetteringsRoot, new { });
        using var delete = await client.DeleteAsync(new Uri($"{LetteringsRoot}/AA", UriKind.Relative));

        Assert.Equal(419, (int)post.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }

    private static async Task<string[]> CancellingLinesAsync(HttpClient http, LedgerJournalsTests.JournalAccounts accounts)
    {
        var sale = await CreateJournalAsync(http, new { posting_date = "2026-03-31", description = "Sale", lines = new object[] { new { account_id = accounts.Debit, debit_amount = 100 }, new { account_id = accounts.Credit, credit_amount = 100 } } });
        var settled = await CreateJournalAsync(http, new { posting_date = "2026-03-31", description = "Settlement", lines = new object[] { new { account_id = accounts.Credit, debit_amount = 100 }, new { account_id = accounts.Debit, credit_amount = 100 } } });
        return [LineOf(sale, accounts.Debit), LineOf(settled, accounts.Debit)];
    }

    private static async Task<JsonElement> CreateJournalAsync(HttpClient http, object body)
    {
        using var response = await http.PostAsJsonAsync(JournalsRoot, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static string LineOf(JsonElement journal, string accountId) =>
        journal.GetProperty("lines").EnumerateArray().Single(l => string.Equals(l.GetProperty("account_id").GetString(), accountId, StringComparison.Ordinal)).Id();

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private async Task<(HttpClient Client, LedgerJournalsTests.JournalAccounts Accounts)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerJournalsTests.SeedAsync(http));
    }
}

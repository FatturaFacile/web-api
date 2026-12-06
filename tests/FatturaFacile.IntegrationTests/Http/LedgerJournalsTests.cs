// <copyright file="LedgerJournalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerJournalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_PostsAJournalAndNumbersIt()
    {
        var (http, accounts) = await SetUpAsync("JrStore");
        using var client = http;

        using var response = await client.PostAsJsonAsync(JournalsRoot, Body(accounts, "2026-03-31"));
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Journal entry posted successfully", json.GetProperty("message").GetString());
        Assert.Equal(("posted", 1, "100.0000", "statutory", "standard", 2), (data.GetProperty("status").GetString(), data.GetProperty("journal_number").GetInt32(), data.GetProperty("total_amount").GetString(), data.GetProperty("ledger_type").GetString(), data.GetProperty("journal_type").GetString(), data.GetProperty("lines").GetArrayLength()));
        Assert.Equal(("1100", 100d, 0d), (accounts.DebitCode, data.GetProperty("lines")[0].GetProperty("debit_amount").GetDouble(), data.GetProperty("lines")[0].GetProperty("credit_amount").GetDouble()));
    }

    [Fact]
    public async Task Store_SavesADraftAndAnotherBookWhenAsked()
    {
        var (http, accounts) = await SetUpAsync("JrDraft");
        using var client = http;
        var body = Body(accounts, "2026-03-31");
        body["status"] = "draft";
        body["ledger_type"] = "tax";
        body["post_to_ledgers"] = new[] { "ifrs" };

        using var response = await client.PostAsJsonAsync(JournalsRoot, body);
        var json = await response.ReadJsonAsync();
        var list = await client.ReadDataAsync(JournalsRoot);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Journal entry saved as draft", json.GetProperty("message").GetString());
        Assert.Equal(("draft", "tax"), (json.GetProperty("data").GetProperty("status").GetString(), json.GetProperty("data").GetProperty("ledger_type").GetString()));
        Assert.Equal(["ifrs", "tax"], list.EnumerateArray().Select(r => r.GetProperty("ledger_type").GetString()).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Store_WhenTheTenantRequiresApproval_WaitsForASecondPerson()
    {
        var (http, accounts) = await SetUpAsync("JrApprovalNeeded");
        using var client = http;
        using var settings = await client.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_required = true });

        using var response = await client.PostAsJsonAsync(JournalsRoot, Body(accounts, "2026-03-31"));
        var json = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, settings.StatusCode);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Journal entry saved and waiting for approval", json.GetProperty("message").GetString());
        Assert.Equal("pending_approval", json.GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (http, accounts) = await SetUpAsync("JrInvalid");
        using var client = http;
        var unbalanced = Body(accounts, "2026-03-31");
        unbalanced["lines"] = new object[] { new { account_id = accounts.Debit, debit_amount = 100 }, new { account_id = accounts.Credit, credit_amount = 90 } };
        var unknownAccount = Body(accounts, "2026-03-31");
        unknownAccount["lines"] = new object[] { new { account_id = Guid.NewGuid(), debit_amount = 100 }, new { account_id = accounts.Credit, credit_amount = 100 } };

        using var empty = await client.PostAsJsonAsync(JournalsRoot, new { });
        using var skewed = await client.PostAsJsonAsync(JournalsRoot, unbalanced);
        using var foreign = await client.PostAsJsonAsync(JournalsRoot, unknownAccount);
        using var noPeriod = await client.PostAsJsonAsync(JournalsRoot, Body(accounts, "2031-01-01"));
        using var wrongTypes = await client.PostAsJsonAsync(JournalsRoot, new { posting_date = "soon", description = 5, lines = new object[] { new { account_id = "x", debit_amount = "abc" } } });
        using var closing = await client.PostAsJsonAsync(JournalsRoot, Body(accounts, "2026-03-31", journalType: "closing"));

        Assert.All(new[] { empty, skewed, foreign, noPeriod, wrongTypes, closing }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["description", "lines", "posting_date"], await ErrorKeysAsync(empty));
        Assert.Contains("ledger", await ErrorKeysAsync(skewed));
        Assert.Contains("lines.0.account_id", await ErrorKeysAsync(foreign));
        Assert.Contains("fiscal_period", await ErrorKeysAsync(noPeriod));
        Assert.Contains("lines.0.debit_amount", await ErrorKeysAsync(wrongTypes));
        Assert.Contains("journal_type", await ErrorKeysAsync(closing));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_PostsOnlyOnce()
    {
        var (http, accounts) = await SetUpAsync("JrIdem");
        using var client = http;
        var key = "jr-" + Guid.NewGuid().ToString("N");
        var body = Body(accounts, "2026-03-31");

        using var first = await client.PostIdempotentAsync(JournalsRoot, body, key);
        using var replay = await client.PostIdempotentAsync(JournalsRoot, body, key);
        var list = await client.ReadDataAsync(JournalsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Index_ListsLatestFirstFiltersAndPages()
    {
        var (http, accounts) = await SetUpAsync("JrList");
        using var client = http;
        _ = await client.PostAsJsonAsync(JournalsRoot, Body(accounts, "2026-03-31"));
        var draft = Body(accounts, "2026-04-02");
        draft["status"] = "draft";
        _ = await client.PostAsJsonAsync(JournalsRoot, draft);

        var all = await client.ReadDataAsync(JournalsRoot);
        var drafts = await client.ReadDataAsync($"{JournalsRoot}?status=draft");
        var period = await client.ReadDataAsync($"{JournalsRoot}?fiscal_period_id={accounts.MarchPeriod}");
        using var paged = await client.GetAtAsync($"{JournalsRoot}?per_page=1");
        using var values = await client.GetAtAsync($"{JournalsRoot}?grid_values=status");
        var meta = (await paged.ReadJsonAsync()).GetProperty("meta");
        var counts = (await values.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);

        Assert.Equal(["2026-04-02", "2026-03-31"], all.EnumerateArray().Select(r => r.GetProperty("posting_date").GetString()));
        Assert.Equal("draft", Assert.Single(drafts.EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal("2026-03-31", Assert.Single(period.EnumerateArray()).GetProperty("posting_date").GetString());
        Assert.Equal((1, 2, 2), (meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32()));
        Assert.Equal((1, 1), (counts["posted"], counts["draft"]));
    }

    [Fact]
    public async Task Index_FiltersByFiscalYearAndFiduciaryVerification()
    {
        var (http, accounts) = await SetUpAsync("JrYearFilter");
        using var client = http;
        _ = await client.PostAsJsonAsync(JournalsRoot, Body(accounts, "2026-03-31"));

        var byYear = await client.ReadDataAsync($"{JournalsRoot}?fiscal_year_id={accounts.Year}");
        var otherYear = await client.ReadDataAsync($"{JournalsRoot}?fiscal_year_id={Guid.NewGuid()}");
        var verified = await client.ReadDataAsync($"{JournalsRoot}?fiduciary_verified=true");
        var notVerified = await client.ReadDataAsync($"{JournalsRoot}?fiduciary_verified=false");

        Assert.Equal((1, 0, 0, 1), (byYear.GetArrayLength(), otherYear.GetArrayLength(), verified.GetArrayLength(), notVerified.GetArrayLength()));
    }

    [Fact]
    public async Task Show_ReturnsTheJournalWithItsLinesOrNotFound()
    {
        var (http, accounts) = await SetUpAsync("JrShow");
        using var client = http;
        var created = await CreateAsync(client, accounts, "2026-03-31");

        using var shown = await client.GetAtAsync($"{JournalsRoot}/{created}");
        using var missing = await client.GetAtAsync($"{JournalsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ValidateBalance_AnswersWhetherTheLinesBalance()
    {
        var (http, _) = await SetUpAsync("JrBalance");
        using var client = http;

        using var balanced = await client.PostAsJsonAsync($"{JournalsRoot}/validate-balance", new { lines = new[] { new { debit_amount = 10, credit_amount = 0 }, new { debit_amount = 0, credit_amount = 10 } } });
        using var skewed = await client.PostAsJsonAsync($"{JournalsRoot}/validate-balance", new { lines = new[] { new { debit_amount = 10, credit_amount = 0 }, new { debit_amount = 0, credit_amount = 9 } } });
        using var foreign = await client.PostAsJsonAsync($"{JournalsRoot}/validate-balance", new { lines = new object[] { new { debit_amount = 100, currency = "USD", exchange_rate = 0.9 }, new { credit_amount = 90, currency = "EUR" } } });
        using var empty = await client.PostAsJsonAsync($"{JournalsRoot}/validate-balance", new { });

        Assert.True((await balanced.ReadJsonAsync()).GetProperty("is_balanced").GetBoolean());
        Assert.False((await skewed.ReadJsonAsync()).GetProperty("is_balanced").GetBoolean());
        Assert.True((await foreign.ReadJsonAsync()).GetProperty("is_balanced").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.False((await empty.ReadJsonAsync()).GetProperty("is_balanced").GetBoolean());
    }

    [Fact]
    public async Task Post_PostsADraftAndAPostedJournalStaysPosted()
    {
        var (http, accounts) = await SetUpAsync("JrPost");
        using var client = http;
        var draft = await CreateAsync(client, accounts, "2026-03-31", status: "draft");
        var posted = await CreateAsync(client, accounts, "2026-03-31");

        using var first = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/post", new { });
        using var again = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/post", new { });
        using var missing = await client.PostAsJsonAsync($"{JournalsRoot}/{Guid.NewGuid()}/post", new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("posted", (await first.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task FourEyes_AnotherAccountantApprovesWhatTheAuthorSubmitted()
    {
        var (http, accounts) = await SetUpAsync("JrFourEyes");
        using var client = http;
        var approverEmail = await AddAccountantAsync(accounts.Tenant, "approver");
        using var approver = await factory.CreateBearerClientAsync(approverEmail);
        var draft = await CreateAsync(client, accounts, "2026-03-31", status: "draft");

        using var submitted = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/submit", new { });
        using var postWhileWaiting = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/post", new { });
        using var ownApproval = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/approve", new { });
        using var approved = await approver.PostAsJsonAsync($"{JournalsRoot}/{draft}/approve", new { });
        using var approvedAgain = await approver.PostAsJsonAsync($"{JournalsRoot}/{draft}/approve", new { });

        Assert.Equal("pending_approval", (await submitted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, postWhileWaiting.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ownApproval.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        var data = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("posted", 1), (data.GetProperty("status").GetString(), data.GetProperty("journal_number").GetInt32()));
        Assert.Equal(HttpStatusCode.Conflict, approvedAgain.StatusCode);
    }

    [Fact]
    public async Task Submit_RefusesAJournalThatIsNotADraft()
    {
        var (http, accounts) = await SetUpAsync("JrSubmit");
        using var client = http;
        var posted = await CreateAsync(client, accounts, "2026-03-31");

        using var refused = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/submit", new { });
        using var missing = await client.PostAsJsonAsync($"{JournalsRoot}/{Guid.NewGuid()}/submit", new { });
        using var approveMissing = await client.PostAsJsonAsync($"{JournalsRoot}/{Guid.NewGuid()}/approve", new { });

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, approveMissing.StatusCode);
    }

    [Fact]
    public async Task Reject_KeepsTheJournalAsRejectedAndRequiresAReason()
    {
        var (http, accounts) = await SetUpAsync("JrReject");
        using var client = http;
        var draft = await CreateAsync(client, accounts, "2026-03-31", status: "draft");
        using var submitted = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/submit", new { });

        using var noReason = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/reject", new { });
        using var wrongType = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/reject", new { reason = 5 });
        using var rejected = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/reject", new { reason = "Wrong account" });
        using var again = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/reject", new { reason = "Again" });
        using var missing = await client.PostAsJsonAsync($"{JournalsRoot}/{Guid.NewGuid()}/reject", new { reason = "x" });

        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("rejected", "Wrong account"), (data.GetProperty("status").GetString(), data.GetProperty("rejection_reason").GetString()));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Reverse_PostsAStornoAndMarksTheOriginalReversed()
    {
        var (http, accounts) = await SetUpAsync("JrReverse");
        using var client = http;
        var posted = await CreateAsync(client, accounts, "2026-03-31");

        using var reversed = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/reverse", new { reversal_date = "2026-04-01", reason = "Wrong customer" });
        using var shown = await client.GetAtAsync($"{JournalsRoot}/{posted}");
        using var twice = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/reverse", new { reversal_date = "2026-04-01" });

        Assert.Equal(HttpStatusCode.OK, reversed.StatusCode);
        var storno = (await reversed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("reversing", posted, 100d), (storno.GetProperty("journal_type").GetString(), storno.GetProperty("reversal_journal_entry_id").GetString(), storno.GetProperty("lines")[0].GetProperty("credit_amount").GetDouble()));
        Assert.Equal("reversed", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
    }

    [Fact]
    public async Task Reverse_ValidatesTheInputAndTheDate()
    {
        var (http, accounts) = await SetUpAsync("JrReverseInvalid");
        using var client = http;
        var posted = await CreateAsync(client, accounts, "2026-03-31");
        var draft = await CreateAsync(client, accounts, "2026-03-31", status: "draft");

        using var noDate = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/reverse", new { });
        using var badType = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/reverse", new { reversal_date = "x", reason = 5 });
        using var longReason = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/reverse", new { reversal_date = "2026-04-01", reason = new string('r', 256) });
        using var noPeriod = await client.PostAsJsonAsync($"{JournalsRoot}/{posted}/reverse", new { reversal_date = "2031-01-01" });
        using var notPosted = await client.PostAsJsonAsync($"{JournalsRoot}/{draft}/reverse", new { reversal_date = "2026-04-01" });
        using var missing = await client.PostAsJsonAsync($"{JournalsRoot}/{Guid.NewGuid()}/reverse", new { reversal_date = "2026-04-01" });

        Assert.All(new[] { noDate, badType, longReason, noPeriod }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["reason", "reversal_date"], await ErrorKeysAsync(badType));
        Assert.Equal(HttpStatusCode.Conflict, notPosted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Journals_AreIsolatedBetweenTenants()
    {
        var (http, accounts) = await SetUpAsync("JrIsolation");
        using var client = http;
        var mine = await CreateAsync(client, accounts, "2026-03-31");
        var (otherHttp, otherAccounts) = await SetUpAsync("JrIsolationOther");
        using var other = otherHttp;
        var theirs = await CreateAsync(other, otherAccounts, "2026-03-31");

        var list = await client.ReadDataAsync(JournalsRoot);
        using var show = await client.GetAtAsync($"{JournalsRoot}/{theirs}");
        using var post = await client.PostAsJsonAsync($"{JournalsRoot}/{theirs}/post", new { });
        using var reverse = await client.PostAsJsonAsync($"{JournalsRoot}/{theirs}/reverse", new { reversal_date = "2026-04-01" });

        Assert.Equal([mine], list.EnumerateArray().Select(r => r.Id()));
        Assert.All(new[] { show, post, reverse }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("JrAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await SeedAsync(owner);
        var journal = await CreateAsync(owner, accounts, "2026-03-31");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = $"{JournalsRoot}/{journal}";

        foreach (var path in new[] { JournalsRoot, item })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        foreach (var path in new[] { string.Empty, "/validate-balance", $"/{journal}/submit", $"/{journal}/approve", $"/{journal}/post", $"/{journal}/reject", $"/{journal}/reverse" })
        {
            using var anonymousWrite = await anonymous.PostAsJsonAsync(JournalsRoot + path, new { });
            using var deniedWrite = await denied.PostAsJsonAsync(JournalsRoot + path, new { });
            using var readerWrite = await reader.PostAsJsonAsync(JournalsRoot + path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var path in new[] { string.Empty, "/validate-balance", $"/{id}/submit", $"/{id}/approve", $"/{id}/post", $"/{id}/reject", $"/{id}/reverse" })
        {
            using var response = await client.PostAsJsonAsync(JournalsRoot + path, new { });
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    internal static Dictionary<string, object?> Body(JournalAccounts accounts, string date, string? journalType = null)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["posting_date"] = date,
            ["description"] = "Sale",
            ["lines"] = new object[]
            {
                new { account_id = accounts.Debit, debit_amount = 100 },
                new { account_id = accounts.Credit, credit_amount = 100, description = "Revenue" },
            },
        };
        if (journalType is not null)
        {
            body["journal_type"] = journalType;
        }

        return body;
    }

    internal static async Task<string> CreateAsync(HttpClient client, JournalAccounts accounts, string date, string status = "posted")
    {
        var body = Body(accounts, date);
        body["status"] = status;
        using var response = await client.PostAsJsonAsync(JournalsRoot, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    internal static async Task<JournalAccounts> SeedAsync(HttpClient client)
    {
        var debit = await client.CreateAccountAsync("1100");
        var credit = await client.CreateAccountAsync("4000", type: "revenue");
        var year = await client.CreateFiscalYearAsync(2026);
        var march = await client.CreateFiscalPeriodAsync(year.Id(), 2026, 3);
        _ = await client.CreateFiscalPeriodAsync(year.Id(), 2026, 4);
        return new JournalAccounts(Guid.Empty, debit.Id(), credit.Id(), "1100", year.Id(), march.Id());
    }

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private async Task<(HttpClient Client, JournalAccounts Accounts)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await SeedAsync(http);
        return (http, accounts with { Tenant = world.Tenant });
    }

    private Task<string> AddAccountantAsync(Guid tenant, string label) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"{label}-{Guid.NewGuid().ToString("N")[..8]}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: tenant);
            _ = await TestData.AddMembershipAsync(ctx, tenant, user.Id, TenantRoles.Accountant);
            return email;
        });

    internal sealed record JournalAccounts(Guid Tenant, string Debit, string Credit, string DebitCode, string Year, string MarchPeriod);
}

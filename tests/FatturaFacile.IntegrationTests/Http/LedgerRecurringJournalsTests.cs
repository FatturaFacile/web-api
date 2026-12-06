// <copyright file="LedgerRecurringJournalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerRecurringJournalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_SavesATemplateDueOnItsStartDate()
    {
        var (client, accounts) = await SetUpAsync("RjStore");
        using var http = client;

        using var response = await http.PostAsJsonAsync(RecurringJournalsRoot, Template(accounts, "2026-03-31"));
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Recurring journal saved", json.GetProperty("message").GetString());
        Assert.Equal(("Rent", "monthly", "2026-03-31", "active", false, 2), (data.GetProperty("name").GetString(), data.GetProperty("frequency").GetString(), data.GetProperty("next_run_date").GetString(), data.GetProperty("status").GetString(), data.GetProperty("reverse_next_day").GetBoolean(), data.GetProperty("lines").GetArrayLength()));
        Assert.False(data.TryGetProperty("runs", out _));
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (client, accounts) = await SetUpAsync("RjInvalid");
        using var http = client;
        var skewed = Template(accounts, "2026-03-31");
        skewed["lines"] = new object[] { new { account_id = accounts.Debit, debit_amount = 10 }, new { account_id = accounts.Credit, credit_amount = 9 } };
        var backwards = Template(accounts, "2026-03-31");
        backwards["end_date"] = "2026-01-01";
        var wrongFrequency = Template(accounts, "2026-03-31");
        wrongFrequency["frequency"] = "weekly";

        using var empty = await http.PostAsJsonAsync(RecurringJournalsRoot, new { });
        using var unbalanced = await http.PostAsJsonAsync(RecurringJournalsRoot, skewed);
        using var order = await http.PostAsJsonAsync(RecurringJournalsRoot, backwards);
        using var frequency = await http.PostAsJsonAsync(RecurringJournalsRoot, wrongFrequency);
        using var types = await http.PostAsJsonAsync(RecurringJournalsRoot, new { name = 1, start_date = "x", reverse_next_day = "maybe", lines = "none" });

        Assert.All(new[] { empty, unbalanced, order, frequency, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["description", "frequency", "lines", "name", "start_date"], await ErrorKeysAsync(empty));
        Assert.Contains("ledger", await ErrorKeysAsync(unbalanced));
        Assert.Contains("end_date", await ErrorKeysAsync(order));
        Assert.Contains("frequency", await ErrorKeysAsync(frequency));
        Assert.Contains("reverse_next_day", await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_SavesOnlyOnce()
    {
        var (client, accounts) = await SetUpAsync("RjIdem");
        using var http = client;
        var key = "rj-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(RecurringJournalsRoot, Template(accounts, "2026-03-31"), key);
        using var replay = await http.PostIdempotentAsync(RecurringJournalsRoot, Template(accounts, "2026-03-31"), key);
        var list = await http.ReadDataAsync(RecurringJournalsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Index_ListsByNextRunDateFiltersByStatusAndPages()
    {
        var (client, accounts) = await SetUpAsync("RjList");
        using var http = client;
        var later = await CreateAsync(http, accounts, "2026-04-30", "Later");
        var sooner = await CreateAsync(http, accounts, "2026-03-31", "Sooner");
        using var paused = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{later}/status", new { status = "paused" });

        var all = await http.ReadDataAsync(RecurringJournalsRoot);
        var active = await http.ReadDataAsync($"{RecurringJournalsRoot}?status=active");
        using var paged = await http.GetAtAsync($"{RecurringJournalsRoot}?per_page=1");
        using var values = await http.GetAtAsync($"{RecurringJournalsRoot}?grid_values=status");
        var meta = (await paged.ReadJsonAsync()).GetProperty("meta");

        Assert.Equal(HttpStatusCode.OK, paused.StatusCode);
        Assert.Equal(["Sooner", "Later"], all.EnumerateArray().Select(r => r.GetProperty("name").GetString()));
        Assert.Equal(sooner, Assert.Single(active.EnumerateArray()).Id());
        Assert.Equal((1, 2), (meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheTemplateWithItsRunsOrNotFound()
    {
        var (client, accounts) = await SetUpAsync("RjShow");
        using var http = client;
        var id = await CreateAsync(http, accounts, "2026-03-31", "Rent");
        using var run = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/run", new { as_of = "2026-03-31" });

        using var shown = await http.GetAtAsync($"{RecurringJournalsRoot}/{id}");
        using var missing = await http.GetAtAsync($"{RecurringJournalsRoot}/{Guid.NewGuid()}");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(1, data.GetProperty("runs").GetArrayLength());
        Assert.Equal("2026-03-31", data.GetProperty("last_run_date").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Status_PausesResumesAndEndsATemplate()
    {
        var (client, accounts) = await SetUpAsync("RjStatus");
        using var http = client;
        var id = await CreateAsync(http, accounts, "2026-03-31", "Rent");

        using var paused = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/status", new { status = "paused" });
        using var resumed = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/status", new { status = "active" });
        using var ended = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/status", new { status = "ended" });
        using var afterEnd = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/status", new { status = "active" });
        using var invalid = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/status", new { status = "stopped" });
        using var empty = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/status", new { });
        using var wrongType = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/status", new { status = 5 });
        using var missing = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{Guid.NewGuid()}/status", new { status = "paused" });

        Assert.Equal("paused", (await paused.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("active", (await resumed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("ended", (await ended.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, afterEnd.StatusCode);
        Assert.All(new[] { invalid, empty, wrongType }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Run_PostsTheNextRunAndRefusesWhatIsNotDue()
    {
        var (client, accounts) = await SetUpAsync("RjRun");
        using var http = client;
        var id = await CreateAsync(http, accounts, "2026-03-31", "Rent");
        var future = await CreateAsync(http, accounts, "2031-03-31", "Future");

        using var early = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/run", new { as_of = "2026-03-30" });
        using var run = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/run", new { as_of = "2026-03-31" });
        using var invalid = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{id}/run", new { as_of = "March" });
        using var noBody = await http.PostAsync($"{RecurringJournalsRoot}/{future}/run", content: null);
        using var missing = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{Guid.NewGuid()}/run", new { as_of = "2026-03-31" });
        var json = await run.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        Assert.Equal("Recurring journal run posted", json.GetProperty("message").GetString());
        Assert.Equal(("posted", "recurring", "Monthly rent (2026-03-31)", id), (data.GetProperty("status").GetString(), data.GetProperty("journal_type").GetString(), data.GetProperty("description").GetString(), data.GetProperty("recurring_journal_id").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ScheduledRun_PostsTheDueRunsAndReversalsAndReportsTheFailures()
    {
        var (client, accounts) = await SetUpAsync("RjScheduled");
        using var http = client;
        _ = await CreateAsync(http, accounts, "2026-03-31", "Due");
        _ = await CreateAsync(http, accounts, "2031-03-31", "Not yet");
        var reversible = JournalsBody(accounts);
        reversible["auto_reverse_on"] = "2026-04-01";
        using var journal = await http.PostAsJsonAsync(JournalsRoot, reversible);

        using var run = await http.PostAsJsonAsync($"{ScheduledJournalsRoot}/run", new { as_of = "2026-04-02" });
        var json = await run.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, journal.StatusCode);
        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        Assert.Equal("Scheduled journals processed", json.GetProperty("message").GetString());
        Assert.Equal("2026-04-02", data.GetProperty("as_of").GetString());
        Assert.Equal(1, data.GetProperty("recurring").GetProperty("posted").GetArrayLength());
        Assert.Equal(0, data.GetProperty("recurring").GetProperty("failed").GetArrayLength());
        Assert.Equal(1, data.GetProperty("reversals").GetProperty("reversed").GetArrayLength());
    }

    [Fact]
    public async Task ScheduledRun_AcceptsAnEmptyBodyAndRejectsABadDate()
    {
        var (client, _) = await SetUpAsync("RjScheduledBody");
        using var http = client;

        using var empty = await http.PostAsync($"{ScheduledJournalsRoot}/run", content: null);
        using var nulls = await http.PostAsJsonAsync($"{ScheduledJournalsRoot}/run", new { as_of = (string?)null });
        using var bad = await http.PostAsJsonAsync($"{ScheduledJournalsRoot}/run", new { as_of = "May" });

        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Equal(HttpStatusCode.OK, nulls.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.Equal(["as_of"], await ErrorKeysAsync(bad));
    }

    [Fact]
    public async Task RecurringJournals_AreIsolatedBetweenTenants()
    {
        var (client, accounts) = await SetUpAsync("RjIsolation");
        using var http = client;
        var mine = await CreateAsync(http, accounts, "2026-03-31", "Mine");
        var (otherClient, otherAccounts) = await SetUpAsync("RjIsolationOther");
        using var other = otherClient;
        var theirs = await CreateAsync(other, otherAccounts, "2026-03-31", "Theirs");

        var list = await http.ReadDataAsync(RecurringJournalsRoot);
        using var show = await http.GetAtAsync($"{RecurringJournalsRoot}/{theirs}");
        using var status = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{theirs}/status", new { status = "paused" });
        using var run = await http.PostAsJsonAsync($"{RecurringJournalsRoot}/{theirs}/run", new { as_of = "2026-03-31" });

        Assert.Equal([mine], list.EnumerateArray().Select(r => r.Id()));
        Assert.All(new[] { show, status, run }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("RjAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(owner);
        var id = await CreateAsync(owner, accounts, "2026-03-31", "Rent");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { RecurringJournalsRoot, $"{RecurringJournalsRoot}/{id}" })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        foreach (var path in new[] { RecurringJournalsRoot, $"{RecurringJournalsRoot}/{id}/status", $"{RecurringJournalsRoot}/{id}/run", $"{ScheduledJournalsRoot}/run" })
        {
            using var anonymousWrite = await anonymous.PostAsJsonAsync(path, new { });
            using var deniedWrite = await denied.PostAsJsonAsync(path, new { });
            using var readerWrite = await reader.PostAsJsonAsync(path, new { });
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

        foreach (var path in new[] { RecurringJournalsRoot, $"{RecurringJournalsRoot}/{id}/status", $"{RecurringJournalsRoot}/{id}/run", $"{ScheduledJournalsRoot}/run" })
        {
            using var response = await client.PostAsJsonAsync(path, new { });
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    private static Dictionary<string, object?> Template(LedgerJournalsTests.JournalAccounts accounts, string start) =>
        new(StringComparer.Ordinal)
        {
            ["name"] = "Rent",
            ["description"] = "Monthly rent",
            ["frequency"] = "monthly",
            ["start_date"] = start,
            ["lines"] = new object[]
            {
                new { account_id = accounts.Debit, debit_amount = 10 },
                new { account_id = accounts.Credit, credit_amount = 10 },
            },
        };

    private static Dictionary<string, object?> JournalsBody(LedgerJournalsTests.JournalAccounts accounts) =>
        LedgerJournalsTests.Body(accounts, "2026-03-31");

    private static async Task<string> CreateAsync(HttpClient http, LedgerJournalsTests.JournalAccounts accounts, string start, string name)
    {
        var body = Template(accounts, start);
        body["name"] = name;
        using var response = await http.PostAsJsonAsync(RecurringJournalsRoot, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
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

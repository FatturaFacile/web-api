// <copyright file="ConsolidationRunsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsolidationRunSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ConsolidationRunsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_ConsolidatesTheGroupAndKeepsTheRun()
    {
        var (http, _, seed, group) = await SetUpAsync("CrStore");
        using var client = http;

        using var response = await client.PostAsJsonAsync(GroupPath(group, "/runs"), new { fiscal_period_id = seed.January });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        var totals = data.GetProperty("totals");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Consolidation run completed", json.GetProperty("message").GetString());
        Assert.Equal((group, seed.January, 1, "completed", "EUR"), (data.GetProperty("group_id").GetString(), data.GetProperty("fiscal_period_id").GetString(), data.GetProperty("version").GetInt32(), data.GetProperty("status").GetString(), data.GetProperty("group_currency").GetString()));
        Assert.Equal(("2026-01-01", "2026-01-01", "2026-01-31"), (data.GetProperty("year_start").GetString(), data.GetProperty("period_start").GetString(), data.GetProperty("period_end").GetString()));
        Assert.Equal(64, data.GetProperty("input_fingerprint").GetString()!.Length);
        Assert.Equal(1, data.GetProperty("members").GetArrayLength());
        Assert.Equal(0, data.GetProperty("rates").GetArrayLength());
        Assert.Equal(0, data.GetProperty("warnings").GetArrayLength());
        Assert.Equal(("1200.0000", "1000.0000", "200.0000", true), (totals.GetProperty("total_assets").GetString(), totals.GetProperty("total_equity").GetString(), totals.GetProperty("net_income").GetString(), totals.GetProperty("is_balanced").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("locked_at").ValueKind);
        Assert.Equal(JsonValueKind.Array, data.GetProperty("adjustments").ValueKind);
    }

    [Fact]
    public async Task Store_AssignsTheNextVersionOfTheGroupAndPeriod()
    {
        var (http, _, seed, group) = await SetUpAsync("CrVersion");
        using var client = http;

        var first = await client.CreateRunAsync(group, seed.January);
        var second = await client.CreateRunAsync(group, seed.January);
        var list = await client.ReadDataAsync(GroupPath(group, "/runs"));
        var filtered = await client.ReadDataAsync(GroupPath(group, "/runs?fiscal_period_id=" + seed.January));
        var other = await client.ReadDataAsync(GroupPath(group, "/runs?fiscal_period_id=" + Guid.NewGuid()));

        Assert.Equal((1, 2), (first.GetProperty("version").GetInt32(), second.GetProperty("version").GetInt32()));
        Assert.Equal([2, 1], list.EnumerateArray().Select(r => r.GetProperty("version").GetInt32()));
        Assert.Equal(JsonValueKind.Null, list[0].GetProperty("adjustments").ValueKind);
        Assert.Equal(2, filtered.GetArrayLength());
        Assert.Equal(0, other.GetArrayLength());
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var (http, _, seed, group) = await SetUpAsync("CrIdem");
        using var client = http;
        var key = "ci-run-" + Guid.NewGuid().ToString("N");
        var body = new { fiscal_period_id = seed.January };

        using var first = await client.PostIdempotentAsync(GroupPath(group, "/runs"), body, key);
        using var replay = await client.PostIdempotentAsync(GroupPath(group, "/runs"), body, key);
        var list = await client.ReadDataAsync(GroupPath(group, "/runs"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422AndAnUnknownGroupWith404()
    {
        var (http, world, seed, group) = await SetUpAsync("CrInvalid");
        using var client = http;
        var empty = await client.CreateConsolidationGroupAsync("Empty group");
        var inactive = await client.CreateConsolidationGroupAsync("Inactive group");
        _ = await client.AddConsolidationMemberAsync(inactive, world.Tenant);
        using var deactivate = await client.PutAsJsonAsync($"{ConsolidationGroupsRoot}/{inactive}", new { is_active = false });
        Assert.Equal(HttpStatusCode.OK, deactivate.StatusCode);

        using var missing = await client.PostAsJsonAsync(GroupPath(group, "/runs"), new { });
        using var unknownPeriod = await client.PostAsJsonAsync(GroupPath(group, "/runs"), new { fiscal_period_id = Guid.NewGuid() });
        using var badType = await client.PostAsJsonAsync(GroupPath(group, "/runs"), new { fiscal_period_id = "nope" });
        using var noMembers = await client.PostAsJsonAsync(GroupPath(empty, "/runs"), new { fiscal_period_id = seed.January });
        using var notActive = await client.PostAsJsonAsync(GroupPath(inactive, "/runs"), new { fiscal_period_id = seed.January });
        using var unknownGroup = await client.PostAsJsonAsync(GroupPath(Guid.NewGuid().ToString(), "/runs"), new { fiscal_period_id = Guid.NewGuid() });

        Assert.All(new[] { missing, unknownPeriod, badType, noMembers, notActive }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("fiscal_period_id"), await ErrorKeysAsync(missing));
        Assert.Equal(Keys("fiscal_period_id"), await ErrorKeysAsync(unknownPeriod));
        Assert.Equal(Keys("fiscal_period_id"), await ErrorKeysAsync(badType));
        Assert.Equal(Keys("group_id"), await ErrorKeysAsync(noMembers));
        Assert.Equal(Keys("group_id"), await ErrorKeysAsync(notActive));
        Assert.Equal(HttpStatusCode.NotFound, unknownGroup.StatusCode);
    }

    [Fact]
    public async Task Store_ConsolidatesAMemberOfAnotherTenantThatHasNoPostings()
    {
        var (http, world, seed, group) = await SetUpAsync("CrForeign");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        _ = await client.AddConsolidationMemberAsync(group, world.Foreign);

        var run = await client.CreateRunAsync(group, seed.January);

        Assert.Equal(2, run.GetProperty("members").GetArrayLength());
        Assert.Equal("1200.0000", run.GetProperty("totals").GetProperty("total_assets").GetString());
        Assert.True(run.GetProperty("totals").GetProperty("is_balanced").GetBoolean());
    }

    [Fact]
    public async Task Index_RejectsAnInvalidPeriodFilterAndAnUnknownGroup()
    {
        var (http, _, _, group) = await SetUpAsync("CrIndexInvalid");
        using var client = http;

        using var invalid = await client.GetAtAsync(GroupPath(group, "/runs?fiscal_period_id=nope"));
        using var missing = await client.GetAtAsync(GroupPath(Guid.NewGuid().ToString(), "/runs"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(Keys("fiscal_period_id"), await ErrorKeysAsync(invalid));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheRunWithItsAdjustmentsOrNotFound()
    {
        var (http, _, seed, group) = await SetUpAsync("CrShow");
        using var client = http;
        var run = await client.CreateRunAsync(group, seed.January);

        var shown = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}");
        using var missing = await client.GetAtAsync($"{RunsRoot}/{Guid.NewGuid()}");

        Assert.Equal(run.Id(), shown.Id());
        Assert.Equal(run.GetProperty("input_fingerprint").GetString(), shown.GetProperty("input_fingerprint").GetString());
        Assert.Equal(JsonValueKind.Array, shown.GetProperty("adjustments").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesARunThatIsNotLocked()
    {
        var (http, _, seed, group) = await SetUpAsync("CrDestroy");
        using var client = http;
        var run = await client.CreateRunAsync(group, seed.January);

        using var deleted = await client.DeleteAtAsync($"{RunsRoot}/{run.Id()}");
        var json = await deleted.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{RunsRoot}/{run.Id()}");
        using var shown = await client.GetAtAsync($"{RunsRoot}/{run.Id()}");
        var list = await client.ReadDataAsync(GroupPath(group, "/runs"));

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Consolidation run deleted", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Lock_FreezesTheRunSoItCannotBeDeletedOrLockedAgain()
    {
        var (http, _, seed, group) = await SetUpAsync("CrLock");
        using var client = http;
        var run = await client.CreateRunAsync(group, seed.January);

        using var locked = await client.PostAsJsonAsync($"{RunsRoot}/{run.Id()}/lock", new { });
        var json = await locked.ReadJsonAsync();
        var data = json.GetProperty("data");
        using var again = await client.PostAsJsonAsync($"{RunsRoot}/{run.Id()}/lock", new { });
        using var delete = await client.DeleteAtAsync($"{RunsRoot}/{run.Id()}");
        using var missing = await client.PostAsJsonAsync($"{RunsRoot}/{Guid.NewGuid()}/lock", new { });
        var shown = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}");

        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        Assert.Equal("Consolidation run locked", json.GetProperty("message").GetString());
        Assert.Equal("locked", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("locked_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("locked_by").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("adjustments").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("locked", shown.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Verify_ReportsWhetherTheInputsAreTheOnesOfTheRun()
    {
        var (http, _, seed, group) = await SetUpAsync("CrVerify");
        using var client = http;
        var run = await client.CreateRunAsync(group, seed.January);

        var unchanged = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}/verify");
        await LedgerActivity.PostAsync(client, "2026-01-20", [new { account_id = seed.Cash, debit_amount = 50 }, new { account_id = seed.Revenue, credit_amount = 50 }]);
        var changed = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}/verify");
        using var locked = await client.PostAsJsonAsync($"{RunsRoot}/{run.Id()}/lock", new { });
        var afterLock = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}/verify");
        using var missing = await client.GetAtAsync($"{RunsRoot}/{Guid.NewGuid()}/verify");

        Assert.Equal((true, false, true, true), (unchanged.GetProperty("is_valid").GetBoolean(), unchanged.GetProperty("is_locked").GetBoolean(), unchanged.GetProperty("inputs_unchanged").GetBoolean(), unchanged.GetProperty("is_balanced").GetBoolean()));
        Assert.Equal(unchanged.GetProperty("stored_fingerprint").GetString(), unchanged.GetProperty("current_fingerprint").GetString());
        Assert.Equal(0, unchanged.GetProperty("issues").GetArrayLength());
        Assert.Equal((false, false), (changed.GetProperty("is_valid").GetBoolean(), changed.GetProperty("inputs_unchanged").GetBoolean()));
        Assert.NotEqual(changed.GetProperty("stored_fingerprint").GetString(), changed.GetProperty("current_fingerprint").GetString());
        Assert.Contains("inputs_changed", changed.GetProperty("issues").EnumerateArray().Select(i => i.GetString()));
        Assert.True(changed.GetProperty("is_balanced").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        Assert.True(afterLock.GetProperty("is_locked").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Statements_AreBuiltFromTheFiguresOfTheRun()
    {
        var (http, _, seed, group) = await SetUpAsync("CrStatements");
        using var client = http;
        var run = await client.CreateRunAsync(group, seed.January);
        var path = $"{RunsRoot}/{run.Id()}";

        var trial = await client.ReadDataAsync(path + "/trial-balance");
        var income = await client.ReadDataAsync(path + "/income-statement");
        var balance = await client.ReadDataAsync(path + "/balance-sheet");

        Assert.Equal(["1100", "3000", "4000", "6000"], trial.GetProperty("rows").EnumerateArray().Select(r => r.GetProperty("account_code").GetString()));
        Assert.Equal(("1300.0000", "1300.0000", true, 2), (trial.GetProperty("totals").GetProperty("balance_debit").GetString(), trial.GetProperty("totals").GetProperty("balance_credit").GetString(), trial.GetProperty("is_balanced").GetBoolean(), trial.GetProperty("columns").GetInt32()));
        Assert.Equal(("2026-01-01", "2026-01-31", "EUR"), (trial.GetProperty("from").GetString(), trial.GetProperty("to").GetString(), trial.GetProperty("currency").GetString()));
        Assert.Equal(("300.0000", "100.0000", "300.0000", "200.0000"), (income.GetProperty("revenue").GetProperty("total").GetString(), income.GetProperty("expenses").GetProperty("total").GetString(), income.GetProperty("gross_profit").GetString(), income.GetProperty("net_income").GetString()));
        Assert.Equal(("1200.0000", "1200.0000", "200.0000", true), (balance.GetProperty("total_assets").GetString(), balance.GetProperty("total_liabilities_and_equity").GetString(), balance.GetProperty("current_result").GetString(), balance.GetProperty("is_balanced").GetBoolean()));
        Assert.Equal("2026-01-31", balance.GetProperty("as_of").GetString());
    }

    [Fact]
    public async Task Reclassified_LaysTheRunOutByTheStatementScheme()
    {
        var (http, _, seed, group) = await SetUpAsync("CrReclassified");
        using var client = http;
        var run = await client.CreateRunAsync(group, seed.January);
        using var income = await client.PostAsJsonAsync(
            StatementSchemesRoot,
            new
            {
                name = "Group P&L",
                statement_type = "income_statement",
                rows = new object[]
                {
                    new { code = "REV", label = "Revenue", row_type = "accounts", account_prefixes = new[] { "4" } },
                    new { code = "EXP", label = "Expenses", row_type = "accounts", account_prefixes = new[] { "6" } },
                    new { code = "NET", label = "Net", row_type = "subtotal", formula = new object[] { new { row = "REV", sign = 1 }, new { row = "EXP" } } },
                },
            });
        var incomeScheme = (await income.ReadJsonAsync()).GetProperty("data").Id();
        using var sheet = await client.PostAsJsonAsync(
            StatementSchemesRoot,
            new { name = "Group assets", statement_type = "balance_sheet", rows = new object[] { new { code = "CASH", label = "Cash", row_type = "accounts", account_prefixes = new[] { "11" } } } });
        var sheetScheme = (await sheet.ReadJsonAsync()).GetProperty("data").Id();

        var pnl = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}/reclassified?scheme_id={incomeScheme}");
        var assets = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}/reclassified?scheme_id={sheetScheme}");

        Assert.Equal((run.Id(), "Group P&L", "income_statement", "2026-01-01", "2026-01-31", "EUR"), (pnl.GetProperty("run_id").GetString(), pnl.GetProperty("scheme_name").GetString(), pnl.GetProperty("statement_type").GetString(), pnl.GetProperty("from").GetString(), pnl.GetProperty("to").GetString(), pnl.GetProperty("currency").GetString()));
        Assert.Equal(["300.0000", "-100.0000", "200.0000"], pnl.GetProperty("rows").EnumerateArray().Select(r => r.GetProperty("amount").GetString()));
        Assert.Equal(JsonValueKind.Null, assets.GetProperty("from").ValueKind);
        Assert.Equal("1200.0000", assets.GetProperty("rows")[0].GetProperty("amount").GetString());
    }

    [Fact]
    public async Task Reclassified_RejectsAMissingSchemeWith422AndUnknownOnesWith404()
    {
        var (http, _, seed, group) = await SetUpAsync("CrReclassifiedInvalid");
        using var client = http;
        var run = await client.CreateRunAsync(group, seed.January);

        using var missing = await client.GetAtAsync($"{RunsRoot}/{run.Id()}/reclassified");
        using var badType = await client.GetAtAsync($"{RunsRoot}/{run.Id()}/reclassified?scheme_id=nope");
        using var unknownScheme = await client.GetAtAsync($"{RunsRoot}/{run.Id()}/reclassified?scheme_id={Guid.NewGuid()}");
        using var unknownRun = await client.GetAtAsync($"{RunsRoot}/{Guid.NewGuid()}/reclassified?scheme_id={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(Keys("scheme_id"), await ErrorKeysAsync(missing));
        Assert.Equal(Keys("scheme_id"), await ErrorKeysAsync(badType));
        Assert.Equal(HttpStatusCode.NotFound, unknownScheme.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRun.StatusCode);
    }

    [Fact]
    public async Task GoodwillSchedule_ComputesTheGoodwillOfTheAcquisitions()
    {
        var (http, world, seed, group) = await SetUpAsync("CrGoodwill");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        using var acquisition = await client.PostAsJsonAsync(GroupPath(group, "/acquisitions"), new { member_tenant_id = world.Foreign, acquisition_date = "2026-01-01", cost = 1200, net_assets_at_acquisition = 1000, acquired_percentage = 100 });
        Assert.Equal(HttpStatusCode.Created, acquisition.StatusCode);
        var empty = await client.CreateRunAsync(await EmptyGroupAsync(client, world.Tenant), seed.January);
        var run = await client.CreateRunAsync(group, seed.January);

        var schedule = await client.ReadDataAsync($"{RunsRoot}/{run.Id()}/goodwill-schedule");
        var none = await client.ReadDataAsync($"{RunsRoot}/{empty.Id()}/goodwill-schedule");
        using var missing = await client.GetAtAsync($"{RunsRoot}/{Guid.NewGuid()}/goodwill-schedule");
        var row = Assert.Single(schedule.GetProperty("acquisitions").EnumerateArray());

        Assert.Equal(("EUR", "2026-01-31", "none"), (schedule.GetProperty("group_currency").GetString(), schedule.GetProperty("period_end").GetString(), schedule.GetProperty("goodwill_method").GetString()));
        Assert.Equal(("1200.0000", "1000.0000", "200.0000"), (row.GetProperty("cost").GetString(), row.GetProperty("acquired_share").GetString(), row.GetProperty("goodwill").GetString()));
        var year = Assert.Single(row.GetProperty("schedule").EnumerateArray());
        Assert.Equal((2026, "200.0000", "200.0000"), (year.GetProperty("year").GetInt32(), year.GetProperty("opening").GetString(), year.GetProperty("closing").GetString()));
        Assert.Equal(("200.0000", "200.0000"), (schedule.GetProperty("total_goodwill").GetString(), schedule.GetProperty("total_closing").GetString()));
        Assert.Equal(0, none.GetProperty("acquisitions").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Reconciliation_ComparesTheBalancesOfTheRelations()
    {
        var (http, world, seed, group) = await SetUpAsync("CrReconciliation");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        using var relation = await client.PostAsJsonAsync(GroupPath(group, "/relations"), new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = world.Foreign });
        var relationId = (await relation.ReadJsonAsync()).GetProperty("data").Id();
        using var mapping = await client.PostAsJsonAsync($"{ConsolidationRoot}/relations/{relationId}/mappings", new { mapping_type = "receivable_payable", account_a_id = Guid.NewGuid(), account_b_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.Created, mapping.StatusCode);
        var path = GroupPath(group, "/intercompany-reconciliation");

        var report = await client.ReadDataAsync($"{path}?fiscal_period_id={seed.January}");
        using var missingPeriod = await client.GetAtAsync(path);
        using var unknownPeriod = await client.GetAtAsync($"{path}?fiscal_period_id={Guid.NewGuid()}");
        using var badType = await client.GetAtAsync($"{path}?fiscal_period_id=nope");
        using var unknownGroup = await client.GetAtAsync(GroupPath(Guid.NewGuid().ToString(), $"/intercompany-reconciliation?fiscal_period_id={seed.January}"));
        var row = Assert.Single(report.GetProperty("rows").EnumerateArray());

        Assert.Equal((group, seed.January, "EUR", "2026-01-31", true), (report.GetProperty("group_id").GetString(), report.GetProperty("fiscal_period_id").GetString(), report.GetProperty("group_currency").GetString(), report.GetProperty("period_end").GetString(), report.GetProperty("is_reconciled").GetBoolean()));
        Assert.Equal((1, 0), (report.GetProperty("reconciled_count").GetInt32(), report.GetProperty("unreconciled_count").GetInt32()));
        Assert.Equal((relationId, "receivable_payable", "0.0000", "0.0000", "0.0000", true), (row.GetProperty("relation_id").GetString(), row.GetProperty("mapping_type").GetString(), row.GetProperty("balance_a").GetString(), row.GetProperty("balance_b").GetString(), row.GetProperty("difference").GetString(), row.GetProperty("is_reconciled").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingPeriod.StatusCode);
        Assert.Equal(Keys("fiscal_period_id"), await ErrorKeysAsync(missingPeriod));
        Assert.Equal(Keys("fiscal_period_id"), await ErrorKeysAsync(unknownPeriod));
        Assert.Equal(Keys("fiscal_period_id"), await ErrorKeysAsync(badType));
        Assert.Equal(HttpStatusCode.NotFound, unknownGroup.StatusCode);
    }

    [Fact]
    public async Task Runs_AreIsolatedBetweenTenants()
    {
        var (http, _, seed, mine) = await SetUpAsync("CrIsolation");
        using var client = http;
        var (otherHttp, other, otherSeed, theirs) = await SetUpAsync("CrIsolationOther");
        using var theirsClient = otherHttp;
        var theirRun = await theirsClient.CreateRunAsync(theirs, otherSeed.January);
        var myRun = await client.CreateRunAsync(mine, seed.January);
        var run = theirRun.Id();

        using var store = await client.PostAsJsonAsync(GroupPath(theirs, "/runs"), new { fiscal_period_id = seed.January });
        using var index = await client.GetAtAsync(GroupPath(theirs, "/runs"));
        using var reconciliation = await client.GetAtAsync(GroupPath(theirs, $"/intercompany-reconciliation?fiscal_period_id={seed.January}"));
        var reads = new List<HttpResponseMessage>();
        foreach (var suffix in new[] { string.Empty, "/balance-sheet", "/income-statement", "/trial-balance", "/goodwill-schedule", "/verify", $"/reclassified?scheme_id={Guid.NewGuid()}" })
        {
            reads.Add(await client.GetAtAsync($"{RunsRoot}/{run}{suffix}"));
        }

        using var delete = await client.DeleteAtAsync($"{RunsRoot}/{run}");
        using var lockRun = await client.PostAsJsonAsync($"{RunsRoot}/{run}/lock", new { });
        var mine404 = await client.ReadDataAsync(GroupPath(mine, "/runs"));
        var theirsStillThere = await theirsClient.ReadDataAsync(GroupPath(theirs, "/runs"));
        var theirsShown = await theirsClient.ReadDataAsync($"{RunsRoot}/{run}");

        Assert.All(reads, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.All(new[] { store, index, reconciliation, delete, lockRun }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(myRun.Id(), Assert.Single(mine404.EnumerateArray()).Id());
        Assert.Equal(run, Assert.Single(theirsStillThere.EnumerateArray()).Id());
        Assert.Equal("completed", theirsShown.GetProperty("status").GetString());
        Assert.NotEqual(other.Tenant, Guid.Empty);
        foreach (var response in reads)
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("CrAccess");
        await factory.UseEuroAccountingAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seed = await StatementsSeed.SeedAsync(owner);
        var group = await owner.CreateConsolidationGroupAsync("Access");
        _ = await owner.AddConsolidationMemberAsync(group, world.Tenant);
        var run = (await owner.CreateRunAsync(group, seed.January)).Id();
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var reads = new (string Path, HttpStatusCode ForReader)[]
        {
            (GroupPath(group, "/runs"), HttpStatusCode.OK),
            (GroupPath(group, $"/intercompany-reconciliation?fiscal_period_id={seed.January}"), HttpStatusCode.OK),
            ($"{RunsRoot}/{run}", HttpStatusCode.OK),
            ($"{RunsRoot}/{run}/balance-sheet", HttpStatusCode.OK),
            ($"{RunsRoot}/{run}/income-statement", HttpStatusCode.OK),
            ($"{RunsRoot}/{run}/trial-balance", HttpStatusCode.OK),
            ($"{RunsRoot}/{run}/goodwill-schedule", HttpStatusCode.OK),
            ($"{RunsRoot}/{run}/verify", HttpStatusCode.OK),
            ($"{RunsRoot}/{run}/reclassified", HttpStatusCode.UnprocessableEntity),
        };
        foreach (var (path, forReader) in reads)
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(forReader, readerRead.StatusCode);
        }

        var writes = new (HttpMethod Method, string Path)[]
        {
            (HttpMethod.Post, GroupPath(group, "/runs")),
            (HttpMethod.Delete, $"{RunsRoot}/{run}"),
            (HttpMethod.Post, $"{RunsRoot}/{run}/lock"),
        };
        foreach (var (method, path) in writes)
        {
            using var anonymousWrite = await SendEmptyAsync(anonymous, method, path);
            using var deniedWrite = await SendEmptyAsync(denied, method, path);
            using var readerWrite = await SendEmptyAsync(reader, method, path);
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

        foreach (var (method, path) in new (HttpMethod, string)[]
        {
            (HttpMethod.Post, GroupPath(id.ToString(), "/runs")),
            (HttpMethod.Delete, $"{RunsRoot}/{id}"),
            (HttpMethod.Post, $"{RunsRoot}/{id}/lock"),
        })
        {
            using var response = await SendEmptyAsync(client, method, path);
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    private static async Task<string> EmptyGroupAsync(HttpClient client, Guid tenant)
    {
        var group = await client.CreateConsolidationGroupAsync("Without acquisitions " + Guid.NewGuid().ToString("N"));
        _ = await client.AddConsolidationMemberAsync(group, tenant);
        return group;
    }

    private async Task<(HttpClient Client, LedgerWorld World, StatementsSeed Seed, string Group)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        await factory.UseEuroAccountingAsync(world);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seed = await StatementsSeed.SeedAsync(client);
        var group = await client.CreateConsolidationGroupAsync("Group " + label);
        _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
        return (client, world, seed, group);
    }
}

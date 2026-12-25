// <copyright file="IntercompanyRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsolidationRunSupport;
using static FatturaFacile.IntegrationTests.Support.IntercompanyTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the scope validation, the run workflow, the elimination journal and the manual adjustments.</summary>
/// <param name="factory">The application factory.</param>
public sealed class IntercompanyRunTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task ScopeValidation_AnswersForARunAndForAGroupPeriod()
    {
        var (http, group, period, runId, _, _, _) = await SetUpAsync("IcScope");
        using var client = http;

        var byRun = await DataAsync(await client.GetAtAsync($"{Root}/runs/{runId}/scope-validation"));
        var byGroup = await DataAsync(await client.GetAtAsync($"{Root}/groups/{group}/scope-validation?fiscal_period_id={period}"));
        using var noPeriod = await client.GetAtAsync($"{Root}/groups/{group}/scope-validation");
        using var unknown = await client.GetAtAsync($"{Root}/runs/{Guid.NewGuid()}/scope-validation");

        Assert.False(byRun.GetProperty("ready").GetBoolean());
        Assert.Equal(byRun.GetProperty("checks").GetArrayLength(), byGroup.GetProperty("checks").GetArrayLength());
        Assert.Equal("period_invalid", (await noPeriod.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Workflow_Advances_Locks_Reopens_AndKeepsTheManualAdjustments()
    {
        var (http, _, _, runId, _, _, _) = await SetUpAsync("IcFlow");
        using var client = http;
        var run = $"{Root}/runs/{runId}";

        var draft = await DataAsync(await client.GetAtAsync(run + "/workflow"));
        using var illegal = await client.PostAsJsonAsync(run + "/workflow/advance", new { to = "locked", expected_version = 1 });
        using var stale = await client.PostAsJsonAsync(run + "/workflow/advance", new { to = "calculating", expected_version = 9 });
        using var empty = await client.PostAsJsonAsync(run + "/workflow/advance", new { });
        _ = await client.PostIcAsync(run + "/workflow/advance", new { to = "calculating", expected_version = 1 });
        _ = await client.PostIcAsync(run + "/workflow/advance", new { to = "review", expected_version = 2 });
        var created = await client.PostIcAsync(run + "/manual-adjustments", Adjustment(10m, 10m), HttpStatusCode.Created);
        using var unbalanced = await client.PostAsJsonAsync(run + "/manual-adjustments", Adjustment(10m, 9m));
        using var badLines = await client.PostAsJsonAsync(run + "/manual-adjustments", new { reference = "ADJ", reason = "Year end correction", lines = new object[] { new { debit = "x" }, new { } } });
        var ledger = await DataAsync(await client.GetAtAsync(run + "/elimination-ledger?type=manual"));
        var listed = await DataAsync(await client.GetAtAsync(run + "/manual-adjustments"));
        var locked = await client.PostIcAsync(run + "/workflow/advance", new { to = "locked", expected_version = 3 });
        using var whileLocked = await client.PostAsJsonAsync(run + "/manual-adjustments", Adjustment(1m, 1m));
        using var noReason = await client.PostAsJsonAsync(run + "/reopen", new { expected_version = 4 });
        var reopened = await client.PostIcAsync(run + "/reopen", new { reason = "The auditor asked for it", expected_version = 4 });
        using var voided = await client.DeleteAsync(new Uri($"{Root}/manual-adjustments/{created.GetProperty("id").GetString()}", UriKind.Relative));
        using var again = await client.DeleteAsync(new Uri($"{Root}/manual-adjustments/{created.GetProperty("id").GetString()}", UriKind.Relative));

        Assert.Equal(("draft", 1), (draft.GetProperty("status").GetString(), draft.GetProperty("version").GetInt32()));
        Assert.Equal("illegal_transition", (await illegal.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("stale_version", (await stale.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal("10.0000", created.GetProperty("amount").GetString());
        Assert.Equal("adjustment_unbalanced", (await unbalanced.ReadJsonAsync()).GetProperty("code").GetString());
        var errors = await badLines.ReadJsonAsync();
        Assert.True(errors.HasError("lines.0.debit"));
        Assert.True(errors.HasError("lines.1.account_code"));
        Assert.Equal("manual", ledger.GetProperty("entries")[0].GetProperty("elimination_type").GetString());
        Assert.Equal("10.0000", ledger.GetProperty("totals_by_type").GetProperty("manual").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(("locked", 4), (locked.GetProperty("status").GetString(), locked.GetProperty("version").GetInt32()));
        Assert.Equal("run_locked", (await whileLocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("review", reopened.GetProperty("status").GetString());
        Assert.Equal(["advance", "advance", "lock", "reopen"], reopened.GetProperty("history").EnumerateArray().Select(e => e.GetProperty("action").GetString()));
        Assert.Equal(HttpStatusCode.OK, voided.StatusCode);
        Assert.Equal("adjustment_void", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Review_RefusesARunWhoseInputsChanged()
    {
        var (http, _, _, runId, _, cash, revenue) = await SetUpAsync("IcChanged");
        using var client = http;
        var path = $"{Root}/runs/{runId}/workflow/advance";
        _ = await client.PostIcAsync(path, new { to = "calculating", expected_version = 1 });
        await LedgerActivity.PostAsync(client, "2026-01-20", [new { account_id = cash, debit_amount = 50 }, new { account_id = revenue, credit_amount = 50 }]);

        using var response = await client.PostAsJsonAsync(path, new { to = "review", expected_version = 2 });

        Assert.Equal("inputs_changed", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Access_NeedsEveryEntity_AndTheWritePermission()
    {
        var (http, _, _, runId, readerEmail, _, _) = await SetUpAsync("IcRunAccess");
        using var client = http;
        using var reader = await factory.CreateBearerClientAsync(readerEmail);

        using var partial = await reader.GetAtAsync($"{Root}/runs/{runId}/workflow");
        using var write = await reader.PostAsJsonAsync($"{Root}/runs/{runId}/workflow/advance", new { to = "calculating", expected_version = 1 });

        Assert.Equal(HttpStatusCode.Forbidden, partial.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    private static object Adjustment(decimal debit, decimal credit) => new
    {
        reference = "ADJ-1",
        reason = "Year end correction",
        lines = new[]
        {
            new { account_code = "1000", account_type = "asset", debit, credit = 0m },
            new { account_code = "3000", account_type = "equity", debit = 0m, credit },
        },
    };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        using (response)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data").Clone();
        }
    }

    private async Task<(HttpClient Client, string Group, string Period, string Run, string ReaderEmail, string Cash, string Revenue)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seed = await StatementsSeed.SeedAsync(client);
        var group = await client.CreateConsolidationGroupAsync("Group " + label);
        _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        var run = await client.CreateRunAsync(group, seed.January);
        return (client, group, seed.January, run.GetProperty("id").GetString()!, world.ReaderEmail, seed.Cash, seed.Revenue);
    }
}

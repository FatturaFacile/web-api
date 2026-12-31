// <copyright file="FxHedgingPoolOperationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The daily sweeps, the sweep journal, the tree and the scalar statement of a cash pool.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingPoolOperationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root + "/cash-pools";
    private const string MasterIban = "DE89370400440532013000";
    private const string FirstIban = "IT60X0542811101000000123456";
    private const string SecondIban = "FR1420041010050500013M02606";
    private const string ThirdIban = "GB82WEST12345698765432";

    [Fact]
    public async Task Sweep_IsSimulated_Executed_AndRefusedWhenItRepeatsOrComesBeforeAMovement()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxSweepRun");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var scene = await OpenAsync(world, client, "IT", [Member(FirstIban, 1_000m), Member(SecondIban, -300m)]);
        var path = $"{Root}/{scene.Pool}/sweeps";

        using var simulated = await client.PostAsJsonAsync(path, new { sweep_date = "2030-01-10", simulate = true });
        var balancesAfterSimulation = (await factory.FxBalanceAsync(scene.Accounts[0]), await factory.FxBalanceAsync(scene.Accounts[1]));
        using var inactive = await client.PostAsJsonAsync(path, new { sweep_date = "2030-01-10" });
        using var activated = await Post(client, $"{Root}/{scene.Pool}/activate");
        using var executed = await client.PostAsJsonAsync(path, new { sweep_date = "2030-01-10" });
        using var repeated = await client.PostAsJsonAsync(path, new { sweep_date = "2030-01-10" });
        using var earlier = await client.PostAsJsonAsync(path, new { sweep_date = "2030-01-05" });
        using var later = await client.PostAsJsonAsync(path, new { sweep_date = "2030-01-11" });
        using var simulatedBefore = await client.PostAsJsonAsync(path, new { sweep_date = "2030-01-05", simulate = true });
        using var invalid = await client.PostAsJsonAsync(path, new { sweep_date = "someday" });

        var preview = (await simulated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, simulated.StatusCode);
        Assert.Equal((true, "simulated", JsonValueKind.Null, "physical_zero_balancing", "EUR", "2030-01-10"), (preview.GetProperty("simulated").GetBoolean(), Text(preview, "status"), preview.GetProperty("run_id").ValueKind, Text(preview, "pooling_type"), Text(preview, "currency"), Text(preview, "sweep_date")));
        var plan = preview.GetProperty("transfers").EnumerateArray().ToList();
        Assert.Equal((scene.Participants[0], 1_000m, 1_000m, 0m, "upstream", false, FirstIban), (Text(plan[0], "participant_id"), Num(plan[0], "balance_before"), Num(plan[0], "transfer_amount"), Num(plan[0], "balance_after"), Text(plan[0], "direction"), plan[0].GetProperty("is_virtual").GetBoolean(), Text(plan[0], "account_iban")));
        Assert.Equal((0m, 1_000m, 1_000m, 3m, 0.08m, "not_applicable"), (Num(plan[0], "intercompany_balance_before"), Num(plan[0], "intercompany_movement"), Num(plan[0], "intercompany_balance_after"), Num(plan[0], "applied_rate"), Num(plan[0], "daily_interest"), Text(plan[0], "safe_harbour_status")));
        Assert.Equal("it_no_safe_harbour", Text(plan[0].GetProperty("safe_harbour"), "message_code"));
        Assert.Equal((-300m, -300m, 0m, "downstream", -300m, 1m, -0.01m), (Num(plan[1], "balance_before"), Num(plan[1], "transfer_amount"), Num(plan[1], "balance_after"), Text(plan[1], "direction"), Num(plan[1], "intercompany_balance_after"), Num(plan[1], "applied_rate"), Num(plan[1], "daily_interest")));
        var totals = preview.GetProperty("totals");
        Assert.Equal((1_000m, 300m, 700m, 0m, 700m, 0.07m), (Num(totals, "upstream_total"), Num(totals, "downstream_total"), Num(totals, "net_to_master"), Num(totals, "master_balance_before"), Num(totals, "master_balance_after"), Num(totals, "daily_interest_net")));
        Assert.Equal(0, preview.GetProperty("safe_harbour_breaches").GetInt32());
        Assert.Equal((1_000m, -300m), balancesAfterSimulation);

        await AssertRule(inactive, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_not_active");
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        var done = (await executed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, executed.StatusCode);
        Assert.Equal(("executed", false), (Text(done, "status"), done.GetProperty("simulated").GetBoolean()));
        Assert.True(Guid.TryParse(Text(done, "run_id"), out _));
        Assert.Equal((0m, 0m, 700m), (await factory.FxBalanceAsync(scene.Accounts[0]), await factory.FxBalanceAsync(scene.Accounts[1]), await factory.FxBalanceAsync(scene.Master)));
        await AssertRule(repeated, HttpStatusCode.Conflict, "fx_hedging_sweep_already_executed");
        await AssertRule(earlier, HttpStatusCode.UnprocessableEntity, "fx_hedging_sweep_date_before_last_movement");

        var next = (await later.ReadJsonAsync()).GetProperty("data").GetProperty("transfers").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, later.StatusCode);
        Assert.Equal(("none", 0m, 1_000m, 1_000m, 0m), (Text(next[0], "direction"), Num(next[0], "transfer_amount"), Num(next[0], "intercompany_balance_before"), Num(next[0], "intercompany_balance_after"), Num(next[0], "intercompany_movement")));
        Assert.Equal(HttpStatusCode.OK, simulatedBefore.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("sweep_date");
    }

    [Fact]
    public async Task Journal_Tree_AndStatement_ShowThePositionsOfTheSweeps()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxSweepViews");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var scene = await OpenAsync(world, client, "IT", [Member(FirstIban, 1_000m), Member(SecondIban, -300m)]);
        var other = await OpenAsync(world, client, "IT", [Member(ThirdIban, 0m)], tag: "O", masterIban: "NL91ABNA0417164300");
        _ = await Post(client, $"{Root}/{scene.Pool}/activate");
        using var first = await client.PostAsJsonAsync($"{Root}/{scene.Pool}/sweeps", new { sweep_date = "2030-01-10" });
        using var second = await client.PostAsJsonAsync($"{Root}/{scene.Pool}/sweeps", new { sweep_date = "2030-01-11" });

        using var all = await reader.GetAtAsync($"{Root}/{scene.Pool}/sweeps");
        using var oneDay = await reader.GetAtAsync($"{Root}/{scene.Pool}/sweeps?date=2030-01-10");
        using var noDay = await reader.GetAtAsync($"{Root}/{scene.Pool}/sweeps?date=2031-01-10");
        using var badDay = await reader.GetAtAsync($"{Root}/{scene.Pool}/sweeps?date=someday");
        using var otherJournal = await reader.GetAtAsync($"{Root}/{other.Pool}/sweeps");
        using var unknownJournal = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}/sweeps");
        using var deniedJournal = await member.GetAtAsync($"{Root}/{scene.Pool}/sweeps");
        using var before = await reader.GetAtAsync($"{Root}/{scene.Pool}/tree?as_of=2030-01-09");
        using var tree = await reader.GetAtAsync($"{Root}/{scene.Pool}/tree?as_of=2030-01-10");
        using var today = await reader.GetAtAsync($"{Root}/{scene.Pool}/tree");
        using var badTree = await reader.GetAtAsync($"{Root}/{scene.Pool}/tree?as_of=never");
        using var unknownTree = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}/tree");
        using var deniedTree = await member.GetAtAsync($"{Root}/{scene.Pool}/tree");
        using var statements = await reader.GetAtAsync($"{Root}/{scene.Pool}/scalar-statement?from=2030-01-01&to=2030-01-31");
        using var single = await reader.GetAtAsync($"{Root}/{scene.Pool}/scalar-statement?from=2030-01-01&to=2030-01-31&participant_id={scene.Participants[1]}");
        using var foreignParticipant = await reader.GetAtAsync($"{Root}/{scene.Pool}/scalar-statement?from=2030-01-01&to=2030-01-31&participant_id={other.Participants[0]}");
        using var missingPeriod = await reader.GetAtAsync($"{Root}/{scene.Pool}/scalar-statement");
        using var reversed = await reader.GetAtAsync($"{Root}/{scene.Pool}/scalar-statement?from=2030-02-01&to=2030-01-01");
        using var badParticipant = await reader.GetAtAsync($"{Root}/{scene.Pool}/scalar-statement?from=2030-01-01&to=2030-01-31&participant_id=nobody");
        using var unknownStatement = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}/scalar-statement?from=2030-01-01&to=2030-01-31");
        using var deniedStatement = await member.GetAtAsync($"{Root}/{scene.Pool}/scalar-statement?from=2030-01-01&to=2030-01-31");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(4, rows.Count);
        Assert.Equal<IEnumerable<string>>(["2030-01-11", "2030-01-11", "2030-01-10", "2030-01-10"], rows.Select(r => Text(r, "sweep_date")));
        var executed = rows.Single(r => string.Equals(Text(r, "sweep_date"), "2030-01-10", StringComparison.Ordinal) && string.Equals(Text(r, "participant_id"), scene.Participants[0], StringComparison.Ordinal));
        Assert.Equal(("executed", "upstream", false, 1_000m, 0m, 3m, "not_applicable"), (Text(executed, "status"), Text(executed, "direction"), executed.GetProperty("is_virtual").GetBoolean(), Num(executed, "transfer_amount"), Num(executed, "balance_after"), Num(executed, "applied_rate"), Text(executed, "safe_harbour_status")));
        Assert.Equal(2, await TotalAsync(oneDay));
        Assert.Equal(0, await TotalAsync(noDay));
        (await badDay.ReadJsonAsync()).AssertErrors("date");
        Assert.Equal(0, await TotalAsync(otherJournal));
        Assert.Equal(HttpStatusCode.NotFound, unknownJournal.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedJournal.StatusCode);

        var empty = (await before.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0m, 0m), (Num(empty.GetProperty("root").GetProperty("children")[0], "intercompany_balance"), Num(empty.GetProperty("root").GetProperty("children")[1], "intercompany_balance")));
        var data = (await tree.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, tree.StatusCode);
        Assert.Equal(("2030-01-10", "POOL-0001", "active", "EUR", "physical_zero_balancing", 3m, 1m), (Text(data, "as_of"), Text(data.GetProperty("pool"), "pool_code"), Text(data.GetProperty("pool"), "status"), Text(data.GetProperty("pool"), "currency"), Text(data.GetProperty("pool"), "pooling_type"), Num(data.GetProperty("pool"), "lending_rate"), Num(data.GetProperty("pool"), "borrowing_rate")));
        var root = data.GetProperty("root");
        Assert.Equal((scene.Holding.ToString(), "HOLD Ltd", "IT", scene.Master.ToString(), MasterIban, 700m), (Text(root, "company_id"), Text(root, "company_name"), Text(root, "jurisdiction"), Text(root, "bank_account_id"), Text(root, "iban"), Num(root, "balance")));
        var children = root.GetProperty("children").EnumerateArray().ToList();
        Assert.Equal((scene.Participants[0], "SUB Ltd", "IT", FirstIban, 0m, 1_000m, true), (Text(children[0], "participant_id"), Text(children[0], "company_name"), Text(children[0], "jurisdiction"), Text(children[0], "iban"), Num(children[0], "balance"), Num(children[0], "intercompany_balance"), children[0].GetProperty("is_active").GetBoolean()));
        Assert.Equal((-300m, "not_applicable"), (Num(children[1], "intercompany_balance"), Text(children[1].GetProperty("safe_harbour"), "status")));
        var sums = data.GetProperty("totals");
        Assert.Equal((0m, 700m, 0), (Num(sums, "participants_balance"), Num(sums, "pool_balance"), sums.GetProperty("safe_harbour_breaches").GetInt32()));
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), Text((await today.ReadJsonAsync()).GetProperty("data"), "as_of"));
        (await badTree.ReadJsonAsync()).AssertErrors("as_of");
        Assert.Equal(HttpStatusCode.NotFound, unknownTree.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedTree.StatusCode);

        var lines = (await statements.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, lines.Count);
        var lender = lines[0];
        Assert.Equal((scene.Participants[0], "2030-01-01", "2030-01-31", "EUR", "act_360", 3m, 1m, 0m), (Text(lender, "participant_id"), Text(lender, "period_start"), Text(lender, "period_end"), Text(lender, "currency"), Text(lender, "day_count_convention"), Num(lender, "credit_rate"), Num(lender, "debit_rate"), Num(lender, "opening_balance")));
        var movement = Assert.Single(lender.GetProperty("movements").EnumerateArray());
        Assert.Equal(("2030-01-10", 1_000m, 1_000m, "sweep"), (Text(movement, "value_date"), Num(movement, "movement_amount"), Num(movement, "balance_after"), Text(movement, "entry_type")));
        var intervals = lender.GetProperty("intervals").EnumerateArray().ToList();
        Assert.Equal((2, 9, "none", 22, 220m, "credit"), (intervals.Count, intervals[0].GetProperty("days").GetInt32(), Text(intervals[0], "side"), intervals[1].GetProperty("days").GetInt32(), Num(intervals[1], "numbers"), Text(intervals[1], "side")));
        Assert.Equal((220m, 0m, 1.83m, 0m, 1.83m, 1_000m), (Num(lender, "creditor_numbers"), Num(lender, "debtor_numbers"), Num(lender, "credit_interest"), Num(lender, "debit_interest"), Num(lender, "net_interest"), Num(lender, "closing_balance")));
        var borrower = lines[1];
        Assert.Equal((0m, 66m, 0m, 0.18m, -0.18m, -300m), (Num(borrower, "creditor_numbers"), Num(borrower, "debtor_numbers"), Num(borrower, "credit_interest"), Num(borrower, "debit_interest"), Num(borrower, "net_interest"), Num(borrower, "closing_balance")));
        var chosen = (await single.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal((1, scene.Participants[1]), (chosen.Count, Text(chosen[0], "participant_id")));
        await AssertRule(foreignParticipant, HttpStatusCode.NotFound, "fx_hedging_participant_not_found");
        (await missingPeriod.ReadJsonAsync()).AssertErrors("from", "to");
        (await reversed.ReadJsonAsync()).AssertErrors("to");
        (await badParticipant.ReadJsonAsync()).AssertErrors("participant_id");
        Assert.Equal(HttpStatusCode.NotFound, unknownStatement.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedStatement.StatusCode);
    }

    [Fact]
    public async Task Sweep_FollowsTheStatusOfThePool_AndItsActiveParticipants()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxSweepStatus");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var scene = await OpenAsync(world, client, "IT", [Member(FirstIban, 500m)]);
        var path = $"{Root}/{scene.Pool}/sweeps";

        using var noParticipant = await client.PostAsJsonAsync($"{Root}/{(await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(scene.Holding, scene.Master))).Id()}/sweeps", new { simulate = true });
        _ = await Post(client, $"{Root}/{scene.Pool}/activate");
        using var readerRuns = await reader.PostAsJsonAsync(path, new { simulate = true });
        using var withoutBody = await Post(client, path);
        using var dormant = await client.PutAsJsonAsync($"{Root}/{scene.Pool}/participants/{scene.Participants[0]}", new { is_active = false });
        using var noActive = await client.PostAsJsonAsync(path, new { simulate = true });
        _ = await client.PutAsJsonAsync($"{Root}/{scene.Pool}/participants/{scene.Participants[0]}", new { is_active = true });
        using var suspended = await Post(client, $"{Root}/{scene.Pool}/suspend");
        using var suspendedRun = await client.PostAsJsonAsync(path, new { sweep_date = "2030-02-01" });
        using var suspendedPreview = await client.PostAsJsonAsync(path, new { sweep_date = "2030-02-01", simulate = true });
        using var closed = await Post(client, $"{Root}/{scene.Pool}/close");
        using var closedPreview = await client.PostAsJsonAsync(path, new { simulate = true });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/sweeps", new { simulate = true });

        await AssertRule(noParticipant, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_without_participants");
        Assert.Equal(HttpStatusCode.Forbidden, readerRuns.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withoutBody.StatusCode);
        Assert.Equal((false, "executed"), ((await withoutBody.ReadJsonAsync()).GetProperty("data").GetProperty("simulated").GetBoolean(), Text((await withoutBody.ReadJsonAsync()).GetProperty("data"), "status")));
        Assert.Equal(HttpStatusCode.OK, dormant.StatusCode);
        await AssertRule(noActive, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_without_participants");
        Assert.Equal(HttpStatusCode.OK, suspended.StatusCode);
        await AssertRule(suspendedRun, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_not_active");
        Assert.Equal(HttpStatusCode.OK, suspendedPreview.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        await AssertRule(closedPreview, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_not_active");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Sweep_PlansTheTargetBalancing_AndTheNotionalPooling()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxSweepPlans");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var target = await OpenAsync(
            world,
            client,
            "IT",
            [
                Member(FirstIban, 800m),
                Member(SecondIban, 200m, Extra(("target_floor", 100m), ("target_ceiling", 300m))),
                Member(ThirdIban, 50m, Extra(("target_floor", 100m), ("target_ceiling", 900m))),
            ],
            tag: "T",
            masterIban: MasterIban,
            poolChanges: [("pooling_type", "target_balancing"), ("target_balance_amount", 500m)]);
        var notional = await OpenAsync(
            world,
            client,
            "IT",
            [Member("ES9121000418450200051332", 1_000m), Member("AT611904300234573201", -400m)],
            tag: "N",
            masterIban: "NL91ABNA0417164300",
            poolChanges: [("pooling_type", "notional_pooling")]);
        _ = await Post(client, $"{Root}/{target.Pool}/activate");
        _ = await Post(client, $"{Root}/{notional.Pool}/activate");

        using var balancing = await client.PostAsJsonAsync($"{Root}/{target.Pool}/sweeps", new { sweep_date = "2030-02-01" });
        using var pooling = await client.PostAsJsonAsync($"{Root}/{notional.Pool}/sweeps", new { sweep_date = "2030-02-01" });

        var moves = (await balancing.ReadJsonAsync()).GetProperty("data");
        var transfers = moves.GetProperty("transfers").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, balancing.StatusCode);
        Assert.Equal<IEnumerable<decimal>>([300m, 0m, -450m], transfers.Select(t => Num(t, "transfer_amount")));
        Assert.Equal<IEnumerable<string>>(["upstream", "none", "downstream"], transfers.Select(t => Text(t, "direction")));
        Assert.Equal<IEnumerable<decimal>>([500m, 200m, 500m], transfers.Select(t => Num(t, "balance_after")));
        Assert.Equal((300m, 450m, -150m, -150m), (Num(moves.GetProperty("totals"), "upstream_total"), Num(moves.GetProperty("totals"), "downstream_total"), Num(moves.GetProperty("totals"), "net_to_master"), Num(moves.GetProperty("totals"), "master_balance_after")));
        Assert.Equal((500m, 200m, 500m, -150m), (await factory.FxBalanceAsync(target.Accounts[0]), await factory.FxBalanceAsync(target.Accounts[1]), await factory.FxBalanceAsync(target.Accounts[2]), await factory.FxBalanceAsync(target.Master)));

        var virtualMoves = (await pooling.ReadJsonAsync()).GetProperty("data");
        var positions = virtualMoves.GetProperty("transfers").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, pooling.StatusCode);
        Assert.All(positions, p => Assert.True(p.GetProperty("is_virtual").GetBoolean()));
        Assert.Equal<IEnumerable<string>>(["virtual", "virtual"], positions.Select(p => Text(p, "direction")));
        Assert.Equal<IEnumerable<decimal>>([1_000m, -400m], positions.Select(p => Num(p, "intercompany_balance_after")));
        Assert.Equal<IEnumerable<decimal>>([1_000m, -400m], positions.Select(p => Num(p, "balance_after")));
        Assert.Equal((600m, 0m, 0m), (Num(virtualMoves.GetProperty("totals"), "net_to_master"), Num(virtualMoves.GetProperty("totals"), "master_balance_before"), Num(virtualMoves.GetProperty("totals"), "master_balance_after")));
        Assert.Equal((1_000m, -400m, 0m), (await factory.FxBalanceAsync(notional.Accounts[0]), await factory.FxBalanceAsync(notional.Accounts[1]), await factory.FxBalanceAsync(notional.Master)));
    }

    [Fact]
    public async Task Sweep_RespectsTheSafeHarbourEnforcementOfThePool()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxSweepHarbour");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var scene = await OpenAsync(world, client, "CH", [Member(FirstIban, 1_000m)]);
        using var rate = await client.PostAsJsonAsync(FxHedgingTestSupport.Root + "/safe-harbour-rates", new { fiscal_year = 2030, currency = "EUR", direction = "loan_from_related", max_borrowing_rate = 2m, circular_reference = "ESTV test" });
        _ = await Post(client, $"{Root}/{scene.Pool}/activate");
        var path = $"{Root}/{scene.Pool}/sweeps";
        var findings = $"{FxHedgingTestSupport.Root}/compliance/findings?status=breach&subject_id={scene.Participants[0]}";

        using var blocking = await client.PutAsJsonAsync($"{Root}/{scene.Pool}", new { safe_harbour_enforcement = "block" });
        using var blocked = await client.PostAsJsonAsync(path, new { sweep_date = "2030-03-01" });
        var balanceAfterBlockedSweep = await factory.FxBalanceAsync(scene.Accounts[0]);
        using var preview = await client.PostAsJsonAsync(path, new { sweep_date = "2030-03-01", simulate = true });
        using var breaches = await reader.GetAtAsync(findings);
        using var warning = await client.PutAsJsonAsync($"{Root}/{scene.Pool}", new { safe_harbour_enforcement = "warn" });
        using var warned = await client.PostAsJsonAsync(path, new { sweep_date = "2030-03-01" });
        using var allBreaches = await reader.GetAtAsync(findings);

        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, blocking.StatusCode);
        await AssertRule(blocked, HttpStatusCode.UnprocessableEntity, "fx_hedging_safe_harbour_breach_blocked");
        Assert.Equal(1_000m, balanceAfterBlockedSweep);
        var shown = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, shown.GetProperty("safe_harbour_breaches").GetInt32());
        var rows = await SweepFindingsAsync(breaches);
        Assert.Equal<IEnumerable<bool>>([true], rows.Select(r => r.GetProperty("blocked").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, warning.StatusCode);
        var executed = (await warned.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, warned.StatusCode);
        var transfer = executed.GetProperty("transfers")[0];
        Assert.Equal(("breach", "safe_harbour_breach_max_borrowing", 1), (Text(transfer, "safe_harbour_status"), Text(transfer.GetProperty("safe_harbour"), "message_code"), executed.GetProperty("safe_harbour_breaches").GetInt32()));
        Assert.Equal<IEnumerable<bool>>([true, false], (await SweepFindingsAsync(allBreaches)).Select(r => r.GetProperty("blocked").GetBoolean()).Order().Reverse());
        Assert.Equal(0m, await factory.FxBalanceAsync(scene.Accounts[0]));
    }

    private static (string Iban, decimal Balance, IReadOnlyDictionary<string, object?>? Extra) Member(string iban, decimal balance, IReadOnlyDictionary<string, object?>? extra = null) => (iban, balance, extra);

    private static IReadOnlyDictionary<string, object?> Extra(params (string Key, object? Value)[] fields) =>
        fields.ToDictionary(f => f.Key, f => f.Value, StringComparer.Ordinal);

    private static async Task<List<JsonElement>> SweepFindingsAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Where(r => string.Equals(Text(r.GetProperty("detail"), "event"), "daily_sweep", StringComparison.Ordinal))];

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Num(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private static Task<HttpResponseMessage> Post(HttpClient client, string path) => client.PostAsync(new Uri(path, UriKind.Relative), content: null);

    private static async Task<int> TotalAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32();

    private static async Task AssertRule(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private async Task<Scene> OpenAsync(
        PurchasesWorld world,
        HttpClient client,
        string country,
        IReadOnlyList<(string Iban, decimal Balance, IReadOnlyDictionary<string, object?>? Extra)> accounts,
        string tag = "",
        string masterIban = MasterIban,
        params (string Key, object? Value)[] poolChanges)
    {
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD" + tag, country).ConfigureAwait(false);
        var subsidiary = await factory.AddFxCompanyInAsync(world.Tenant, "SUB" + tag, "IT").ConfigureAwait(false);
        var master = await factory.AddFxBankAccountAsync(world.Tenant, masterIban, "EUR").ConfigureAwait(false);
        var pool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master, poolChanges)).ConfigureAwait(false)).Id();
        var ids = new List<Guid>();
        var participants = new List<string>();
        foreach (var (iban, balance, extra) in accounts)
        {
            var account = await factory.AddFxBankAccountAsync(world.Tenant, iban, "EUR").ConfigureAwait(false);
            await factory.SetFxBalanceAsync(account, balance).ConfigureAwait(false);
            var body = new Dictionary<string, object?>(StringComparer.Ordinal) { ["subsidiary_company_id"] = subsidiary, ["subsidiary_bank_account_id"] = account };
            foreach (var (key, value) in extra ?? new Dictionary<string, object?>())
            {
                body[key] = value;
            }

            ids.Add(account);
            participants.Add((await client.CreateAsync($"{Root}/{pool}/participants", body).ConfigureAwait(false)).Id());
        }

        return new Scene(pool, holding, master, ids, participants);
    }

    private sealed record Scene(string Pool, Guid Holding, Guid Master, IReadOnlyList<Guid> Accounts, IReadOnlyList<string> Participants);
}

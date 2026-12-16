// <copyright file="AnalyticalRunsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The step-down cycle: preview, consolidation, reversal, the period lock and the two reports built on the apportioned ledger.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalRunsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Runs = "/api/v1/analytical/runs";
    private const string Schedules = "/api/v1/analytical/schedules";
    private const string Centers = "/api/v1/analytical/centers";
    private const string Entries = "/api/v1/analytical/entries";
    private const string Drivers = "/api/v1/analytical/drivers";
    private const string Reports = "/api/v1/analytical/reports";

    [Fact]
    public async Task Cycle_IsPreviewedConsolidatedReportedAndReversed()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnRun");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var aux = await Center(client, "AUX", category: "AUXILIARY");
        var a = await Center(client, "A");
        var b = await Center(client, "B");
        var profit = await Center(client, "P", type: "PROFIT_CENTER", category: "PROFIT");
        await Post(client, "2027-05-10", new { amount = 1000, cost_element_type = "FIXED_DIRECT", cost_center_id = aux });
        await Post(client, "2027-05-11", new { amount = 200, cost_element_type = "VARIABLE_DIRECT", cost_center_id = a });
        await Post(client, "2027-05-12", new { amount = 800, cost_element_type = "REVENUE", profit_center_id = profit });
        var driver = await SetValues(client, "AREA_SQM", "2027-05", (a, 60m), (b, 40m));
        var schedule = await Schedule(client, "Monthly", aux, driver);

        using var preview = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = schedule, period_key = "2027-05" });
        var run = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, preview.StatusCode);
        Assert.Equal(("PREVIEW", "2027-05", "2027-05-01", "2027-05-31", 1000m, 1000m, 0m), (Text(run, "status"), Text(run, "period_key"), Text(run, "period_start"), Text(run, "period_end"), Dec(run, "total_pool"), Dec(run, "total_allocated"), Dec(run, "total_unallocated")));
        var step = run.GetProperty("steps")[0];
        Assert.Equal(("EXECUTED", 1000m, 1000m, 100m), (Text(step, "status"), Dec(step, "pool_amount"), Dec(step, "allocated_amount"), Dec(step, "driver_total")));
        var shares = run.GetProperty("allocations").EnumerateArray().ToDictionary(x => Text(x, "target_center_id"), x => Dec(x, "allocated_amount"));
        Assert.Equal(600m, shares[a]);
        Assert.Equal(400m, shares[b]);
        Assert.Equal(0.6m, run.GetProperty("allocations").EnumerateArray().First(x => string.Equals(Text(x, "target_center_id"), a, StringComparison.Ordinal)).GetProperty("share_ratio").GetDecimal());
        Assert.Equal(0, run.GetProperty("warnings").GetArrayLength());

        using var again = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = schedule, period_key = "2027-05" });
        var replaced = (await again.ReadJsonAsync()).GetProperty("data");
        using var previews = await reader.GetAtAsync($"{Runs}?status=PREVIEW&period_key=2027-05&apportionment_schedule_id={schedule}");
        using var none = await reader.GetAtAsync($"{Runs}?status=REVERSED");
        using var badSchedule = await reader.GetAtAsync($"{Runs}?apportionment_schedule_id=nope");
        using var values = await reader.GetAtAsync($"{Runs}?grid_values=status");
        using var shown = await reader.GetAtAsync($"{Runs}/{replaced.Id()}");
        using var oldGone = await reader.GetAtAsync($"{Runs}/{run.Id()}");
        var listed = (await previews.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Assert.Single(listed);
        Assert.Equal(replaced.Id(), listed[0].Id());
        Assert.Equal(JsonValueKind.Null, listed[0].GetProperty("steps").ValueKind);
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await badSchedule.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("allocations").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, oldGone.StatusCode);

        using var reverseEarly = await client.PostAsJsonAsync($"{Runs}/{replaced.Id()}/reverse", new { });
        await AssertRule(reverseEarly, "analytical_run_not_consolidated");
        using var consolidated = await client.PostAsJsonAsync($"{Runs}/{replaced.Id()}/consolidate", new { });
        var done = (await consolidated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, consolidated.StatusCode);
        Assert.Equal((replaced.Id(), "CONSOLIDATED"), (done.Id(), Text(done, "status")));
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("consolidated_at").ValueKind);
        var entryIds = done.GetProperty("allocations").EnumerateArray().Select(x => Text(x, "analytical_entry_id")).ToList();
        Assert.Equal(2, entryIds.Distinct(StringComparer.Ordinal).Count());

        using var posted = await reader.GetAtAsync($"{Entries}?apportionment_run_id={replaced.Id()}&entry_type=STEP_DOWN_APPORTIONMENT");
        var entries = (await posted.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, entries.Count);
        var lines = entries[0].GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(2, lines.Count);
        Assert.Equal(0m, lines.Sum(l => l.GetProperty("amount").GetDecimal()));
        Assert.All(lines, l => Assert.Equal(("INDIRECT_AUXILIARY", "APPORTIONMENT"), (Text(l, "cost_element_type"), Text(l, "derivation_source"))));

        using var secondConsolidation = await client.PostAsJsonAsync($"{Runs}/{replaced.Id()}/consolidate", new { });
        await AssertRule(secondConsolidation, "analytical_run_not_preview");
        using var third = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = schedule, period_key = "2027-05" });
        var thirdId = (await third.ReadJsonAsync()).GetProperty("data").Id();
        using var duplicate = await client.PostAsJsonAsync($"{Runs}/{thirdId}/consolidate", new { });
        await AssertRule(duplicate, "analytical_run_already_consolidated");
        using var locked = await client.PostAsJsonAsync(Entries, new { posting_date = "2027-05-20", lines = new object[] { new { amount = 1, cost_element_type = "FIXED_DIRECT", cost_center_id = a } } });
        await AssertRule(locked, "analytical_period_consolidated");
        using var centerInUse = await client.DeleteAtAsync($"{Centers}/{b}");
        await AssertRule(centerInUse, "analytical_center_in_use");

        using var margin = await reader.GetAtAsync($"{Reports}/contribution-margin?group_by=cost_center");
        var statement = (await margin.ReadJsonAsync()).GetProperty("data");
        var total = statement.GetProperty("statement");
        Assert.Equal(HttpStatusCode.OK, margin.StatusCode);
        Assert.Equal((800m, 200m, 600m, 75m, 1000m, -400m, -50m, 0m, 0m, -400m, -50m), (Dec(total, "operating_revenues"), Dec(total, "direct_variable_costs"), Dec(total, "contribution_margin_1"), Dec(total, "contribution_margin_1_pct"), Dec(total, "direct_fixed_costs"), Dec(total, "contribution_margin_2"), Dec(total, "contribution_margin_2_pct"), Dec(total, "indirect_costs"), Dec(total, "apportioned_costs"), Dec(total, "operating_result"), Dec(total, "operating_result_pct")));
        var breakdown = statement.GetProperty("breakdown").EnumerateArray().ToDictionary(x => Text(x, "id"));
        Assert.Equal(3, breakdown.Count);
        Assert.Equal(("cost_center", -1000m, 600m), (Text(breakdown[aux], "dimension"), Dec(breakdown[aux], "apportioned_costs"), Dec(breakdown[a], "apportioned_costs")));
        Assert.Equal(-800m, Dec(breakdown[a], "operating_result"));

        using var comparison = await reader.GetAtAsync($"{Reports}/direct-vs-apportioned");
        var report = (await comparison.ReadJsonAsync()).GetProperty("data");
        var rows = report.GetProperty("rows").EnumerateArray().ToDictionary(x => Text(x, "code"));
        Assert.Equal((1200m, 1000m, 1000m, 1200m), (Dec(report.GetProperty("totals"), "direct_cost"), Dec(report.GetProperty("totals"), "apportioned_in"), Dec(report.GetProperty("totals"), "apportioned_out"), Dec(report.GetProperty("totals"), "net_cost")));
        Assert.Equal((1000m, 1000m, 0m, 0m, -100m), (Dec(rows["AUX"], "direct_cost"), Dec(rows["AUX"], "apportioned_out"), Dec(rows["AUX"], "net_cost"), Dec(rows["AUX"], "share_pct"), Dec(rows["AUX"], "variance_pct")));
        Assert.Equal((200m, 600m, 800m, 600m, 66.67m, 300m), (Dec(rows["A"], "direct_cost"), Dec(rows["A"], "apportioned_in"), Dec(rows["A"], "net_cost"), Dec(rows["A"], "variance"), Dec(rows["A"], "share_pct"), Dec(rows["A"], "variance_pct")));
        Assert.Equal((400m, 33.33m), (Dec(rows["B"], "net_cost"), Dec(rows["B"], "share_pct")));
        Assert.False(rows.ContainsKey("P"));

        using var scoped = await reader.GetAtAsync($"{Reports}/direct-vs-apportioned?center_id={a}&from=2027-05-01&to=2027-05-31&include_descendants=true");
        Assert.Equal(["A"], (await scoped.ReadJsonAsync()).GetProperty("data").GetProperty("rows").EnumerateArray().Select(r => Text(r, "code")));
        using var filtered = await reader.GetAtAsync($"{Reports}/contribution-margin?from=2027-05-11&to=2027-05-12&cost_center_id={a}&include_descendants=1&project_id={Guid.NewGuid()}&product_line_id={Guid.NewGuid()}");
        Assert.Equal(0m, Dec((await filtered.ReadJsonAsync()).GetProperty("data").GetProperty("statement"), "operating_revenues"));
        using var byProfit = await reader.GetAtAsync($"{Reports}/contribution-margin?profit_center_id={profit}&group_by=profit_center");
        var profitReport = (await byProfit.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((800m, 1), (Dec(profitReport.GetProperty("statement"), "operating_revenues"), profitReport.GetProperty("breakdown").GetArrayLength()));
        using var byProject = await reader.GetAtAsync($"{Reports}/contribution-margin?group_by=project");
        using var byLine = await reader.GetAtAsync($"{Reports}/contribution-margin?group_by=product_line&format=json");
        Assert.Empty((await byProject.ReadJsonAsync()).GetProperty("data").GetProperty("breakdown").EnumerateArray());
        Assert.Empty((await byLine.ReadJsonAsync()).GetProperty("data").GetProperty("breakdown").EnumerateArray());

        using var marginCsv = await reader.GetAtAsync($"{Reports}/contribution-margin?format=csv");
        using var comparisonCsv = await reader.GetAtAsync($"{Reports}/direct-vs-apportioned?format=csv");
        var marginText = await marginCsv.Content.ReadAsStringAsync();
        var comparisonText = await comparisonCsv.Content.ReadAsStringAsync();
        Assert.Equal("text/csv", marginCsv.Content.Headers.ContentType!.MediaType);
        Assert.Equal("contribution-margin.csv", marginCsv.Content.Headers.ContentDisposition!.FileName!.Trim('"'));
        Assert.Contains("operating_revenues,800.00,100.00", marginText, StringComparison.Ordinal);
        Assert.Contains("contribution_margin_1,600.00,75.00", marginText, StringComparison.Ordinal);
        Assert.StartsWith("code,name,direct_cost,apportioned_in,apportioned_out,net_cost,variance,share_pct", comparisonText, StringComparison.Ordinal);
        Assert.Contains("direct-vs-apportioned.csv", comparisonCsv.Content.Headers.ContentDisposition!.FileName, StringComparison.Ordinal);

        using var reversed = await client.PostAsJsonAsync($"{Runs}/{replaced.Id()}/reverse", new { reason = "Redo" });
        var undone = (await reversed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, reversed.StatusCode);
        Assert.Equal(("REVERSED", "Redo"), (Text(undone, "status"), Text(undone, "reversal_reason")));
        using var reversals = await reader.GetAtAsync($"{Entries}?apportionment_run_id={replaced.Id()}&entry_type=REVERSAL");
        Assert.Equal(2, (await reversals.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        using var reversedAgain = await client.PostAsJsonAsync($"{Runs}/{replaced.Id()}/reverse", new { });
        await AssertRule(reversedAgain, "analytical_run_not_consolidated");
        using var unlocked = await client.PostAsJsonAsync(Entries, new { posting_date = "2027-05-20", lines = new object[] { new { amount = 1, cost_element_type = "FIXED_DIRECT", cost_center_id = a } } });
        Assert.Equal(HttpStatusCode.Created, unlocked.StatusCode);
        using var afterReversal = await reader.GetAtAsync($"{Reports}/direct-vs-apportioned");
        var afterRows = (await afterReversal.ReadJsonAsync()).GetProperty("data").GetProperty("rows").EnumerateArray().ToDictionary(x => Text(x, "code"));
        Assert.Equal((0m, 201m), (Dec(afterRows["A"], "apportioned_in"), Dec(afterRows["A"], "net_cost")));
    }

    [Fact]
    public async Task Cascade_FollowsFixedPercentagesFiltersAndWarnings()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnRunFixed");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var aux = await Center(client, "AUX", category: "AUXILIARY");
        var mid = await Center(client, "MID", category: "AUXILIARY");
        var a = await Center(client, "A");
        var b = await Center(client, "B");
        var empty = await Center(client, "EMPTY");
        await Post(client, "2027-06-05", new { amount = 100, cost_element_type = "FIXED_DIRECT", cost_center_id = aux });
        var driver = await SetValues(client, "HEADCOUNT_FTE", "2027-06", (a, 1m), (b, 1m), (aux, 5m));
        using var created = await client.PostAsJsonAsync(Schedules, new
        {
            name = "Cascade",
            steps = new object[]
            {
                new { step_order = 1, source_center_id = aux, driver_type = "FIXED_PERCENTAGE", fixed_weights_json = new Dictionary<string, decimal> { [mid] = 33.3333m, [a] = 66.6667m } },
                new { step_order = 2, source_center_id = mid, driver_type = "HEADCOUNT_FTE", allocation_driver_id = driver, target_filter_json = new { center_ids = new[] { a, b }, categories = new[] { "PRODUCTION" } } },
                new { step_order = 3, source_center_id = empty, driver_type = "AREA_SQM" },
            },
        });
        var schedule = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var preview = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = schedule, period_key = "2027-06" });
        var run = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, preview.StatusCode);
        var steps = run.GetProperty("steps").EnumerateArray().ToList();
        Assert.Equal(["EXECUTED", "EXECUTED", "SKIPPED"], steps.Select(s => Text(s, "status")));
        Assert.Equal([100m, 33.33m, 0m], steps.Select(s => Dec(s, "pool_amount")));
        var allocations = run.GetProperty("allocations").EnumerateArray().ToList();
        Assert.Equal(4, allocations.Count);
        Assert.Equal(66.67m, Dec(allocations.First(x => string.Equals(Text(x, "target_center_id"), a, StringComparison.Ordinal) && Dec(x, "driver_total") == 100m), "allocated_amount"));
        var warnings = run.GetProperty("warnings").EnumerateArray().Select(w => Text(w, "code")).ToList();
        Assert.Equal(["CLOSED_RECEIVER_EXCLUDED", "EMPTY_POOL"], warnings.Order(StringComparer.Ordinal));
        Assert.Equal(["EMPTY_POOL"], steps[2].GetProperty("warnings").EnumerateArray().Select(w => Text(w, "code")));
        Assert.Equal((133.33m, 133.33m), (Dec(run, "total_pool"), Dec(run, "total_allocated")));

        using var consolidated = await client.PostAsJsonAsync($"{Runs}/{run.Id()}/consolidate", new { });
        Assert.Equal(HttpStatusCode.OK, consolidated.StatusCode);
    }

    [Fact]
    public async Task Cycle_IsRefused_WhenThereIsNothingToApportionOrTheRulesBreak()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnRunRefuse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var a = await Center(client, "A");
        var b = await Center(client, "B");
        var schedule = await Schedule(client, "Empty", a, driver: null);
        using var back = await client.PostAsJsonAsync(Schedules, new
        {
            name = "Back",
            steps = new object[]
            {
                new { step_order = 1, source_center_id = a, driver_type = "FIXED_PERCENTAGE", fixed_weights_json = new Dictionary<string, decimal> { [b] = 100m } },
                new { step_order = 2, source_center_id = b, driver_type = "FIXED_PERCENTAGE", fixed_weights_json = new Dictionary<string, decimal> { [a] = 100m } },
            },
        });
        var backId = (await back.ReadJsonAsync()).GetProperty("data").Id();
        await Post(client, "2027-07-01", new { amount = 10, cost_element_type = "FIXED_DIRECT", cost_center_id = a });

        using var nothing = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = schedule, period_key = "2027-08" });
        var preview = (await nothing.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, nothing.StatusCode);
        Assert.Equal(["EMPTY_POOL"], preview.GetProperty("warnings").EnumerateArray().Select(w => Text(w, "code")));
        using var empty = await client.PostAsJsonAsync($"{Runs}/{preview.Id()}/consolidate", new { });
        await AssertRule(empty, "analytical_run_nothing_to_apportion");
        using var unassigned = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = schedule, period_key = "2027-07" });
        var noReceivers = (await unassigned.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((10m, 0m, 10m), (Dec(noReceivers, "total_pool"), Dec(noReceivers, "total_allocated"), Dec(noReceivers, "total_unallocated")));
        Assert.Equal(["ZERO_DRIVER_TOTAL"], noReceivers.GetProperty("warnings").EnumerateArray().Select(w => Text(w, "code")));
        using var flowsBack = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = backId, period_key = "2027-07" });
        await AssertRule(flowsBack, "analytical_run_fixed_target_closed");

        using var invalid = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = Guid.NewGuid(), period_key = "2027-13" });
        using var missing = await client.PostAsJsonAsync($"{Runs}/preview", new { });
        using var wrongTypes = await client.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = "x", period_key = 5 });
        using var tooLong = await client.PostAsJsonAsync($"{Runs}/{preview.Id()}/reverse", new { reason = new string('r', 256) });
        using var readerPreviews = await reader.PostAsJsonAsync($"{Runs}/preview", new { schedule_id = schedule, period_key = "2027-07" });
        using var readerConsolidates = await reader.PostAsJsonAsync($"{Runs}/{preview.Id()}/consolidate", new { });
        using var unknownConsolidate = await client.PostAsJsonAsync($"{Runs}/{Guid.NewGuid()}/consolidate", new { });
        using var unknownReverse = await client.PostAsJsonAsync($"{Runs}/{Guid.NewGuid()}/reverse", new { });
        using var noBody = await client.PostAsync($"{Runs}/{preview.Id()}/reverse", new ByteArrayContent([]));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("schedule_id", "period_key");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        (await missing.ReadJsonAsync()).AssertErrors("schedule_id", "period_key");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("schedule_id", "period_key");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        (await tooLong.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.Forbidden, readerPreviews.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerConsolidates.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownConsolidate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReverse.StatusCode);
        await AssertRule(noBody, "analytical_run_not_consolidated");
    }

    [Fact]
    public async Task Reports_AreRefused_WhenTheFiltersAreWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnReportForm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var margin = await client.GetAtAsync($"{Reports}/contribution-margin?from=2027-02-30&to=2027-01-01&cost_center_id=nope&profit_center_id={Guid.NewGuid()}&project_id=x&product_line_id=y&include_descendants=maybe&group_by=team&format=xml");
        using var comparison = await client.GetAtAsync($"{Reports}/direct-vs-apportioned?from=2027-03-01&to=2027-02-01&center_id={Guid.NewGuid()}");
        using var forbidden = await member.GetAtAsync($"{Reports}/direct-vs-apportioned");
        using var empty = await client.GetAtAsync($"{Reports}/contribution-margin");
        using var emptyComparison = await client.GetAtAsync($"{Reports}/direct-vs-apportioned?include_descendants=true");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, margin.StatusCode);
        (await margin.ReadJsonAsync()).AssertErrors("from", "cost_center_id", "profit_center_id", "project_id", "product_line_id", "include_descendants", "group_by", "format");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, comparison.StatusCode);
        (await comparison.ReadJsonAsync()).AssertErrors("to", "center_id");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(0m, Dec((await empty.ReadJsonAsync()).GetProperty("data").GetProperty("statement"), "operating_revenues"));
        Assert.Empty((await emptyComparison.ReadJsonAsync()).GetProperty("data").GetProperty("rows").EnumerateArray());
    }

    private static async Task AssertRule(HttpResponseMessage response, string code)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).RuleCode());
    }

    private static async Task<string> Center(HttpClient client, string code, string type = "COST_CENTER", string category = "PRODUCTION")
    {
        using var response = await client.PostAsJsonAsync(Centers, AnalyticalCentersTests.Body(code, type: type, category: category));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task Post(HttpClient client, string date, object line)
    {
        using var response = await client.PostAsJsonAsync(Entries, new { posting_date = date, lines = new[] { line } });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static async Task<string> SetValues(HttpClient client, string code, string period, params (string Center, decimal Value)[] rows)
    {
        using var listed = await client.GetAtAsync(Drivers);
        var driver = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().First(d => string.Equals(d.GetProperty("code").GetString(), code, StringComparison.Ordinal)).Id();
        using var saved = await client.PutAsJsonAsync($"{Drivers}/{driver}/values", new { period_key = period, values = rows.Select(r => new { analytical_center_id = r.Center, value = r.Value }).ToArray() });
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        return driver;
    }

    private static async Task<string> Schedule(HttpClient client, string name, string source, string? driver)
    {
        using var response = await client.PostAsJsonAsync(Schedules, new { name, steps = new object[] { new { step_order = 1, source_center_id = source, driver_type = "AREA_SQM", allocation_driver_id = driver } } });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Dec(JsonElement row, string name) => row.GetProperty(name).GetDecimal();
}

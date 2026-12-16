// <copyright file="FxHedgingLiquidationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The quarterly liquidation of the intercompany interest of a cash pool.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingLiquidationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root + "/cash-pools";
    private const string MasterIban = "DE89370400440532013000";
    private const string FirstIban = "IT60X0542811101000000123456";
    private const string SecondIban = "FR1420041010050500013M02606";

    [Fact]
    public async Task Liquidation_IsSimulated_Posted_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxLiqPost");
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2030, 2030);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var scene = await OpenAsync(world, client, "IT");
        var path = $"{Root}/{scene.Pool}/liquidations";

        using var simulated = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1, simulate = true });
        using var unmapped = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1 });
        var income = await factory.AddFxAccountAsync(world.Tenant, "INC1");
        var expense = await factory.AddFxAccountAsync(world.Tenant, "EXP1");
        using var mapped = await client.PutAsJsonAsync(FxHedgingTestSupport.Root + "/account-mappings", new { mappings = new[] { new { role = "interest_income_intercompany", account_id = income }, new { role = "interest_expense_intercompany", account_id = expense } } });
        using var posted = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1 });
        using var again = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1 });
        using var earlier = await client.PostAsJsonAsync(path, new { year = 2029, quarter = 4 });
        using var quiet = await client.PostAsJsonAsync(path, new { year = 2029, quarter = 1, simulate = true });
        using var listed = await reader.GetAtAsync(path);
        using var unknownList = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}/liquidations");
        using var deniedList = await member.GetAtAsync(path);
        using var tree = await reader.GetAtAsync($"{Root}/{scene.Pool}/tree?as_of=2030-04-01");

        var preview = (await simulated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, simulated.StatusCode);
        Assert.Equal((true, "simulated", JsonValueKind.Null, JsonValueKind.Null, 2030, 1, "2030-01-01", "2030-03-31", "EUR"), (preview.GetProperty("simulated").GetBoolean(), Text(preview, "status"), preview.GetProperty("liquidation_id").ValueKind, preview.GetProperty("journal_entry_id").ValueKind, preview.GetProperty("year").GetInt32(), preview.GetProperty("quarter").GetInt32(), Text(preview, "period_start"), Text(preview, "period_end"), Text(preview, "currency")));
        var notes = preview.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal((scene.Participants[0], "credit_note", "ICN-POOL-0001-2030Q1-01", 810m, 0m, 3m, 1m, 6.75m, 0m, 6.75m), (Text(notes[0], "participant_id"), Text(notes[0], "note_type"), Text(notes[0], "note_number"), Num(notes[0], "creditor_numbers"), Num(notes[0], "debtor_numbers"), Num(notes[0], "credit_rate"), Num(notes[0], "debit_rate"), Num(notes[0], "credit_interest"), Num(notes[0], "debit_interest"), Num(notes[0], "net_interest")));
        Assert.Equal((scene.Participants[1], "debit_note", "ICN-POOL-0001-2030Q1-02", 0m, 243m, 0m, 0.68m, -0.68m), (Text(notes[1], "participant_id"), Text(notes[1], "note_type"), Text(notes[1], "note_number"), Num(notes[1], "creditor_numbers"), Num(notes[1], "debtor_numbers"), Num(notes[1], "credit_interest"), Num(notes[1], "debit_interest"), Num(notes[1], "net_interest")));
        var intervals = notes[0].GetProperty("intervals").EnumerateArray().ToList();
        Assert.Equal((2, 9, 81, 810m, "credit"), (intervals.Count, intervals[0].GetProperty("days").GetInt32(), intervals[1].GetProperty("days").GetInt32(), Num(intervals[1], "numbers"), Text(intervals[1], "side")));
        Assert.Equal((0m, 0m, "it_interest_resident_no_withholding", "not_applicable"), (Num(notes[0].GetProperty("withholding_tax"), "rate_percent"), Num(notes[1].GetProperty("withholding_tax"), "amount"), Text(notes[1].GetProperty("withholding_tax"), "basis_code"), Text(notes[0], "safe_harbour_status")));
        Assert.Equal<IEnumerable<string>>(["lending"], notes[0].GetProperty("safe_harbour").EnumerateObject().Select(p => p.Name));
        Assert.Equal<IEnumerable<string>>(["borrowing"], notes[1].GetProperty("safe_harbour").EnumerateObject().Select(p => p.Name));
        Assert.Equal((6.75m, 0.68m, 6.07m, 0), (Num(preview.GetProperty("totals"), "credit_interest"), Num(preview.GetProperty("totals"), "debit_interest"), Num(preview.GetProperty("totals"), "net_interest"), preview.GetProperty("safe_harbour_breaches").GetInt32()));

        await AssertRule(unmapped, HttpStatusCode.UnprocessableEntity, "fx_hedging_account_mapping_missing");
        Assert.Equal(HttpStatusCode.OK, mapped.StatusCode);
        var done = (await posted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.Equal(("posted", false), (Text(done, "status"), done.GetProperty("simulated").GetBoolean()));
        Assert.True(await factory.FxJournalExistsAsync(Text(done, "journal_entry_id")));
        await AssertRule(again, HttpStatusCode.Conflict, "fx_hedging_liquidation_already_posted");
        await AssertRule(earlier, HttpStatusCode.UnprocessableEntity, "fx_hedging_liquidation_before_last_movement");
        await AssertRule(quiet, HttpStatusCode.UnprocessableEntity, "fx_hedging_liquidation_nothing_to_settle");

        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var liquidation = Assert.Single(rows);
        Assert.Equal((Text(done, "liquidation_id"), 2030, 1, "posted", 6.75m, 0.68m, 0), (liquidation.Id(), liquidation.GetProperty("fiscal_year").GetInt32(), liquidation.GetProperty("quarter").GetInt32(), Text(liquidation, "status"), Num(liquidation, "total_credit_interest"), Num(liquidation, "total_debit_interest"), liquidation.GetProperty("safe_harbour_breaches").GetInt32()));
        Assert.Equal((Text(done, "journal_entry_id"), JsonValueKind.String), (Text(liquidation, "journal_entry_id"), liquidation.GetProperty("posted_at").ValueKind));
        var saved = liquidation.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal<IEnumerable<string>>(["ICN-POOL-0001-2030Q1-01", "ICN-POOL-0001-2030Q1-02"], saved.Select(l => Text(l, "note_number")));
        Assert.Equal((6.75m, 0m, "credit_note", "not_applicable"), (Num(saved[0], "net_interest"), Num(saved[0], "withholding_tax_amount"), Text(saved[0], "note_type"), Text(saved[0], "safe_harbour_status")));
        Assert.Equal("not_applicable", Text(saved[0].GetProperty("safe_harbour_detail").GetProperty("lending"), "status"));
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        var children = (await tree.ReadJsonAsync()).GetProperty("data").GetProperty("root").GetProperty("children").EnumerateArray().ToList();
        Assert.Equal<IEnumerable<decimal>>([1_006.75m, -300.68m], children.Select(c => Num(c, "intercompany_balance")));
    }

    [Fact]
    public async Task Liquidation_IsRefused_WhenTheRequestOrThePoolIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxLiqRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var scene = await OpenAsync(world, client, "IT");
        var path = $"{Root}/{scene.Pool}/liquidations";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var noBody = await Post(client, path);
        using var range = await client.PostAsJsonAsync(path, new { year = 1999, quarter = 5 });
        using var wrongTypes = await client.PostAsJsonAsync(path, new { year = "soon", quarter = "first" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/liquidations", new { year = 2030, quarter = 1 });
        using var readerRuns = await reader.PostAsJsonAsync(path, new { year = 2030, quarter = 1 });
        var ledger = await factory.AddFxAccountAsync(world.Tenant, "INC2");
        using var mapped = await client.PutAsJsonAsync(FxHedgingTestSupport.Root + "/account-mappings", new { mappings = new[] { new { role = "interest_income_intercompany", account_id = ledger }, new { role = "interest_expense_intercompany", account_id = ledger } } });
        await factory.SetFxParticipantAccountAsync(Guid.Parse(scene.Participants[0]), account: null);
        using var missingAccount = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1 });

        (await empty.ReadJsonAsync()).AssertErrors("year", "quarter");
        (await noBody.ReadJsonAsync()).AssertErrors("year", "quarter");
        (await range.ReadJsonAsync()).AssertErrors("year", "quarter");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("year", "quarter");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRuns.StatusCode);
        Assert.Equal(HttpStatusCode.OK, mapped.StatusCode);
        await AssertRule(missingAccount, HttpStatusCode.UnprocessableEntity, "fx_hedging_intercompany_account_missing");
    }

    [Fact]
    public async Task Liquidation_ChecksTheSafeHarbour_AndKeepsTheAuditTrail()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxLiqHarbour");
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2030, 2030);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var scene = await OpenAsync(world, client, "CH", onlyFirst: true);
        var path = $"{Root}/{scene.Pool}/liquidations";
        var findings = $"{FxHedgingTestSupport.Root}/compliance/findings?status=breach&subject_id={scene.Participants[0]}";
        var income = await factory.AddFxAccountAsync(world.Tenant, "INC3");
        var expense = await factory.AddFxAccountAsync(world.Tenant, "EXP3");
        using var mapped = await client.PutAsJsonAsync(FxHedgingTestSupport.Root + "/account-mappings", new { mappings = new[] { new { role = "interest_income_intercompany", account_id = income }, new { role = "interest_expense_intercompany", account_id = expense } } });
        using var rate = await client.PostAsJsonAsync(FxHedgingTestSupport.Root + "/safe-harbour-rates", new { fiscal_year = 2030, currency = "EUR", direction = "loan_from_related", max_borrowing_rate = 2m });

        using var preview = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1, simulate = true, block_on_breach = true });
        using var blocked = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1, block_on_breach = true });
        using var empty = await reader.GetAtAsync(path);
        using var blockedFindings = await reader.GetAtAsync(findings);
        await factory.SetFxParticipantAccountAsync(Guid.Parse(scene.Participants[0]), account: null);
        using var failing = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1, block_on_breach = false });
        using var failedFindings = await reader.GetAtAsync(findings);
        await factory.SetFxParticipantAccountAsync(Guid.Parse(scene.Participants[0]), scene.Ledger);
        using var posted = await client.PostAsJsonAsync(path, new { year = 2030, quarter = 1, block_on_breach = false });
        using var postedFindings = await reader.GetAtAsync(findings);

        Assert.Equal(HttpStatusCode.OK, mapped.StatusCode);
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);
        var shown = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, shown.GetProperty("safe_harbour_breaches").GetInt32());
        var note = shown.GetProperty("lines")[0];
        Assert.Equal(("breach", "breach", "safe_harbour_breach_max_borrowing", "ch_interest_intercompany_no_vt"), (Text(note, "safe_harbour_status"), Text(note.GetProperty("safe_harbour").GetProperty("lending"), "status"), Text(note.GetProperty("safe_harbour").GetProperty("lending"), "message_code"), Text(note.GetProperty("withholding_tax"), "basis_code")));
        await AssertRule(blocked, HttpStatusCode.UnprocessableEntity, "fx_hedging_safe_harbour_breach_blocked");
        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal<IEnumerable<bool>>([true], (await LiquidationFindingsAsync(blockedFindings)).Select(r => r.GetProperty("blocked").GetBoolean()));
        await AssertRule(failing, HttpStatusCode.UnprocessableEntity, "fx_hedging_intercompany_account_missing");
        Assert.Equal(2, (await LiquidationFindingsAsync(failedFindings)).Count);
        var done = (await posted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.Equal(("posted", 1), (Text(done, "status"), done.GetProperty("safe_harbour_breaches").GetInt32()));
        Assert.Equal(3, (await LiquidationFindingsAsync(postedFindings)).Count);
    }

    private static async Task<List<JsonElement>> LiquidationFindingsAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Where(r => string.Equals(Text(r.GetProperty("detail"), "event"), "quarterly_liquidation", StringComparison.Ordinal))];

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Num(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private static Task<HttpResponseMessage> Post(HttpClient client, string path) => client.PostAsync(new Uri(path, UriKind.Relative), content: null);

    private static async Task AssertRule(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private async Task<Scene> OpenAsync(PurchasesWorld world, HttpClient client, string country, bool onlyFirst = false)
    {
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", country).ConfigureAwait(false);
        var subsidiary = await factory.AddFxCompanyInAsync(world.Tenant, "SUB", "IT").ConfigureAwait(false);
        var master = await factory.AddFxBankAccountAsync(world.Tenant, MasterIban, "EUR").ConfigureAwait(false);
        var ledger = await factory.AddFxAccountAsync(world.Tenant, "ICA" + country).ConfigureAwait(false);
        var pool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master)).ConfigureAwait(false)).Id();
        var participants = new List<string>();
        foreach (var (iban, balance) in new[] { (FirstIban, 1_000m), (SecondIban, -300m) }.Take(onlyFirst ? 1 : 2))
        {
            var account = await factory.AddFxBankAccountAsync(world.Tenant, iban, "EUR").ConfigureAwait(false);
            var id = (await client.CreateAsync($"{Root}/{pool}/participants", new { subsidiary_company_id = subsidiary, subsidiary_bank_account_id = account, intercompany_current_account_id = ledger }).ConfigureAwait(false)).Id();
            await factory.AddFxScalarEntryAsync(world.Tenant, pool, Guid.Parse(id), new DateOnly(2030, 1, 10), balance).ConfigureAwait(false);
            participants.Add(id);
        }

        return new Scene(pool, ledger, participants);
    }

    private sealed record Scene(string Pool, Guid Ledger, IReadOnlyList<string> Participants);
}

// <copyright file="FxHedgingCashPoolsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The group cash pools: structure, lifecycle and the safe harbour check of the activation.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingCashPoolsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root + "/cash-pools";
    private const string EuroIban = "DE89370400440532013000";
    private const string SwissIban = "CH9300762011623852957";
    private const string OtherEuroIban = "IT60X0542811101000000123456";

    [Fact]
    public async Task Pool_IsCreated_Shown_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPool");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "CH");
        var subsidiary = await factory.AddFxCompanyInAsync(world.Tenant, "SUB", "IT");
        var account = await factory.AddFxBankAccountAsync(world.Tenant, EuroIban, "EUR");
        var subAccount = await factory.AddFxBankAccountAsync(world.Tenant, OtherEuroIban, "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var created = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("pool_name", "B pool")));
        using var detailed = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(
            holding,
            account,
            ("pool_name", "A pool"),
            ("pool_code", "GRP-A"),
            ("pooling_type", "target_balancing"),
            ("target_balance_amount", 1_000m),
            ("day_count_convention", "act_365"),
            ("safe_harbour_enforcement", "block"),
            ("quarter_liquidation_schedule", new { frequency = "calendar_quarter", day = 15 }),
            ("intercompany_borrowing_rate_rule", new { reference_rate_percent = 1.0m, spread_bps = 20, floor_percent = 1.5m })));
        using var third = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("pool_name", "C pool")));
        var pool = (await created.ReadJsonAsync()).GetProperty("data");
        var special = (await detailed.ReadJsonAsync()).GetProperty("data");
        var participant = await factory.AddFxParticipantAsync(world.Tenant, pool.Id(), subsidiary, subAccount, "IT");
        using var shown = await reader.GetAtAsync($"{Root}/{pool.Id()}");
        using var shownEmpty = await reader.GetAtAsync($"{Root}/{special.Id()}");
        using var missing = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}");
        using var denied = await member.GetAtAsync($"{Root}/{pool.Id()}");
        using var all = await reader.GetAtAsync(Root);
        using var drafts = await reader.GetAtAsync(Root + "?status=draft");
        using var balancing = await reader.GetAtAsync(Root + "?pooling_type=target_balancing");
        using var active = await reader.GetAtAsync(Root + "?status=active");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("POOL-0001", "draft", "EUR", "physical_zero_balancing", "act_360", "warn"), (Text(pool, "pool_code"), Text(pool, "status"), Text(pool, "currency"), Text(pool, "pooling_type"), Text(pool, "day_count_convention"), Text(pool, "safe_harbour_enforcement")));
        Assert.Equal((0m, 3m, 1m), (Num(pool, "target_balance_amount"), Num(pool, "lending_rate"), Num(pool, "borrowing_rate")));
        var lending = pool.GetProperty("intercompany_lending_rate_rule");
        var borrowing = pool.GetProperty("intercompany_borrowing_rate_rule");
        Assert.Equal(("EURIBOR", 2.5m, 50), (Text(lending, "reference_rate"), Num(lending, "reference_rate_percent"), lending.GetProperty("spread_bps").GetInt32()));
        Assert.Equal(("EURIBOR", 0, JsonValueKind.Null), (Text(borrowing, "reference_rate"), borrowing.GetProperty("spread_bps").GetInt32(), borrowing.GetProperty("floor_percent").ValueKind));
        Assert.Equal("calendar_quarter", Text(pool.GetProperty("quarter_liquidation_schedule"), "frequency"));
        Assert.Equal(pool.GetProperty("header_master_account_id").GetString(), account.ToString());
        Assert.Equal(holding.ToString(), Text(pool, "group_holding_company_id"));
        Assert.Equal(HttpStatusCode.Created, detailed.StatusCode);
        Assert.Equal(("GRP-A", "target_balancing", "act_365", "block", 1_000m, 1.5m), (Text(special, "pool_code"), Text(special, "pooling_type"), Text(special, "day_count_convention"), Text(special, "safe_harbour_enforcement"), Num(special, "target_balance_amount"), Num(special, "borrowing_rate")));
        Assert.Equal((15, 1m, "FIXED"), (special.GetProperty("quarter_liquidation_schedule").GetProperty("day").GetInt32(), Num(special.GetProperty("intercompany_borrowing_rate_rule"), "reference_rate_percent"), Text(special.GetProperty("intercompany_borrowing_rate_rule"), "reference_rate")));
        Assert.Equal("POOL-0003", Text((await third.ReadJsonAsync()).GetProperty("data"), "pool_code"));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(pool.Id(), detail.GetProperty("pool").Id());
        var rows = detail.GetProperty("participants").EnumerateArray().ToList();
        _ = Assert.Single(rows);
        Assert.Equal((participant.ToString(), "IT", true, subsidiary.ToString(), pool.Id()), (rows[0].Id(), Text(rows[0], "jurisdiction"), rows[0].GetProperty("is_active").GetBoolean(), Text(rows[0], "subsidiary_company_id"), Text(rows[0], "pool_id")));
        Assert.Equal((subAccount.ToString(), JsonValueKind.Null, JsonValueKind.Null), (Text(rows[0], "subsidiary_bank_account_id"), rows[0].GetProperty("target_floor").ValueKind, rows[0].GetProperty("intercompany_current_account_id").ValueKind));
        Assert.Equal(0, (await shownEmpty.ReadJsonAsync()).GetProperty("data").GetProperty("participants").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("fx_hedging_pool_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(3, await TotalAsync(all));
        Assert.Equal(3, await TotalAsync(drafts));
        Assert.Equal(1, await TotalAsync(balancing));
        Assert.Equal(0, await TotalAsync(active));
        Assert.Equal("A pool", Text((await all.ReadJsonAsync()).GetProperty("data")[0], "pool_name"));
    }

    [Fact]
    public async Task Pool_IsRefused_WhenTheReferencesOrTheFormAreWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPoolRules");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "CH");
        var french = await factory.AddFxCompanyInAsync(world.Tenant, "FRA", "FR");
        var account = await factory.AddFxBankAccountAsync(world.Tenant, EuroIban, "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var coded = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("pool_code", "GRP-1")));
        using var taken = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("pool_code", "GRP-1")));
        using var unknownCompany = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(Guid.NewGuid(), account));
        using var unsupported = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(french, account));
        using var unknownAccount = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, Guid.NewGuid()));
        using var mismatch = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("currency", "chf")));
        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(
            holding,
            account,
            ("pool_code", new string('c', 41)),
            ("pool_name", new string('n', 161)),
            ("currency", "EU"),
            ("pooling_type", "magic"),
            ("day_count_convention", "act_999"),
            ("safe_harbour_enforcement", "ignore"),
            ("intercompany_lending_rate_rule", new { reference_rate = new string('r', 31), reference_rate_percent = 101m, spread_bps = 6000, floor_percent = -6m }),
            ("intercompany_borrowing_rate_rule", new { })));
        using var noTarget = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("pooling_type", "target_balancing")));
        using var negativeTarget = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("target_balance_amount", -1m)));
        using var wrongTypes = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(
            holding,
            account,
            ("group_holding_company_id", "nope"),
            ("target_balance_amount", "much"),
            ("quarter_liquidation_schedule", "daily"),
            ("intercompany_lending_rate_rule", "fixed"),
            ("intercompany_borrowing_rate_rule", new { spread_bps = "many", floor_percent = true })));
        using var listRule = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("intercompany_lending_rate_rule", new[] { 1, 2 }), ("intercompany_borrowing_rate_rule", null)));
        using var readerWrites = await reader.PostAsJsonAsync(Root, FxHedgingTestSupport.PoolBody(holding, account));

        Assert.Equal(HttpStatusCode.Created, coded.StatusCode);
        await AssertRule(taken, HttpStatusCode.Conflict, "fx_hedging_pool_code_taken");
        await AssertRule(unknownCompany, HttpStatusCode.NotFound, "fx_hedging_company_not_found");
        await AssertRule(unsupported, HttpStatusCode.UnprocessableEntity, "fx_hedging_unsupported_jurisdiction");
        await AssertRule(unknownAccount, HttpStatusCode.NotFound, "fx_hedging_bank_account_not_found");
        await AssertRule(mismatch, HttpStatusCode.UnprocessableEntity, "fx_hedging_header_currency_mismatch");
        (await empty.ReadJsonAsync()).AssertErrors("pool_name", "group_holding_company_id", "currency", "header_master_account_id", "pooling_type", "intercompany_lending_rate_rule", "intercompany_borrowing_rate_rule");
        (await invalid.ReadJsonAsync()).AssertErrors("pool_code", "pool_name", "currency", "pooling_type", "day_count_convention", "safe_harbour_enforcement", "intercompany_lending_rate_rule.reference_rate", "intercompany_lending_rate_rule.reference_rate_percent", "intercompany_lending_rate_rule.spread_bps", "intercompany_lending_rate_rule.floor_percent", "intercompany_borrowing_rate_rule");
        (await noTarget.ReadJsonAsync()).AssertErrors("target_balance_amount");
        (await negativeTarget.ReadJsonAsync()).AssertErrors("target_balance_amount");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("group_holding_company_id", "target_balance_amount", "quarter_liquidation_schedule", "intercompany_lending_rate_rule", "intercompany_borrowing_rate_rule.spread_bps", "intercompany_borrowing_rate_rule.floor_percent");
        (await listRule.ReadJsonAsync()).AssertErrors("intercompany_lending_rate_rule", "intercompany_borrowing_rate_rule");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Pool_IsChanged_KeepingWhatIsNotSent_UntilItIsClosed()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPoolUpdate");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "CH");
        var subsidiary = await factory.AddFxCompanyInAsync(world.Tenant, "SUB", "IT");
        var euro = await factory.AddFxBankAccountAsync(world.Tenant, EuroIban, "EUR");
        var swiss = await factory.AddFxBankAccountAsync(world.Tenant, SwissIban, "CHF");
        var subAccount = await factory.AddFxBankAccountAsync(world.Tenant, OtherEuroIban, "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, euro))).Id();
        var other = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, euro))).Id();
        var path = $"{Root}/{id}";

        using var renamed = await client.PutAsJsonAsync(path, new { pool_name = "Renamed", intercompany_lending_rate_rule = new { reference_rate_percent = 4m }, pool_code = "IGNORED", day_count_convention = (string?)null, quarter_liquidation_schedule = (object?)null });
        using var untouched = await client.PutAsJsonAsync(path, new { });
        using var noTarget = await client.PutAsJsonAsync(path, new { pooling_type = "target_balancing" });
        using var balancing = await client.PutAsJsonAsync(path, new { pooling_type = "target_balancing", target_balance_amount = 500m });
        using var blanked = await client.PutAsJsonAsync(path, new { pool_name = (string?)null });
        using var mismatch = await client.PutAsJsonAsync(path, new { currency = "chf" });
        using var unknownAccount = await client.PutAsJsonAsync(path, new { header_master_account_id = Guid.NewGuid() });
        using var swissPool = await client.PutAsJsonAsync(path, new { currency = "chf", header_master_account_id = swiss });
        var participant = await factory.AddFxParticipantAsync(world.Tenant, id, subsidiary, subAccount, "IT");
        await factory.AddFxScalarEntryAsync(world.Tenant, id, participant, new DateOnly(2030, 1, 1), 1_000m);
        using var locked = await client.PutAsJsonAsync(path, new { currency = "eur", header_master_account_id = euro });
        using var closed = await client.PostAsync(new Uri($"{Root}/{id}/close", UriKind.Relative), content: null);
        using var closedChange = await client.PutAsJsonAsync(path, new { pool_name = "Late" });
        using var missing = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { pool_name = "x" });
        using var readerWrites = await reader.PutAsJsonAsync(path, new { pool_name = "x" });
        using var otherChange = await client.PutAsJsonAsync($"{Root}/{other}", new { currency = "chf", header_master_account_id = swiss });

        var first = (await renamed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal(("Renamed", "POOL-0001", 4m, 1m, "act_360"), (Text(first, "pool_name"), Text(first, "pool_code"), Num(first, "lending_rate"), Num(first, "borrowing_rate"), Text(first, "day_count_convention")));
        Assert.Equal("calendar_quarter", Text(first.GetProperty("quarter_liquidation_schedule"), "frequency"));
        Assert.Equal("Renamed", Text((await untouched.ReadJsonAsync()).GetProperty("data"), "pool_name"));
        (await noTarget.ReadJsonAsync()).AssertErrors("target_balance_amount");
        Assert.Equal((500m, "target_balancing"), (Num((await balancing.ReadJsonAsync()).GetProperty("data"), "target_balance_amount"), Text((await balancing.ReadJsonAsync()).GetProperty("data"), "pooling_type")));
        (await blanked.ReadJsonAsync()).AssertErrors("pool_name");
        await AssertRule(mismatch, HttpStatusCode.UnprocessableEntity, "fx_hedging_header_currency_mismatch");
        await AssertRule(unknownAccount, HttpStatusCode.NotFound, "fx_hedging_bank_account_not_found");
        Assert.Equal(("CHF", swiss.ToString()), (Text((await swissPool.ReadJsonAsync()).GetProperty("data"), "currency"), Text((await swissPool.ReadJsonAsync()).GetProperty("data"), "header_master_account_id")));
        await AssertRule(locked, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_currency_locked");
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        await AssertRule(closedChange, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_closed");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal("CHF", Text((await otherChange.ReadJsonAsync()).GetProperty("data"), "currency"));
    }

    [Fact]
    public async Task Pool_IsActivated_Suspended_AndClosed()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPoolLifecycle");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "IT");
        var subsidiary = await factory.AddFxCompanyInAsync(world.Tenant, "SUB", "IT");
        var account = await factory.AddFxBankAccountAsync(world.Tenant, EuroIban, "EUR");
        var subAccount = await factory.AddFxBankAccountAsync(world.Tenant, OtherEuroIban, "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, account))).Id();
        var path = $"{Root}/{id}";

        using var withoutParticipants = await Post(client, path + "/activate");
        var dormant = await factory.AddFxParticipantAsync(world.Tenant, id, subsidiary, subAccount, "IT", isActive: false);
        using var onlyDormant = await Post(client, path + "/activate");
        var participant = await factory.AddFxParticipantAsync(world.Tenant, id, subsidiary, await factory.AddFxBankAccountAsync(world.Tenant, "FR1420041010050500013M02606", "EUR"), "IT");
        using var activated = await Post(client, path + "/activate");
        using var again = await Post(client, path + "/activate");
        using var suspended = await Post(client, path + "/suspend");
        using var reactivated = await Post(client, path + "/activate");
        using var closed = await Post(client, path + "/close");
        using var closedAgain = await Post(client, path + "/close");
        using var suspendClosed = await Post(client, path + "/suspend");
        using var activateClosed = await Post(client, path + "/activate");
        using var unknown = await Post(client, $"{Root}/{Guid.NewGuid()}/activate");
        using var unknownClose = await Post(client, $"{Root}/{Guid.NewGuid()}/close");
        using var unknownSuspend = await Post(client, $"{Root}/{Guid.NewGuid()}/suspend");
        using var readerActivates = await Post(reader, path + "/activate");
        using var readerCloses = await Post(reader, path + "/close");
        using var readerSuspends = await Post(reader, path + "/suspend");

        await AssertRule(withoutParticipants, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_without_participants");
        await AssertRule(onlyDormant, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_without_participants");
        var data = (await activated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal("active", Text(data.GetProperty("pool"), "status"));
        var row = data.GetProperty("compliance").GetProperty(participant.ToString());
        Assert.Equal(("not_applicable", "not_applicable", "it_no_safe_harbour"), (Text(row, "status"), Text(row.GetProperty("lending"), "status"), Text(row.GetProperty("borrowing"), "message_code")));
        _ = Assert.Single(data.GetProperty("compliance").EnumerateObject());
        Assert.False(data.GetProperty("compliance").TryGetProperty(dormant.ToString(), out _));
        await AssertRule(again, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_not_activatable");
        Assert.Equal("suspended", Text((await suspended.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("active", Text((await reactivated.ReadJsonAsync()).GetProperty("data").GetProperty("pool"), "status"));
        Assert.Equal("closed", Text((await closed.ReadJsonAsync()).GetProperty("data"), "status"));
        await AssertRule(closedAgain, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_closed");
        await AssertRule(suspendClosed, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_closed");
        await AssertRule(activateClosed, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_not_activatable");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownClose.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownSuspend.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerActivates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCloses.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSuspends.StatusCode);
    }

    [Fact]
    public async Task Activation_ChecksTheRatesAgainstTheSafeHarbour_AndKeepsTheAuditTrail()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPoolSafeHarbour");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "CH");
        var subsidiary = await factory.AddFxCompanyInAsync(world.Tenant, "SUB", "IT");
        var account = await factory.AddFxBankAccountAsync(world.Tenant, EuroIban, "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var year = DateTime.UtcNow.Year;

        // The reference data seeded at startup may hold rates of the current year; the first pool is activated without any
        _ = await factory.InGlobalScopeAsync(db => db.Set<FxSafeHarbourRate>().IgnoreQueryFilters().Where(r => r.TenantId == null && r.Currency == "EUR").ExecuteDeleteAsync());

        var missingPool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, account))).Id();
        var missingParticipant = await factory.AddFxParticipantAsync(world.Tenant, missingPool, subsidiary, await factory.AddFxBankAccountAsync(world.Tenant, OtherEuroIban, "EUR"), "IT");
        using var missingRates = await Post(client, $"{Root}/{missingPool}/activate");

        using var minimum = await client.PostAsJsonAsync(FxHedgingTestSupport.Root + "/safe-harbour-rates", new { fiscal_year = year, currency = "EUR", direction = "advance_to_related", min_lending_rate = 3m, circular_reference = "ESTV test" });
        using var maximum = await client.PostAsJsonAsync(FxHedgingTestSupport.Root + "/safe-harbour-rates", new { fiscal_year = year, currency = "EUR", direction = "loan_from_related", max_borrowing_rate = 2m, circular_reference = "ESTV test" });

        var blockedPool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, account, ("safe_harbour_enforcement", "block")))).Id();
        var blockedParticipant = await factory.AddFxParticipantAsync(world.Tenant, blockedPool, subsidiary, await factory.AddFxBankAccountAsync(world.Tenant, "FR1420041010050500013M02606", "EUR"), "IT");
        using var blocked = await Post(client, $"{Root}/{blockedPool}/activate");
        using var blockedShown = await reader.GetAtAsync($"{Root}/{blockedPool}");

        var compliantPool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(
            holding,
            account,
            ("intercompany_lending_rate_rule", new { reference_rate_percent = 1.5m }),
            ("intercompany_borrowing_rate_rule", new { reference_rate_percent = 3.5m })))).Id();
        var compliantParticipant = await factory.AddFxParticipantAsync(world.Tenant, compliantPool, subsidiary, await factory.AddFxBankAccountAsync(world.Tenant, "GB82WEST12345698765432", "EUR"), "IT");
        using var compliant = await Post(client, $"{Root}/{compliantPool}/activate");

        var lendingPool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, account))).Id();
        var lender = await factory.AddFxParticipantAsync(world.Tenant, lendingPool, subsidiary, await factory.AddFxBankAccountAsync(world.Tenant, "NL91ABNA0417164300", "EUR"), "IT");
        await factory.AddFxScalarEntryAsync(world.Tenant, lendingPool, lender, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1), 5_000_000m);
        using var lending = await Post(client, $"{Root}/{lendingPool}/activate");

        var swissPool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(
            holding,
            account,
            ("intercompany_lending_rate_rule", new { reference_rate_percent = 1m }),
            ("intercompany_borrowing_rate_rule", new { reference_rate_percent = 5m })))).Id();
        var swissLender = await factory.AddFxParticipantAsync(world.Tenant, swissPool, subsidiary, await factory.AddFxBankAccountAsync(world.Tenant, "BE68539007547034", "EUR"), "CH");
        await factory.AddFxScalarEntryAsync(world.Tenant, swissPool, swissLender, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1), -250_000m);
        using var swiss = await Post(client, $"{Root}/{swissPool}/activate");

        using var missingFindings = await reader.GetAtAsync($"{FxHedgingTestSupport.Root}/compliance/findings?subject_id={missingParticipant}");
        using var blockedFindings = await reader.GetAtAsync($"{FxHedgingTestSupport.Root}/compliance/findings?subject_id={blockedParticipant}");
        using var compliantFindings = await reader.GetAtAsync($"{FxHedgingTestSupport.Root}/compliance/findings?subject_id={compliantParticipant}");
        using var lendingFindings = await reader.GetAtAsync($"{FxHedgingTestSupport.Root}/compliance/findings?subject_id={lender}&status=breach");
        using var swissFindings = await reader.GetAtAsync($"{FxHedgingTestSupport.Root}/compliance/findings?subject_id={swissLender}");

        var warned = (await missingRates.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, missingRates.StatusCode);
        Assert.Equal(("active", "missing_rate", "safe_harbour_rate_missing"), (Text(warned.GetProperty("pool"), "status"), Text(warned.GetProperty("compliance").GetProperty(missingParticipant.ToString()), "status"), Text(warned.GetProperty("compliance").GetProperty(missingParticipant.ToString()).GetProperty("lending"), "message_code")));
        var missingRows = (await missingFindings.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, missingRows.Count);
        Assert.All(missingRows, r => Assert.Equal(("missing_rate", "cash_pool_participant", false), (Text(r, "status"), Text(r, "subject_type"), r.GetProperty("blocked").GetBoolean())));
        Assert.Equal(HttpStatusCode.Created, minimum.StatusCode);
        Assert.Equal(HttpStatusCode.Created, maximum.StatusCode);

        await AssertRule(blocked, HttpStatusCode.UnprocessableEntity, "fx_hedging_safe_harbour_breach_blocked");
        Assert.Equal("draft", Text((await blockedShown.ReadJsonAsync()).GetProperty("data").GetProperty("pool"), "status"));
        var blockedRows = (await blockedFindings.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, blockedRows.Count);
        Assert.All(blockedRows, r => Assert.Equal(("breach", true), (Text(r, "status"), r.GetProperty("blocked").GetBoolean())));
        decimal[] deltas = [.. blockedRows.Select(r => Num(r, "delta")).Order()];
        Assert.Equal([-2m, -1m], deltas);

        var good = (await compliant.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("active", "compliant", "compliant", "ESTV test"), (Text(good.GetProperty("pool"), "status"), Text(good.GetProperty("compliance").GetProperty(compliantParticipant.ToString()), "status"), Text(good.GetProperty("compliance").GetProperty(compliantParticipant.ToString()).GetProperty("borrowing"), "status"), Text(good.GetProperty("compliance").GetProperty(compliantParticipant.ToString()).GetProperty("lending"), "circular_reference")));
        Assert.Equal(0, await TotalAsync(compliantFindings));

        var lent = (await lending.ReadJsonAsync()).GetProperty("data").GetProperty("compliance").GetProperty(lender.ToString());
        var leg = lent.GetProperty("lending");
        Assert.Equal(("breach", "safe_harbour_breach_max_borrowing"), (Text(lent, "status"), Text(leg, "message_code")));
        Assert.Equal((3m, 2m, -1m, 136.99m, 35m, 47.95m, 73.76m), (Num(leg, "applied_rate"), Num(leg, "reference_rate"), Num(leg, "delta"), Num(leg, "hidden_distribution_base"), Num(leg, "withholding_tax_rate"), Num(leg, "withholding_tax_amount"), Num(leg, "withholding_tax_grossed_up")));
        var lendingRows = (await lendingFindings.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, lendingRows.Count);
        Assert.Contains(lendingRows, r => Num(r, "withholding_tax_amount") == 47.95m && Num(r, "hidden_distribution_base") == 136.99m);

        var borrowed = (await swiss.ReadJsonAsync()).GetProperty("data").GetProperty("compliance").GetProperty(swissLender.ToString());
        Assert.Equal("breach", Text(borrowed, "status"));
        Assert.Equal(("safe_harbour_breach_max_borrowing", "safe_harbour_breach_min_lending"), (Text(borrowed.GetProperty("borrowing"), "message_code"), Text(borrowed.GetProperty("lending"), "message_code")));
        Assert.Equal((5m, 2m, -3m, 20.55m, 7.19m), (Num(borrowed.GetProperty("borrowing"), "applied_rate"), Num(borrowed.GetProperty("borrowing"), "reference_rate"), Num(borrowed.GetProperty("borrowing"), "delta"), Num(borrowed.GetProperty("borrowing"), "hidden_distribution_base"), Num(borrowed.GetProperty("borrowing"), "withholding_tax_amount")));
        Assert.Equal(2, await TotalAsync(swissFindings));
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Num(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private static Task<HttpResponseMessage> Post(HttpClient client, string path) => client.PostAsync(new Uri(path, UriKind.Relative), content: null);

    private static async Task<int> TotalAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32();

    private static async Task AssertRule(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

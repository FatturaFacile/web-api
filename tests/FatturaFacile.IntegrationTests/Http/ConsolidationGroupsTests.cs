// <copyright file="ConsolidationGroupsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsolidationRunSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ConsolidationGroupsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] SyntheticRoles =
    [
        "goodwill",
        "goodwill_amortisation",
        "goodwill_impairment",
        "negative_goodwill",
        "minority_interest",
        "minority_result",
        "deferred_tax",
        "unrealised_profit",
    ];

    [Fact]
    public async Task Store_CreatesAGroupWithTheDefaults()
    {
        var (http, _) = await SetUpAsync("CgStore");
        using var client = http;

        using var response = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "Holding", group_currency = "EUR" });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        using var nulls = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "Nulls", group_currency = "EUR", translation_reserve_code = (string?)null, goodwill_method = (string?)null, require_account_mapping = (bool?)null });
        var nullData = (await nulls.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Consolidation group created", json.GetProperty("message").GetString());
        Assert.Equal(("Holding", "EUR", "CONS-CTA", "CONS-DIFF", "CONS-EQM-PL", "CONS-EQM-RES"), (data.GetProperty("name").GetString(), data.GetProperty("group_currency").GetString(), data.GetProperty("translation_reserve_code").GetString(), data.GetProperty("consolidation_difference_code").GetString(), data.GetProperty("equity_method_result_code").GetString(), data.GetProperty("equity_method_reserve_code").GetString()));
        Assert.Equal(("keep_difference", "none", "pro_rata", "historical", "consolidation_reserve"), (data.GetProperty("elimination_difference_policy").GetString(), data.GetProperty("goodwill_method").GetString(), data.GetProperty("fair_value_first_year_rule").GetString(), data.GetProperty("goodwill_translation").GetString(), data.GetProperty("negative_goodwill_treatment").GetString()));
        Assert.Equal((false, false, true), (data.GetProperty("require_account_mapping").GetBoolean(), data.GetProperty("deferred_tax_on_unrealised_profit").GetBoolean(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("goodwill_amortisation_years").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("unrealised_profit_tax_rate").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("notes").ValueKind);
        Assert.Equal(0, data.GetProperty("members").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("relations").ValueKind);
        var synthetic = data.GetProperty("synthetic_accounts");
        Assert.Equal(SyntheticRoles.Order(StringComparer.Ordinal), synthetic.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal("CONS-GW", synthetic.GetProperty("goodwill").GetString());
        Assert.Equal("CONS-UPR", synthetic.GetProperty("unrealised_profit").GetString());
        Assert.Equal(HttpStatusCode.Created, nulls.StatusCode);
        Assert.Equal(("CONS-CTA", "none", false), (nullData.GetProperty("translation_reserve_code").GetString(), nullData.GetProperty("goodwill_method").GetString(), nullData.GetProperty("require_account_mapping").GetBoolean()));
    }

    [Fact]
    public async Task Store_AppliesTheSuppliedPolicies()
    {
        var (http, _) = await SetUpAsync("CgPolicies");
        using var client = http;

        using var response = await client.PostAsJsonAsync(
            ConsolidationGroupsRoot,
            new
            {
                name = "Full",
                group_currency = "chf",
                translation_reserve_code = "T1",
                consolidation_difference_code = "D1",
                equity_method_result_code = "E1",
                equity_method_reserve_code = "R1",
                elimination_difference_policy = "post_to_difference_account",
                goodwill_method = "straight_line",
                goodwill_amortisation_years = 10,
                require_account_mapping = true,
                synthetic_accounts = new { goodwill = "MY-GW", unknown_role = "X" },
                deferred_tax_on_unrealised_profit = true,
                unrealised_profit_tax_rate = 21.5,
                fair_value_first_year_rule = "full_year",
                negative_goodwill_treatment = "immediate_income",
                goodwill_translation = "closing",
                notes = "Some notes",
            });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("CHF", "T1", "D1", "E1", "R1"), (data.GetProperty("group_currency").GetString(), data.GetProperty("translation_reserve_code").GetString(), data.GetProperty("consolidation_difference_code").GetString(), data.GetProperty("equity_method_result_code").GetString(), data.GetProperty("equity_method_reserve_code").GetString()));
        Assert.Equal(("post_to_difference_account", "straight_line", 10, true, true), (data.GetProperty("elimination_difference_policy").GetString(), data.GetProperty("goodwill_method").GetString(), data.GetProperty("goodwill_amortisation_years").GetInt32(), data.GetProperty("require_account_mapping").GetBoolean(), data.GetProperty("deferred_tax_on_unrealised_profit").GetBoolean()));
        Assert.Equal(("21.5000", "full_year", "immediate_income", "closing", "Some notes"), (data.GetProperty("unrealised_profit_tax_rate").GetString(), data.GetProperty("fair_value_first_year_rule").GetString(), data.GetProperty("negative_goodwill_treatment").GetString(), data.GetProperty("goodwill_translation").GetString(), data.GetProperty("notes").GetString()));
        var synthetic = data.GetProperty("synthetic_accounts");
        Assert.Equal(8, synthetic.EnumerateObject().Count());
        Assert.Equal("MY-GW", synthetic.GetProperty("goodwill").GetString());
        Assert.Equal("CONS-DTA", synthetic.GetProperty("deferred_tax").GetString());
    }

    [Fact]
    public async Task Store_RejectsInvalidInputWith422()
    {
        var (http, _) = await SetUpAsync("CgInvalid");
        using var client = http;
        _ = await client.CreateConsolidationGroupAsync("Taken");

        using var empty = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { });
        using var duplicate = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "Taken", group_currency = "EUR" });
        using var shortCurrency = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "A", group_currency = "EU" });
        using var digitCurrency = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "B", group_currency = "E1R" });
        using var many = await client.PostAsJsonAsync(
            ConsolidationGroupsRoot,
            new
            {
                name = new string('n', 191),
                group_currency = "EURO",
                translation_reserve_code = new string('c', 41),
                elimination_difference_policy = "x",
                goodwill_method = "x",
                fair_value_first_year_rule = "x",
                negative_goodwill_treatment = "x",
                goodwill_translation = "x",
                goodwill_amortisation_years = 101,
                unrealised_profit_tax_rate = 100.5,
                notes = new string('t', 5001),
                synthetic_accounts = new { goodwill = new string('s', 41) },
            });
        using var rate = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "R", group_currency = "EUR", unrealised_profit_tax_rate = 1.12345, goodwill_amortisation_years = 0 });
        using var negativeRate = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "N", group_currency = "EUR", unrealised_profit_tax_rate = -1 });
        using var types = await client.PostAsJsonAsync(
            ConsolidationGroupsRoot,
            new { name = 1, group_currency = 2, goodwill_amortisation_years = "x", require_account_mapping = "x", synthetic_accounts = "x", notes = 3 });
        using var syntheticType = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "S", group_currency = "EUR", synthetic_accounts = new { goodwill = 5 } });

        Assert.All(new[] { empty, duplicate, shortCurrency, digitCurrency, many, rate, negativeRate, types, syntheticType }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("group_currency", "name"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("name"), await ErrorKeysAsync(duplicate));
        Assert.Equal(Keys("group_currency"), await ErrorKeysAsync(shortCurrency));
        Assert.Equal(Keys("group_currency"), await ErrorKeysAsync(digitCurrency));
        Assert.Equal(
            Keys("elimination_difference_policy", "fair_value_first_year_rule", "goodwill_amortisation_years", "goodwill_method", "goodwill_translation", "group_currency", "name", "negative_goodwill_treatment", "notes", "synthetic_accounts.goodwill", "translation_reserve_code", "unrealised_profit_tax_rate"),
            await ErrorKeysAsync(many));
        Assert.Equal(Keys("goodwill_amortisation_years", "unrealised_profit_tax_rate"), await ErrorKeysAsync(rate));
        Assert.Equal(Keys("unrealised_profit_tax_rate"), await ErrorKeysAsync(negativeRate));
        Assert.Equal(Keys("goodwill_amortisation_years", "group_currency", "name", "notes", "require_account_mapping", "synthetic_accounts"), await ErrorKeysAsync(types));
        Assert.Equal(Keys("synthetic_accounts.goodwill"), await ErrorKeysAsync(syntheticType));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_CreatesOnlyOnce()
    {
        var (http, _) = await SetUpAsync("CgIdem");
        using var client = http;
        var key = "cg-" + Guid.NewGuid().ToString("N");
        var body = new { name = "Once", group_currency = "EUR" };

        using var first = await client.PostIdempotentAsync(ConsolidationGroupsRoot, body, key);
        using var replay = await client.PostIdempotentAsync(ConsolidationGroupsRoot, body, key);
        var list = await client.ReadDataAsync(ConsolidationGroupsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Index_ListsByNameWithMembersAndPages()
    {
        var (http, world) = await SetUpAsync("CgList");
        using var client = http;
        _ = await client.CreateConsolidationGroupAsync("Beta");
        var alpha = await client.CreateConsolidationGroupAsync("Alpha");
        _ = await client.AddConsolidationMemberAsync(alpha, world.Tenant);

        var all = await client.ReadDataAsync(ConsolidationGroupsRoot);
        using var page = await client.GetAtAsync(ConsolidationGroupsRoot + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(ConsolidationGroupsRoot + "?grid_values=group_currency");

        Assert.Equal(["Alpha", "Beta"], all.EnumerateArray().Select(g => g.GetProperty("name").GetString()!));
        Assert.Equal(1, all[0].GetProperty("members").GetArrayLength());
        Assert.Equal(0, all[1].GetProperty("members").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, all[0].GetProperty("relations").ValueKind);
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal("Beta", Assert.Single((await page.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheGroupWithMembersAndRelationsOrNotFound()
    {
        var (http, world) = await SetUpAsync("CgShow");
        using var client = http;
        var id = await client.CreateConsolidationGroupAsync("Shown");
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(id, world.Foreign);
        var relation = await CreateRelationAsync(client, id, world.Tenant, world.Foreign);
        _ = await AddMappingAsync(client, relation.Id());

        using var shown = await client.GetAtAsync($"{ConsolidationGroupsRoot}/{id}");
        using var missing = await client.GetAtAsync($"{ConsolidationGroupsRoot}/{Guid.NewGuid()}");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(2, data.GetProperty("members").GetArrayLength());
        var relations = data.GetProperty("relations");
        Assert.Equal(relation.Id(), Assert.Single(relations.EnumerateArray()).Id());
        Assert.Equal("receivable_payable", relations[0].GetProperty("mappings")[0].GetProperty("mapping_type").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSuppliedFields()
    {
        var (http, _) = await SetUpAsync("CgUpdate");
        using var client = http;
        using var created = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "Original", group_currency = "EUR", notes = "keep", translation_reserve_code = "KEEP-T" });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var response = await client.PutAsJsonAsync(
            $"{ConsolidationGroupsRoot}/{id}",
            new { name = "Original", goodwill_method = "straight_line", goodwill_amortisation_years = 8, is_active = false, require_account_mapping = true, synthetic_accounts = new { goodwill = "MY-GW" } });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        using var reset = await client.PutAsJsonAsync($"{ConsolidationGroupsRoot}/{id}", new { synthetic_accounts = new { goodwill = " " } });
        var resetData = (await reset.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Consolidation group updated", json.GetProperty("message").GetString());
        Assert.Equal(("Original", "EUR", "keep", "KEEP-T"), (data.GetProperty("name").GetString(), data.GetProperty("group_currency").GetString(), data.GetProperty("notes").GetString(), data.GetProperty("translation_reserve_code").GetString()));
        Assert.Equal(("straight_line", 8, false, true), (data.GetProperty("goodwill_method").GetString(), data.GetProperty("goodwill_amortisation_years").GetInt32(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("require_account_mapping").GetBoolean()));
        Assert.Equal("MY-GW", data.GetProperty("synthetic_accounts").GetProperty("goodwill").GetString());
        Assert.Equal("CONS-GW", resetData.GetProperty("synthetic_accounts").GetProperty("goodwill").GetString());
        Assert.Equal(8, resetData.GetProperty("goodwill_amortisation_years").GetInt32());
    }

    [Fact]
    public async Task Update_NullClearsTheYearsTheRateAndTheNotesButNotACode()
    {
        var (http, _) = await SetUpAsync("CgNulls");
        using var client = http;
        using var created = await client.PostAsJsonAsync(ConsolidationGroupsRoot, new { name = "Nulls", group_currency = "EUR", goodwill_amortisation_years = 5, unrealised_profit_tax_rate = 5.5, notes = "n" });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        var path = $"{ConsolidationGroupsRoot}/{id}";

        using var cleared = await client.PutAsJsonAsync(path, new { goodwill_amortisation_years = (int?)null, unrealised_profit_tax_rate = (decimal?)null, notes = (string?)null });
        var data = (await cleared.ReadJsonAsync()).GetProperty("data");
        using var nullCode = await client.PutAsJsonAsync(path, new { translation_reserve_code = (string?)null });
        using var nullPolicy = await client.PutAsJsonAsync(path, new { goodwill_method = (string?)null });
        using var nullFlag = await client.PutAsJsonAsync(path, new { is_active = (bool?)null });
        using var nullMap = await client.PutAsJsonAsync(path, new { synthetic_accounts = (object?)null });
        using var nullName = await client.PutAsJsonAsync(path, new { name = (string?)null });
        using var nullCurrency = await client.PutAsJsonAsync(path, new { group_currency = (string?)null });

        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("goodwill_amortisation_years").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("unrealised_profit_tax_rate").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("notes").ValueKind);
        Assert.Equal(Keys("translation_reserve_code"), await ErrorKeysAsync(nullCode));
        Assert.Equal(Keys("goodwill_method"), await ErrorKeysAsync(nullPolicy));
        Assert.Equal(Keys("is_active"), await ErrorKeysAsync(nullFlag));
        Assert.Equal(Keys("synthetic_accounts"), await ErrorKeysAsync(nullMap));
        Assert.Equal(Keys("name"), await ErrorKeysAsync(nullName));
        Assert.Equal(Keys("group_currency"), await ErrorKeysAsync(nullCurrency));
    }

    [Fact]
    public async Task Update_RejectsInvalidInputWith422AndAnUnknownGroupWith404()
    {
        var (http, _) = await SetUpAsync("CgUpdateInvalid");
        using var client = http;
        _ = await client.CreateConsolidationGroupAsync("Other");
        var id = await client.CreateConsolidationGroupAsync("Mine");
        var path = $"{ConsolidationGroupsRoot}/{id}";

        using var taken = await client.PutAsJsonAsync(path, new { name = "Other" });
        using var bad = await client.PutAsJsonAsync(path, new { name = new string('n', 191), group_currency = "EU", goodwill_method = "x", goodwill_amortisation_years = 101, unrealised_profit_tax_rate = 101, notes = new string('t', 5001) });
        using var types = await client.PutAsJsonAsync(path, new { is_active = "x", goodwill_amortisation_years = "x", name = 4 });
        using var missing = await client.PutAsJsonAsync($"{ConsolidationGroupsRoot}/{Guid.NewGuid()}", new { notes = "x" });

        Assert.All(new[] { taken, bad, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("name"), await ErrorKeysAsync(taken));
        Assert.Equal(Keys("goodwill_amortisation_years", "goodwill_method", "group_currency", "name", "notes", "unrealised_profit_tax_rate"), await ErrorKeysAsync(bad));
        Assert.Equal(Keys("goodwill_amortisation_years", "is_active", "name"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesTheGroupWithEverythingItOwnsAndLeavesTheOthers()
    {
        var (http, world) = await SetUpAsync("CgDestroy");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var doomed = await client.CreateConsolidationGroupAsync("Doomed");
        var safe = await client.CreateConsolidationGroupAsync("Safe");
        foreach (var group in new[] { doomed, safe })
        {
            _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
            _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        }

        var doomedRelation = await CreateRelationAsync(client, doomed, world.Tenant, world.Foreign);
        var doomedMapping = (await AddMappingAsync(client, doomedRelation.Id())).GetProperty("mappings")[0].Id();
        var safeRelation = await CreateRelationAsync(client, safe, world.Tenant, world.Foreign);
        using var accountMapping = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{doomed}/account-mappings", new { member_tenant_id = world.Tenant, account_id = Guid.NewGuid(), group_account_code = "G1" });
        var accountMappingId = (await accountMapping.ReadJsonAsync()).GetProperty("data").Id();
        using var acquisition = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{doomed}/acquisitions", new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 100 });
        var acquisitionId = (await acquisition.ReadJsonAsync()).GetProperty("data").Id();

        using var deleted = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{doomed}");
        var json = await deleted.ReadJsonAsync();
        using var show = await client.GetAtAsync($"{ConsolidationGroupsRoot}/{doomed}");
        using var again = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{doomed}");
        using var relationGone = await client.DeleteAtAsync($"{ConsolidationRoot}/relations/{doomedRelation.Id()}");
        using var mappingGone = await client.DeleteAtAsync($"{ConsolidationRoot}/mappings/{doomedMapping}");
        using var accountMappingGone = await client.DeleteAtAsync($"{ConsolidationRoot}/account-mappings/{accountMappingId}");
        using var acquisitionGone = await client.DeleteAtAsync($"{ConsolidationRoot}/acquisitions/{acquisitionId}");
        using var safeShown = await client.GetAtAsync($"{ConsolidationGroupsRoot}/{safe}");
        var safeData = (await safeShown.ReadJsonAsync()).GetProperty("data");
        var list = await client.ReadDataAsync(ConsolidationGroupsRoot);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Consolidation group deleted", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.All(new[] { show, again, relationGone, mappingGone, accountMappingGone, acquisitionGone }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(2, safeData.GetProperty("members").GetArrayLength());
        Assert.Equal(safeRelation.Id(), Assert.Single(safeData.GetProperty("relations").EnumerateArray()).Id());
        Assert.Equal([safe], list.EnumerateArray().Select(g => g.Id()));
    }

    [Fact]
    public async Task Destroy_RemovesTheRunsDividendsAndTransactionsOfTheGroup()
    {
        var (http, world) = await SetUpAsync("CgDestroyInputs");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var seed = await StatementsSeed.SeedAsync(client);
        var doomed = await client.CreateConsolidationGroupAsync("Doomed inputs");
        var safe = await client.CreateConsolidationGroupAsync("Safe inputs");
        foreach (var group in new[] { doomed, safe })
        {
            _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
            _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        }

        var doomedRun = (await client.CreateRunAsync(doomed, seed.January)).Id();
        var safeRun = (await client.CreateRunAsync(safe, seed.January)).Id();
        var doomedDividend = (await client.AddDividendAsync(doomed, world.Foreign, world.Tenant)).Id();
        var doomedTransaction = (await client.AddTransactionAsync(doomed, world.Tenant, world.Foreign)).Id();
        var safeDividend = (await client.AddDividendAsync(safe, world.Foreign, world.Tenant)).Id();
        var safeTransaction = (await client.AddTransactionAsync(safe, world.Tenant, world.Foreign)).Id();

        using var deleted = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{doomed}");
        using var runGone = await client.GetAtAsync($"{RunsRoot}/{doomedRun}");
        using var trialGone = await client.GetAtAsync($"{RunsRoot}/{doomedRun}/trial-balance");
        using var dividendGone = await client.DeleteAtAsync($"{DividendsRoot}/{doomedDividend}");
        using var transactionGone = await client.DeleteAtAsync($"{TransactionsRoot}/{doomedTransaction}");
        using var listGone = await client.GetAtAsync($"{ConsolidationGroupsRoot}/{doomed}/runs");
        var keptRun = await client.ReadDataAsync($"{RunsRoot}/{safeRun}");
        var keptDividends = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{safe}/intragroup-dividends");
        var keptTransactions = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{safe}/intragroup-transactions");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.All(new[] { runGone, trialGone, dividendGone, transactionGone, listGone }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(safeRun, keptRun.Id());
        Assert.Equal(safeDividend, Assert.Single(keptDividends.EnumerateArray()).Id());
        Assert.Equal(safeTransaction, Assert.Single(keptTransactions.EnumerateArray()).Id());
    }

    [Fact]
    public async Task Destroy_RefusesAGroupWithALockedRunAndKeepsEverything()
    {
        var (http, world) = await SetUpAsync("CgDestroyLocked");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var seed = await StatementsSeed.SeedAsync(client);
        var group = await client.CreateConsolidationGroupAsync("Frozen");
        _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        var open = (await client.CreateRunAsync(group, seed.January)).Id();
        var frozen = (await client.CreateRunAsync(group, seed.January)).Id();
        var dividend = (await client.AddDividendAsync(group, world.Foreign, world.Tenant)).Id();
        using var locked = await client.PostAsJsonAsync($"{RunsRoot}/{frozen}/lock", new { });
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);

        using var refused = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{group}");
        var shown = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{group}");
        var runs = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{group}/runs");
        var dividends = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{group}/intragroup-dividends");

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal(group, shown.Id());
        Assert.Equal(2, shown.GetProperty("members").GetArrayLength());
        Assert.Equal([frozen, open], runs.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(dividend, Assert.Single(dividends.EnumerateArray()).Id());
    }

    [Fact]
    public async Task AddMember_AddsTheCompaniesAndMarksTheActiveTenantAsParent()
    {
        var (http, world) = await SetUpAsync("CgMember");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("Members");

        using var child = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{id}/members", new { member_tenant_id = world.Foreign, ownership_percentage = 75.5, consolidation_method = "proportional", fiscal_year_offset_months = -3, consolidation_basis = "interim_twelve_months", tax_rate = 24, holder_tenant_id = world.Tenant });
        var childJson = await child.ReadJsonAsync();
        using var parent = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{id}/members", new { member_tenant_id = world.Tenant, ownership_percentage = 100, consolidation_method = "full" });
        var members = (await parent.ReadJsonAsync()).GetProperty("data").GetProperty("members");

        Assert.Equal(HttpStatusCode.Created, child.StatusCode);
        Assert.Equal("Member added", childJson.GetProperty("message").GetString());
        Assert.Equal(1, childJson.GetProperty("data").GetProperty("members").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, parent.StatusCode);
        Assert.Equal(2, members.GetArrayLength());
        var first = members[0];
        var second = members[1];
        Assert.Equal((world.Tenant.ToString(), true, "100.0000", "full", 0, "own_year"), (first.GetProperty("member_tenant_id").GetString(), first.GetProperty("is_parent").GetBoolean(), first.GetProperty("ownership_percentage").GetString(), first.GetProperty("consolidation_method").GetString(), first.GetProperty("fiscal_year_offset_months").GetInt32(), first.GetProperty("consolidation_basis").GetString()));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("tax_rate").ValueKind);
        Assert.Equal(JsonValueKind.Null, first.GetProperty("holder_tenant_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, first.GetProperty("name").ValueKind);
        Assert.Equal((world.Foreign.ToString(), false, "75.5000", "proportional", -3, "interim_twelve_months"), (second.GetProperty("member_tenant_id").GetString(), second.GetProperty("is_parent").GetBoolean(), second.GetProperty("ownership_percentage").GetString(), second.GetProperty("consolidation_method").GetString(), second.GetProperty("fiscal_year_offset_months").GetInt32(), second.GetProperty("consolidation_basis").GetString()));
        Assert.Equal("24.0000", second.GetProperty("tax_rate").GetString());
        Assert.Equal(world.Tenant.ToString(), second.GetProperty("holder_tenant_id").GetString());
    }

    [Fact]
    public async Task AddMember_RejectsInvalidInputWith422AndAnUnknownGroupWith404()
    {
        var (http, world) = await SetUpAsync("CgMemberInvalid");
        using var client = http;
        var id = await client.CreateConsolidationGroupAsync("Invalid");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        var path = $"{ConsolidationGroupsRoot}/{id}/members";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var unknownTenant = await client.PostAsJsonAsync(path, new { member_tenant_id = Guid.NewGuid(), ownership_percentage = 50, consolidation_method = "full" });
        using var foreign = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Foreign, ownership_percentage = 50, consolidation_method = "full" });
        using var duplicate = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, ownership_percentage = 50, consolidation_method = "full" });
        using var bad = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, ownership_percentage = 0, consolidation_method = "x", fiscal_year_offset_months = 12, consolidation_basis = "x", tax_rate = 101 });
        using var tooMuch = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, ownership_percentage = 100.5, consolidation_method = "full" });
        using var decimals = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, ownership_percentage = 1.12345, consolidation_method = "full", tax_rate = 1.12345, fiscal_year_offset_months = -12 });
        using var types = await client.PostAsJsonAsync(path, new { member_tenant_id = "nope", ownership_percentage = "x", consolidation_method = 5, holder_tenant_id = "x", fiscal_year_offset_months = "x", consolidation_basis = 3, tax_rate = "x" });
        using var missing = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{Guid.NewGuid()}/members", new { member_tenant_id = world.Tenant, ownership_percentage = 50, consolidation_method = "full" });

        Assert.All(new[] { empty, unknownTenant, foreign, duplicate, bad, tooMuch, decimals, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("consolidation_method", "member_tenant_id", "ownership_percentage"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("member_tenant_id"), await ErrorKeysAsync(unknownTenant));
        Assert.Equal(Keys("member_tenant_id"), await ErrorKeysAsync(foreign));
        Assert.Equal(Keys("member_tenant_id"), await ErrorKeysAsync(duplicate));
        Assert.Equal(Keys("consolidation_basis", "consolidation_method", "fiscal_year_offset_months", "member_tenant_id", "ownership_percentage", "tax_rate"), await ErrorKeysAsync(bad));
        Assert.Equal(Keys("member_tenant_id", "ownership_percentage"), await ErrorKeysAsync(tooMuch));
        Assert.Equal(Keys("fiscal_year_offset_months", "member_tenant_id", "ownership_percentage", "tax_rate"), await ErrorKeysAsync(decimals));
        Assert.Equal(Keys("consolidation_basis", "consolidation_method", "fiscal_year_offset_months", "holder_tenant_id", "member_tenant_id", "ownership_percentage", "tax_rate"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task UpdateMember_ReplacesTheTermsAndProhibitsTheTenant()
    {
        var (http, world) = await SetUpAsync("CgMemberUpdate");
        using var client = http;
        var id = await client.CreateConsolidationGroupAsync("Updated");
        var memberId = (await client.AddConsolidationMemberAsync(id, world.Tenant)).GetProperty("members")[0].Id();
        var path = $"{ConsolidationGroupsRoot}/{id}/members/{memberId}";

        using var response = await client.PutAsJsonAsync(path, new { ownership_percentage = 60, consolidation_method = "equity", fiscal_year_offset_months = 2, consolidation_basis = "interim_twelve_months", tax_rate = 12.5, holder_tenant_id = world.Foreign });
        var json = await response.ReadJsonAsync();
        var member = json.GetProperty("data").GetProperty("members")[0];
        using var reset = await client.PutAsJsonAsync(path, new { ownership_percentage = 30, consolidation_method = "full", member_tenant_id = (Guid?)null });
        var resetMember = (await reset.ReadJsonAsync()).GetProperty("data").GetProperty("members")[0];
        using var prohibited = await client.PutAsJsonAsync(path, new { member_tenant_id = world.Foreign, ownership_percentage = 30, consolidation_method = "full" });
        using var empty = await client.PutAsJsonAsync(path, new { });
        using var bad = await client.PutAsJsonAsync(path, new { ownership_percentage = 101, consolidation_method = "x", fiscal_year_offset_months = -12, consolidation_basis = "x", tax_rate = 1.12345 });
        using var missingMember = await client.PutAsJsonAsync($"{ConsolidationGroupsRoot}/{id}/members/{Guid.NewGuid()}", new { ownership_percentage = 30, consolidation_method = "full" });
        using var missingGroup = await client.PutAsJsonAsync($"{ConsolidationGroupsRoot}/{Guid.NewGuid()}/members/{memberId}", new { ownership_percentage = 30, consolidation_method = "full" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Member updated", json.GetProperty("message").GetString());
        Assert.Equal(("60.0000", "equity", 2, "interim_twelve_months", "12.5000", world.Foreign.ToString()), (member.GetProperty("ownership_percentage").GetString(), member.GetProperty("consolidation_method").GetString(), member.GetProperty("fiscal_year_offset_months").GetInt32(), member.GetProperty("consolidation_basis").GetString(), member.GetProperty("tax_rate").GetString(), member.GetProperty("holder_tenant_id").GetString()));
        Assert.Equal(("30.0000", "full", 0, "own_year"), (resetMember.GetProperty("ownership_percentage").GetString(), resetMember.GetProperty("consolidation_method").GetString(), resetMember.GetProperty("fiscal_year_offset_months").GetInt32(), resetMember.GetProperty("consolidation_basis").GetString()));
        Assert.Equal(JsonValueKind.Null, resetMember.GetProperty("tax_rate").ValueKind);
        Assert.Equal(JsonValueKind.Null, resetMember.GetProperty("holder_tenant_id").ValueKind);
        Assert.True(resetMember.GetProperty("is_parent").GetBoolean());
        Assert.All(new[] { prohibited, empty, bad }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("member_tenant_id"), await ErrorKeysAsync(prohibited));
        Assert.Equal(Keys("consolidation_method", "ownership_percentage"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("consolidation_basis", "consolidation_method", "fiscal_year_offset_months", "ownership_percentage", "tax_rate"), await ErrorKeysAsync(bad));
        Assert.Equal(HttpStatusCode.NotFound, missingMember.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingGroup.StatusCode);
    }

    [Fact]
    public async Task RemoveMember_RemovesTheMemberWithItsMappingsAcquisitionsAndRelations()
    {
        var (http, world) = await SetUpAsync("CgMemberRemove");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("Removal");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        var members = (await client.AddConsolidationMemberAsync(id, world.Foreign)).GetProperty("members");
        var foreignMember = members.EnumerateArray().Single(m => string.Equals(m.GetProperty("member_tenant_id").GetString(), world.Foreign.ToString(), StringComparison.Ordinal)).Id();
        _ = await CreateRelationAsync(client, id, world.Tenant, world.Foreign);
        using var mapping = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{id}/account-mappings", new { member_tenant_id = world.Foreign, account_id = Guid.NewGuid(), group_account_code = "G1" });
        Assert.Equal(HttpStatusCode.Created, mapping.StatusCode);
        using var acquisition = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{id}/acquisitions", new { member_tenant_id = world.Foreign, acquisition_date = "2026-01-01", net_assets_at_acquisition = 100 });
        Assert.Equal(HttpStatusCode.Created, acquisition.StatusCode);

        using var removed = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{id}/members/{foreignMember}");
        var json = await removed.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{id}/members/{foreignMember}");
        using var missingGroup = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{Guid.NewGuid()}/members/{foreignMember}");
        var shown = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{id}");
        var mappings = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{id}/account-mappings");
        var acquisitions = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{id}/acquisitions");

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal("Member removed", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingGroup.StatusCode);
        Assert.Equal(1, shown.GetProperty("members").GetArrayLength());
        Assert.Equal(0, shown.GetProperty("relations").GetArrayLength());
        Assert.Equal(0, mappings.GetArrayLength());
        Assert.Equal(0, acquisitions.GetArrayLength());
    }

    [Fact]
    public async Task StoreRelation_CreatesTheRelationBetweenTwoMembers()
    {
        var (http, world) = await SetUpAsync("CgRelation");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("Relations");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(id, world.Foreign);
        var path = $"{ConsolidationGroupsRoot}/{id}/relations";

        using var full = await client.PostAsJsonAsync(path, new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = world.Foreign, tolerance_amount = "0.5", currency = " eur ", description = "Trading" });
        var json = await full.ReadJsonAsync();
        var data = json.GetProperty("data");
        using var defaults = await client.PostAsJsonAsync(path, new { entity_a_tenant_id = world.Foreign, entity_b_tenant_id = world.Tenant });
        var defaultData = (await defaults.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, full.StatusCode);
        Assert.Equal("Intercompany relation created", json.GetProperty("message").GetString());
        Assert.Equal((id, world.Tenant.ToString(), world.Foreign.ToString(), "0.5000", "EUR", "Trading"), (data.GetProperty("group_id").GetString(), data.GetProperty("entity_a_tenant_id").GetString(), data.GetProperty("entity_b_tenant_id").GetString(), data.GetProperty("tolerance_amount").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("description").GetString()));
        Assert.Equal(0, data.GetProperty("mappings").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, defaults.StatusCode);
        Assert.Equal("0.0100", defaultData.GetProperty("tolerance_amount").GetString());
        Assert.Equal(JsonValueKind.Null, defaultData.GetProperty("currency").ValueKind);
        Assert.Equal(JsonValueKind.Null, defaultData.GetProperty("description").ValueKind);
    }

    [Fact]
    public async Task StoreRelation_RejectsInvalidInputWith422AndAnUnknownGroupWith404()
    {
        var (http, world) = await SetUpAsync("CgRelationInvalid");
        using var client = http;
        var id = await client.CreateConsolidationGroupAsync("RelationsInvalid");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        var path = $"{ConsolidationGroupsRoot}/{id}/relations";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var same = await client.PostAsJsonAsync(path, new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = world.Tenant });
        using var notMembers = await client.PostAsJsonAsync(path, new { entity_a_tenant_id = Guid.NewGuid(), entity_b_tenant_id = world.Foreign });
        using var bad = await client.PostAsJsonAsync(path, new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = Guid.NewGuid(), tolerance_amount = -1, currency = "eu1", description = new string('d', 5001) });
        using var decimals = await client.PostAsJsonAsync(path, new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = Guid.NewGuid(), tolerance_amount = 1.12345, currency = "EURO" });
        using var types = await client.PostAsJsonAsync(path, new { entity_a_tenant_id = "x", entity_b_tenant_id = 1, tolerance_amount = "x", currency = 5, description = 6 });
        using var missingGroup = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{Guid.NewGuid()}/relations", new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = world.Foreign });

        Assert.All(new[] { empty, same, notMembers, bad, decimals, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("entity_a_tenant_id", "entity_b_tenant_id"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("entity_b_tenant_id"), await ErrorKeysAsync(same));
        Assert.Equal(Keys("entity_a_tenant_id", "entity_b_tenant_id"), await ErrorKeysAsync(notMembers));
        Assert.Equal(Keys("currency", "description", "entity_b_tenant_id", "tolerance_amount"), await ErrorKeysAsync(bad));
        Assert.Equal(Keys("currency", "entity_b_tenant_id", "tolerance_amount"), await ErrorKeysAsync(decimals));
        Assert.Equal(Keys("currency", "description", "entity_a_tenant_id", "entity_b_tenant_id", "tolerance_amount"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, missingGroup.StatusCode);
    }

    [Fact]
    public async Task StoreRelation_WithAnIdempotencyKey_CreatesOnlyOnce()
    {
        var (http, world) = await SetUpAsync("CgRelationIdem");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("RelationIdem");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(id, world.Foreign);
        var key = "cg-rel-" + Guid.NewGuid().ToString("N");
        var body = new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = world.Foreign };

        using var first = await client.PostIdempotentAsync($"{ConsolidationGroupsRoot}/{id}/relations", body, key);
        using var replay = await client.PostIdempotentAsync($"{ConsolidationGroupsRoot}/{id}/relations", body, key);
        var shown = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{id}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, shown.GetProperty("relations").GetArrayLength());
    }

    [Fact]
    public async Task DestroyRelation_DeletesTheRelationWithItsMappings()
    {
        var (http, world) = await SetUpAsync("CgRelationDestroy");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("RelationDestroy");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(id, world.Foreign);
        var relation = await CreateRelationAsync(client, id, world.Tenant, world.Foreign);
        var mappingId = (await AddMappingAsync(client, relation.Id())).GetProperty("mappings")[0].Id();

        using var deleted = await client.DeleteAtAsync($"{ConsolidationRoot}/relations/{relation.Id()}");
        var json = await deleted.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{ConsolidationRoot}/relations/{relation.Id()}");
        using var mappingGone = await client.DeleteAtAsync($"{ConsolidationRoot}/mappings/{mappingId}");
        var shown = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{id}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Intercompany relation deleted", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, mappingGone.StatusCode);
        Assert.Equal(0, shown.GetProperty("relations").GetArrayLength());
    }

    [Fact]
    public async Task StoreMapping_AddsAnAccountMappingToTheRelation()
    {
        var (http, world) = await SetUpAsync("CgMapping");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("Mappings");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(id, world.Foreign);
        var relation = (await CreateRelationAsync(client, id, world.Tenant, world.Foreign)).Id();
        var accountA = Guid.NewGuid();
        var accountB = Guid.NewGuid();
        var path = $"{ConsolidationRoot}/relations/{relation}/mappings";

        using var first = await client.PostAsJsonAsync(path, new { mapping_type = "revenue_cost", account_a_id = accountA, account_b_id = accountB });
        var json = await first.ReadJsonAsync();
        using var second = await client.PostAsJsonAsync(path, new { mapping_type = "investment_equity", account_a_id = accountA });
        var mappings = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("mappings");
        var key = "cg-map-" + Guid.NewGuid().ToString("N");
        using var idem = await client.PostIdempotentAsync(path, new { mapping_type = "receivable_payable", account_a_id = accountA }, key);
        using var replay = await client.PostIdempotentAsync(path, new { mapping_type = "receivable_payable", account_a_id = accountA }, key);
        var final = (await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{id}")).GetProperty("relations")[0].GetProperty("mappings");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("Mapping added", json.GetProperty("message").GetString());
        var firstMapping = Assert.Single(json.GetProperty("data").GetProperty("mappings").EnumerateArray());
        Assert.Equal(("revenue_cost", accountA.ToString(), accountB.ToString()), (firstMapping.GetProperty("mapping_type").GetString(), firstMapping.GetProperty("account_a_id").GetString(), firstMapping.GetProperty("account_b_id").GetString()));
        Assert.Equal(2, mappings.GetArrayLength());
        Assert.Contains(mappings.EnumerateArray(), m => m.GetProperty("account_b_id").ValueKind == JsonValueKind.Null);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(3, final.GetArrayLength());
    }

    [Fact]
    public async Task StoreMapping_RejectsInvalidInputWith422AndAnUnknownRelationWith404()
    {
        var (http, world) = await SetUpAsync("CgMappingInvalid");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("MappingsInvalid");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(id, world.Foreign);
        var relation = (await CreateRelationAsync(client, id, world.Tenant, world.Foreign)).Id();
        var path = $"{ConsolidationRoot}/relations/{relation}/mappings";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var bad = await client.PostAsJsonAsync(path, new { mapping_type = "x", account_a_id = Guid.NewGuid() });
        using var types = await client.PostAsJsonAsync(path, new { mapping_type = 5, account_a_id = "nope", account_b_id = 3 });
        using var missing = await client.PostAsJsonAsync($"{ConsolidationRoot}/relations/{Guid.NewGuid()}/mappings", new { mapping_type = "revenue_cost", account_a_id = Guid.NewGuid() });

        Assert.All(new[] { empty, bad, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("account_a_id", "mapping_type"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("mapping_type"), await ErrorKeysAsync(bad));
        Assert.Equal(Keys("account_a_id", "account_b_id", "mapping_type"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task DestroyMapping_DeletesTheMapping()
    {
        var (http, world) = await SetUpAsync("CgMappingDestroy");
        using var client = http;
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var id = await client.CreateConsolidationGroupAsync("MappingDestroy");
        _ = await client.AddConsolidationMemberAsync(id, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(id, world.Foreign);
        var relation = await CreateRelationAsync(client, id, world.Tenant, world.Foreign);
        var mappingId = (await AddMappingAsync(client, relation.Id())).GetProperty("mappings")[0].Id();

        using var deleted = await client.DeleteAtAsync($"{ConsolidationRoot}/mappings/{mappingId}");
        var json = await deleted.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{ConsolidationRoot}/mappings/{mappingId}");
        var shown = await client.ReadDataAsync($"{ConsolidationGroupsRoot}/{id}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Mapping deleted", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, shown.GetProperty("relations")[0].GetProperty("mappings").GetArrayLength());
    }

    [Fact]
    public async Task Groups_AreIsolatedBetweenTenants()
    {
        var (http, world) = await SetUpAsync("CgIsolation");
        using var client = http;
        var mine = await client.CreateConsolidationGroupAsync("Mine");
        var (otherHttp, other) = await SetUpAsync("CgIsolationOther");
        using var theirsClient = otherHttp;
        await factory.GrantMembershipAsync(other.OwnerEmail, other.Foreign);
        var theirs = await theirsClient.CreateConsolidationGroupAsync("Theirs");
        _ = await theirsClient.AddConsolidationMemberAsync(theirs, other.Tenant);
        _ = await theirsClient.AddConsolidationMemberAsync(theirs, other.Foreign);
        var theirRelation = await CreateRelationAsync(theirsClient, theirs, other.Tenant, other.Foreign);
        var theirMapping = (await AddMappingAsync(theirsClient, theirRelation.Id())).GetProperty("mappings")[0].Id();
        var memberBody = new { member_tenant_id = world.Tenant, ownership_percentage = 50, consolidation_method = "full" };

        var list = await client.ReadDataAsync(ConsolidationGroupsRoot);
        using var show = await client.GetAtAsync($"{ConsolidationGroupsRoot}/{theirs}");
        using var update = await client.PutAsJsonAsync($"{ConsolidationGroupsRoot}/{theirs}", new { notes = "x" });
        using var addMember = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{theirs}/members", memberBody);
        // An update prohibits the company, so its body has only the terms and reaches the look up of the group
        using var updateMember = await client.PutAsJsonAsync($"{ConsolidationGroupsRoot}/{theirs}/members/{Guid.NewGuid()}", new { ownership_percentage = 50, consolidation_method = "full" });
        using var removeMember = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{theirs}/members/{Guid.NewGuid()}");
        using var storeRelation = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{theirs}/relations", new { entity_a_tenant_id = world.Tenant, entity_b_tenant_id = world.Foreign });
        using var storeMapping = await client.PostAsJsonAsync($"{ConsolidationRoot}/relations/{theirRelation.Id()}/mappings", new { mapping_type = "revenue_cost", account_a_id = Guid.NewGuid() });
        using var destroyRelation = await client.DeleteAtAsync($"{ConsolidationRoot}/relations/{theirRelation.Id()}");
        using var destroyMapping = await client.DeleteAtAsync($"{ConsolidationRoot}/mappings/{theirMapping}");
        using var destroy = await client.DeleteAtAsync($"{ConsolidationGroupsRoot}/{theirs}");
        using var foreignTenant = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{mine}/members", new { member_tenant_id = other.Tenant, ownership_percentage = 50, consolidation_method = "full" });
        var theirsStillThere = await theirsClient.ReadDataAsync($"{ConsolidationGroupsRoot}/{theirs}");

        Assert.Equal([mine], list.EnumerateArray().Select(g => g.Id()));
        Assert.All(new[] { show, update, addMember, updateMember, removeMember, storeMapping, destroyRelation, destroyMapping, destroy }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(HttpStatusCode.NotFound, storeRelation.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignTenant.StatusCode);
        Assert.Equal(Keys("member_tenant_id"), await ErrorKeysAsync(foreignTenant));
        Assert.Equal(2, theirsStillThere.GetProperty("members").GetArrayLength());
        Assert.Equal(1, theirsStillThere.GetProperty("relations").GetArrayLength());
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("CgAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.CreateConsolidationGroupAsync("Access");
        var random = Guid.NewGuid();
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { ConsolidationGroupsRoot, $"{ConsolidationGroupsRoot}/{id}" })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        var writes = new (HttpMethod Method, string Path)[]
        {
            (HttpMethod.Post, ConsolidationGroupsRoot),
            (HttpMethod.Put, $"{ConsolidationGroupsRoot}/{id}"),
            (HttpMethod.Delete, $"{ConsolidationGroupsRoot}/{id}"),
            (HttpMethod.Post, $"{ConsolidationGroupsRoot}/{id}/members"),
            (HttpMethod.Put, $"{ConsolidationGroupsRoot}/{id}/members/{random}"),
            (HttpMethod.Delete, $"{ConsolidationGroupsRoot}/{id}/members/{random}"),
            (HttpMethod.Post, $"{ConsolidationGroupsRoot}/{id}/relations"),
            (HttpMethod.Delete, $"{ConsolidationRoot}/relations/{random}"),
            (HttpMethod.Post, $"{ConsolidationRoot}/relations/{random}/mappings"),
            (HttpMethod.Delete, $"{ConsolidationRoot}/mappings/{random}"),
        };
        foreach (var (method, path) in writes)
        {
            using var anonymousWrite = await SendAsync(anonymous, method, path);
            using var deniedWrite = await SendAsync(denied, method, path);
            using var readerWrite = await SendAsync(reader, method, path);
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
            (HttpMethod.Post, ConsolidationGroupsRoot),
            (HttpMethod.Put, $"{ConsolidationGroupsRoot}/{id}"),
            (HttpMethod.Delete, $"{ConsolidationGroupsRoot}/{id}"),
            (HttpMethod.Post, $"{ConsolidationGroupsRoot}/{id}/members"),
            (HttpMethod.Delete, $"{ConsolidationRoot}/relations/{id}"),
        })
        {
            using var response = await SendAsync(client, method, path);
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    private static string[] Keys(params string[] names) => [.. names.Order(StringComparer.Ordinal)];

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string path)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(new { }) };
        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> CreateRelationAsync(HttpClient client, string groupId, Guid entityA, Guid entityB)
    {
        using var response = await client.PostAsJsonAsync($"{ConsolidationGroupsRoot}/{groupId}/relations", new { entity_a_tenant_id = entityA, entity_b_tenant_id = entityB });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> AddMappingAsync(HttpClient client, string relationId)
    {
        using var response = await client.PostAsJsonAsync($"{ConsolidationRoot}/relations/{relationId}/mappings", new { mapping_type = "receivable_payable", account_a_id = Guid.NewGuid(), account_b_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private async Task<(HttpClient Client, LedgerWorld World)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        await factory.UseEuroAccountingAsync(world);
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world);
    }
}

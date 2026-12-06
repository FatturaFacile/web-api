// <copyright file="LedgerAccountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAccountsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsTheAccountWithItsDefaults()
    {
        var world = await factory.SeedLedgerWorldAsync("AccCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(AccountsRoot, AccountBody("1000"));
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.True(json.GetProperty("success").GetBoolean());
        Assert.Equal(("1000", "Account 1000", "asset", "debit"), (data.GetProperty("account_code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("account_type").GetString(), data.GetProperty("normal_balance").GetString()));
        Assert.Equal(("Account 1000", "standard", "EUR", "it_general_ledger"), (data.GetProperty("account_name").GetString(), data.GetProperty("account_class").GetString(), data.GetProperty("currency").GetString(), "it_general_ledger"));
        Assert.Equal(1, data.GetProperty("level").GetInt32());
        Assert.Equal("1000", data.GetProperty("hierarchy_path").GetString());
        Assert.True(data.GetProperty("is_postable").GetBoolean());
        Assert.True(data.GetProperty("allows_manual_posting").GetBoolean());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.False(data.GetProperty("is_system").GetBoolean());
        Assert.False(data.TryGetProperty("outgoing_mappings", out _));
    }

    [Fact]
    public async Task Create_StoresEveryOptionalField()
    {
        var world = await factory.SeedLedgerWorldAsync("AccFields");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var extra = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["description"] = "Petty cash",
            ["account_class"] = "detail",
            ["currency"] = "chf",
            ["open_items_enabled"] = true,
            ["allowed_currencies"] = new[] { "chf", "eur" },
            ["is_postable"] = false,
            ["is_reconciliation_account"] = true,
            ["reconciliation_type"] = "bank",
            ["is_cost_center_mandatory"] = true,
            ["is_active"] = false,
            ["template_code"] = "ch_kmu_pme",
            ["statutory_code"] = "OR 959a",
            ["reporting_class"] = "cash",
        };

        var data = await http.CreateAccountAsync("1100", configure: extra);

        Assert.Equal("Petty cash", data.GetProperty("description").GetString());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal(["CHF", "EUR"], data.GetProperty("allowed_currencies").EnumerateArray().Select(c => c.GetString()));
        Assert.False(data.GetProperty("is_postable").GetBoolean());
        Assert.False(data.GetProperty("allows_manual_posting").GetBoolean());
        Assert.True(data.GetProperty("is_reconciliation_account").GetBoolean());
        Assert.Equal("bank", data.GetProperty("reconciliation_type").GetString());
        Assert.False(data.GetProperty("is_active").GetBoolean());
        Assert.Equal(("ch_kmu_pme", "OR 959a", "cash"), (data.GetProperty("template_code").GetString(), data.GetProperty("statutory_code").GetString(), data.GetProperty("reporting_class").GetString()));
    }

    [Fact]
    public async Task Create_BuildsTheHierarchy()
    {
        var world = await factory.SeedLedgerWorldAsync("AccTree");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var parent = await http.CreateAccountAsync("1");
        var child = await http.CreateAccountAsync("10", parent.Id());
        var leaf = await http.CreateAccountAsync("100", child.Id());

        Assert.Equal(parent.Id(), child.GetProperty("parent_account_id").GetString());
        Assert.Equal(2, child.GetProperty("level").GetInt32());
        Assert.Equal(3, leaf.GetProperty("level").GetInt32());
        Assert.Equal("1/10/100", leaf.GetProperty("hierarchy_path").GetString());
    }

    [Fact]
    public async Task Create_AcceptsTheAccountNameAlias()
    {
        var world = await factory.SeedLedgerWorldAsync("AccAlias");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(AccountsRoot, new { account_code = "7", account_name = "Aliased", account_type = "expense", normal_balance = "debit" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Aliased", data.GetProperty("name").GetString());
    }

    [Fact]
    public async Task Create_RejectsInvalidPayloadsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("AccInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("1000");

        using var empty = await http.PostAsJsonAsync(AccountsRoot, new { });
        using var duplicate = await http.PostAsJsonAsync(AccountsRoot, AccountBody("1000"));
        using var badType = await http.PostAsJsonAsync(AccountsRoot, AccountBody("2000", "bogus"));
        using var badParent = await http.PostAsJsonAsync(AccountsRoot, AccountBody("2001", parentId: Guid.NewGuid().ToString()));
        using var badCurrency = await http.PostAsJsonAsync(AccountsRoot, new { account_code = "2002", name = "x", account_type = "asset", normal_balance = "debit", currency = "EU", allowed_currencies = new[] { "EUR", "E1" } });
        using var wrongTypes = await http.PostAsJsonAsync(AccountsRoot, new { account_code = 5, name = "x", account_type = "asset", normal_balance = "debit", is_postable = "maybe", parent_account_id = "not-a-guid" });
        using var badReporting = await http.PostAsJsonAsync(AccountsRoot, new { account_code = "2003", name = "x", account_type = "asset", normal_balance = "debit", reporting_class = "bogus" });
        using var badReferences = await http.PostAsJsonAsync(AccountsRoot, new { account_code = "2004", name = "x", account_type = "asset", normal_balance = "debit", vat_code_id = Guid.Empty, default_cost_center_id = Guid.Empty });

        Assert.All(new[] { empty, duplicate, badType, badParent, badCurrency, wrongTypes, badReporting, badReferences }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(emptyErrors.TryGetProperty("account_code", out _));
        Assert.True(emptyErrors.TryGetProperty("account_type", out _));
        Assert.True(emptyErrors.TryGetProperty("normal_balance", out _));
        Assert.True((await duplicate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("account_code", out _));
        Assert.True((await badType.ReadJsonAsync()).GetProperty("errors").TryGetProperty("account_type", out _));
        Assert.True((await badParent.ReadJsonAsync()).GetProperty("errors").TryGetProperty("parent_account_id", out _));
        var currencyErrors = (await badCurrency.ReadJsonAsync()).GetProperty("errors");
        Assert.True(currencyErrors.TryGetProperty("currency", out _));
        Assert.True(currencyErrors.TryGetProperty("allowed_currencies.1", out _));
        var typeErrors = (await wrongTypes.ReadJsonAsync()).GetProperty("errors");
        Assert.True(typeErrors.TryGetProperty("account_code", out _));
        Assert.True(typeErrors.TryGetProperty("is_postable", out _));
        Assert.True(typeErrors.TryGetProperty("parent_account_id", out _));
        Assert.True((await badReporting.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reporting_class", out _));
        var referenceErrors = (await badReferences.ReadJsonAsync()).GetProperty("errors");
        Assert.True(referenceErrors.TryGetProperty("vat_code_id", out _));
        Assert.True(referenceErrors.TryGetProperty("default_cost_center_id", out _));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheAccountOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("AccIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "acc-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(AccountsRoot, AccountBody("1000"), key);
        using var replay = await http.PostIdempotentAsync(AccountsRoot, AccountBody("1000"), key);
        var list = await http.ReadDataAsync(AccountsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Show_ReturnsTheAccountWithBreadcrumbsAndMappings()
    {
        var world = await factory.SeedLedgerWorldAsync("AccShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parent = await http.CreateAccountAsync("1");
        var child = await http.CreateAccountAsync("10", parent.Id());
        _ = await http.CreateMappingAsync(MappingBody(child.Id()));

        using var response = await http.GetAtAsync($"{AccountsRoot}/{child.Id()}");
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        var meta = json.GetProperty("meta");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("10", data.GetProperty("account_code").GetString());
        Assert.Equal(1, data.GetProperty("outgoing_mappings").GetArrayLength());
        Assert.Equal(0, data.GetProperty("incoming_mappings").GetArrayLength());
        Assert.Equal(["1", "10"], meta.GetProperty("breadcrumbs").EnumerateArray().Select(b => b.GetProperty("account_code").GetString()));
        Assert.False(meta.GetProperty("has_postings").GetBoolean());
    }

    [Fact]
    public async Task Show_ReturnsTheIncomingMappingsOfATarget()
    {
        var world = await factory.SeedLedgerWorldAsync("AccIncoming");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        var target = await http.CreateAccountAsync("22.02");
        var body = MappingBody(source.Id());
        body["target_account_id"] = target.Id();
        _ = await http.CreateMappingAsync(body);

        var data = await http.ReadDataAsync($"{AccountsRoot}/{target.Id()}");

        var incoming = Assert.Single(data.GetProperty("incoming_mappings").EnumerateArray());
        Assert.Equal("1000", incoming.GetProperty("source_account_code").GetString());
    }

    [Fact]
    public async Task Show_ReturnsNotFoundForAnUnknownAccountOrAnotherTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("AccShow404");
        var other = await factory.SeedLedgerWorldAsync("AccShowOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateAccountAsync("1000");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await http.GetAtAsync($"{AccountsRoot}/{Guid.NewGuid()}");
        using var hidden = await http.GetAtAsync($"{AccountsRoot}/{foreign.Id()}");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Fact]
    public async Task Update_WithPutChangesTheFieldsThatWereSent()
    {
        var world = await factory.SeedLedgerWorldAsync("AccPut");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await http.CreateAccountAsync("1000", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["description"] = "Keep" });

        using var response = await http.PutAsJsonAsync($"{AccountsRoot}/{account.Id()}", new { account_code = "1000", account_type = "asset", normal_balance = "debit", name = "Renamed", is_active = false });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("Renamed", "Keep", false), (data.GetProperty("name").GetString(), data.GetProperty("description").GetString(), data.GetProperty("is_active").GetBoolean()));
    }

    [Fact]
    public async Task Update_WithPatchBehavesLikePut()
    {
        var world = await factory.SeedLedgerWorldAsync("AccPatch");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await http.CreateAccountAsync("1000");

        using var response = await http.PatchAsJsonAsync($"{AccountsRoot}/{account.Id()}", new { account_code = "1001", name = "N", account_type = "asset", normal_balance = "debit", description = "Patched" });
        using var missingFields = await http.PatchAsJsonAsync($"{AccountsRoot}/{account.Id()}", new { description = "Only" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("1001", "Patched"), (data.GetProperty("account_code").GetString(), data.GetProperty("description").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingFields.StatusCode);
    }

    [Fact]
    public async Task Update_ReparentsTheAccountAndRefreshesTheSubtree()
    {
        var world = await factory.SeedLedgerWorldAsync("AccReparent");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await http.CreateAccountAsync("1");
        var second = await http.CreateAccountAsync("2");
        var child = await http.CreateAccountAsync("10", first.Id());
        var leaf = await http.CreateAccountAsync("100", child.Id());

        using var moved = await http.PutAsJsonAsync($"{AccountsRoot}/{child.Id()}", new { account_code = "20", name = "N", account_type = "asset", normal_balance = "debit", parent_account_id = second.Id() });
        var data = await http.ReadDataAsync($"{AccountsRoot}/{leaf.Id()}");

        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.Equal("2/20/100", data.GetProperty("hierarchy_path").GetString());
        Assert.Equal(3, data.GetProperty("level").GetInt32());
    }

    [Fact]
    public async Task Update_RejectsAParentThatCreatesACycleAndADuplicateCode()
    {
        var world = await factory.SeedLedgerWorldAsync("AccCycle");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var root = await http.CreateAccountAsync("1");
        var child = await http.CreateAccountAsync("10", root.Id());

        using var cycle = await http.PutAsJsonAsync($"{AccountsRoot}/{root.Id()}", new { account_code = "1", name = "N", account_type = "asset", normal_balance = "debit", parent_account_id = child.Id() });
        using var self = await http.PutAsJsonAsync($"{AccountsRoot}/{root.Id()}", new { account_code = "1", name = "N", account_type = "asset", normal_balance = "debit", parent_account_id = root.Id() });
        using var duplicate = await http.PutAsJsonAsync($"{AccountsRoot}/{root.Id()}", new { account_code = "10", name = "N", account_type = "asset", normal_balance = "debit" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, cycle.StatusCode);
        Assert.True((await cycle.ReadJsonAsync()).GetProperty("errors").TryGetProperty("parent_account_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundForUnknownAndForeignAccounts()
    {
        var world = await factory.SeedLedgerWorldAsync("AccUpd404");
        var other = await factory.SeedLedgerWorldAsync("AccUpdOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateAccountAsync("1000");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { account_code = "9", name = "N", account_type = "asset", normal_balance = "debit" };

        using var missing = await http.PutAsJsonAsync($"{AccountsRoot}/{Guid.NewGuid()}", body);
        using var hidden = await http.PutAsJsonAsync($"{AccountsRoot}/{foreign.Id()}", body);

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Fact]
    public async Task Move_PlacesTheAccountUnderANewParentOrAtTheTop()
    {
        var world = await factory.SeedLedgerWorldAsync("AccMove");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await http.CreateAccountAsync("1");
        var second = await http.CreateAccountAsync("2");
        var child = await http.CreateAccountAsync("10", first.Id());
        var leaf = await http.CreateAccountAsync("100", child.Id());

        using var moved = await http.PostAsJsonAsync($"{AccountsRoot}/{child.Id()}/move", new { parent_account_id = second.Id() });
        var movedData = (await moved.ReadJsonAsync()).GetProperty("data");
        using var promoted = await http.PostAsJsonAsync($"{AccountsRoot}/{child.Id()}/move", new { parent_account_id = (string?)null });
        var leafData = await http.ReadDataAsync($"{AccountsRoot}/{leaf.Id()}");

        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.Equal("2/10", movedData.GetProperty("hierarchy_path").GetString());
        Assert.Equal(HttpStatusCode.OK, promoted.StatusCode);
        Assert.Equal("10/100", leafData.GetProperty("hierarchy_path").GetString());
        Assert.Equal(2, leafData.GetProperty("level").GetInt32());
    }

    [Fact]
    public async Task Move_RejectsInvalidMoves()
    {
        var world = await factory.SeedLedgerWorldAsync("AccMoveBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var root = await http.CreateAccountAsync("1");
        var child = await http.CreateAccountAsync("10", root.Id());

        using var cycle = await http.PostAsJsonAsync($"{AccountsRoot}/{root.Id()}/move", new { parent_account_id = child.Id() });
        using var unknownParent = await http.PostAsJsonAsync($"{AccountsRoot}/{child.Id()}/move", new { parent_account_id = Guid.NewGuid() });
        using var wrongType = await http.PostAsJsonAsync($"{AccountsRoot}/{child.Id()}/move", new { parent_account_id = 12 });
        using var missing = await http.PostAsJsonAsync($"{AccountsRoot}/{Guid.NewGuid()}/move", new { parent_account_id = (string?)null });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, cycle.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownParent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesALeafAccount()
    {
        var world = await factory.SeedLedgerWorldAsync("AccDelete");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await http.CreateAccountAsync("1000");

        using var delete = await http.DeleteAtAsync($"{AccountsRoot}/{account.Id()}");
        using var again = await http.DeleteAtAsync($"{AccountsRoot}/{account.Id()}");
        using var show = await http.GetAtAsync($"{AccountsRoot}/{account.Id()}");
        var json = await delete.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.True(json.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
    }

    [Fact]
    public async Task Delete_RefusesAnAccountWithSubAccountsWith409()
    {
        var world = await factory.SeedLedgerWorldAsync("AccDelParent");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parent = await http.CreateAccountAsync("1");
        _ = await http.CreateAccountAsync("10", parent.Id());

        using var delete = await http.DeleteAtAsync($"{AccountsRoot}/{parent.Id()}");
        using var show = await http.GetAtAsync($"{AccountsRoot}/{parent.Id()}");

        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundForForeignAccounts()
    {
        var world = await factory.SeedLedgerWorldAsync("AccDelForeign");
        var other = await factory.SeedLedgerWorldAsync("AccDelOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateAccountAsync("1000");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delete = await http.DeleteAtAsync($"{AccountsRoot}/{foreign.Id()}");
        using var stillThere = await otherHttp.GetAtAsync($"{AccountsRoot}/{foreign.Id()}");

        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, stillThere.StatusCode);
    }

    [Fact]
    public async Task List_FiltersSortsAndPaginates()
    {
        var world = await factory.SeedLedgerWorldAsync("AccList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("3000", type: "liability", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_postable"] = false, ["template_code"] = "ch_kmu_pme", ["statutory_code"] = "OR 959" });
        _ = await http.CreateAccountAsync("1000");
        _ = await http.CreateAccountAsync("2000", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_active"] = false });

        var all = await http.ReadDataAsync(AccountsRoot);
        var liabilities = await http.ReadDataAsync(AccountsRoot + "?type=liability");
        var inactive = await http.ReadDataAsync(AccountsRoot + "?active=false");
        var active = await http.ReadDataAsync(AccountsRoot + "?active=1");
        var postable = await http.ReadDataAsync(AccountsRoot + "?postable=0");
        var template = await http.ReadDataAsync(AccountsRoot + "?template_code=ch_kmu_pme");
        var searched = await http.ReadDataAsync(AccountsRoot + "?search=or%20959");
        var descending = await http.ReadDataAsync(AccountsRoot + "?sort_by=account_code&sort_dir=desc");
        var firstPage = await http.GetAtAsync(AccountsRoot + "?per_page=2");
        var meta = (await firstPage.ReadJsonAsync()).GetProperty("meta");

        Assert.Equal(["1000", "2000", "3000"], all.Codes());
        Assert.Equal(["3000"], liabilities.Codes());
        Assert.Equal(["2000"], inactive.Codes());
        Assert.Equal(["1000", "3000"], active.Codes());
        Assert.Equal(["3000"], postable.Codes());
        Assert.Equal(["3000"], template.Codes());
        Assert.Equal(["3000"], searched.Codes());
        Assert.Equal(["3000", "2000", "1000"], descending.Codes());
        Assert.Equal((2, 3, 2), (meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32()));
    }

    [Fact]
    public async Task List_UsesAPageSizeOf50ByDefaultAndReturnsGridValues()
    {
        var world = await factory.SeedLedgerWorldAsync("AccGrid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("1000");
        _ = await http.CreateAccountAsync("2000", type: "liability");
        _ = await http.CreateAccountAsync("2001", type: "liability");

        using var page = await http.GetAtAsync(AccountsRoot);
        using var values = await http.GetAtAsync(AccountsRoot + "?grid_values=account_type");
        var meta = (await page.ReadJsonAsync()).GetProperty("meta");
        var counts = (await values.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);

        Assert.Equal(50, meta.GetProperty("per_page").GetInt32());
        Assert.Equal(1, counts["asset"]);
        Assert.Equal(2, counts["liability"]);
    }

    [Fact]
    public async Task List_DoesNotShowTheAccountsOfAnotherTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("AccIsolation");
        var other = await factory.SeedLedgerWorldAsync("AccIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await otherHttp.CreateAccountAsync("9999");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("1000");

        var own = await http.ReadDataAsync(AccountsRoot);
        var tree = await http.ReadDataAsync(TreeRoot);

        Assert.Equal(["1000"], own.Codes());
        Assert.Equal(["1000"], tree.Codes());
    }

    [Fact]
    public async Task SameCodeCanExistInTwoTenants()
    {
        var world = await factory.SeedLedgerWorldAsync("AccSameCode");
        var other = await factory.SeedLedgerWorldAsync("AccSameCodeOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await otherHttp.CreateAccountAsync("1000");
        var own = await http.CreateAccountAsync("1000");

        Assert.Equal("1000", own.GetProperty("account_code").GetString());
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedLedgerWorldAsync("AccAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await owner.CreateAccountAsync("1000");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = account.Id();
        var body = AccountBody("5000");
        var update = new { account_code = "1000", name = "N", account_type = "asset", normal_balance = "debit" };

        using var anonymousList = await anonymous.GetAtAsync(AccountsRoot);
        using var anonymousCreate = await anonymous.PostAsJsonAsync(AccountsRoot, body);
        using var deniedList = await denied.GetAtAsync(AccountsRoot);
        using var deniedShow = await denied.GetAtAsync($"{AccountsRoot}/{id}");
        using var deniedCreate = await denied.PostAsJsonAsync(AccountsRoot, body);
        using var readerList = await reader.GetAtAsync(AccountsRoot);
        using var readerShow = await reader.GetAtAsync($"{AccountsRoot}/{id}");
        using var readerCreate = await reader.PostAsJsonAsync(AccountsRoot, body);
        using var readerUpdate = await reader.PutAsJsonAsync($"{AccountsRoot}/{id}", update);
        using var readerPatch = await reader.PatchAsJsonAsync($"{AccountsRoot}/{id}", update);
        using var readerMove = await reader.PostAsJsonAsync($"{AccountsRoot}/{id}/move", new { parent_account_id = (string?)null });
        using var readerDelete = await reader.DeleteAtAsync($"{AccountsRoot}/{id}");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerMove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(AccountsRoot, new { });
        using var update = await client.PutAsJsonAsync($"{AccountsRoot}/{id}", new { });
        using var move = await client.PostAsJsonAsync($"{AccountsRoot}/{id}/move", new { });
        using var delete = await client.DeleteAtAsync($"{AccountsRoot}/{id}");

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)update.StatusCode);
        Assert.Equal(419, (int)move.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }
}

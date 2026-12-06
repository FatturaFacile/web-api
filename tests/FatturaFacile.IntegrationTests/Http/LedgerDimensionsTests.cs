// <copyright file="LedgerDimensionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerDimensionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public static TheoryData<string> Roots => [CostCentersRoot, ProfitCentersRoot];

    [Theory]
    [MemberData(nameof(Roots))]
    public async Task Create_ReturnsA201WithAnActiveCenter(string root)
    {
        var world = await factory.SeedLedgerWorldAsync(Tag("DimCreate", root));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(root, new { code = "  C-1 ", name = "Marketing" });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(json.GetProperty("success").GetBoolean());
        Assert.Equal(("C-1", "Marketing", true), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("is_active").GetBoolean()));
        Assert.True(Guid.TryParse(data.GetProperty("id").GetString(), out _));
    }

    [Theory]
    [MemberData(nameof(Roots))]
    public async Task Create_CanStartInactive(string root)
    {
        var world = await factory.SeedLedgerWorldAsync(Tag("DimInactive", root));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(root, new { code = "C-1", name = "Marketing", is_active = false });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False((await response.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
    }

    [Theory]
    [MemberData(nameof(Roots))]
    public async Task Create_RejectsInvalidFieldsWith422(string root)
    {
        var world = await factory.SeedLedgerWorldAsync(Tag("DimInvalid", root));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostAsJsonAsync(root, new { code = "C-1", name = "Marketing" });

        using var empty = await http.PostAsJsonAsync(root, new { });
        using var tooLong = await http.PostAsJsonAsync(root, new { code = new string('c', 51), name = new string('n', 256) });
        using var duplicate = await http.PostAsJsonAsync(root, new { code = "C-1", name = "Again" });
        using var wrongTypes = await http.PostAsJsonAsync(root, new { code = 5, name = "x", is_active = "maybe" });
        using var nullActive = await http.PostAsJsonAsync(root, new { code = "C-2", name = "x", is_active = (bool?)null });

        Assert.All(new[] { empty, tooLong, duplicate, wrongTypes, nullActive }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["code", "name"], (await empty.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(["code", "name"], (await tooLong.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.True((await duplicate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("code", out _));
        Assert.Equal(["code", "is_active"], (await wrongTypes.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.True((await nullActive.ReadJsonAsync()).GetProperty("errors").TryGetProperty("is_active", out _));
    }

    [Fact]
    public async Task Create_TheSameCodeIsFreeInTheOtherKindAndInAnotherTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("DimSameCode");
        var other = await factory.SeedLedgerWorldAsync("DimSameCodeOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await http.CreateCostCenterAsync("C-1");

        using var profit = await http.PostAsJsonAsync(ProfitCentersRoot, new { code = "C-1", name = "Same code" });
        using var foreign = await otherHttp.PostAsJsonAsync(CostCentersRoot, new { code = "C-1", name = "Same code" });

        Assert.Equal(HttpStatusCode.Created, profit.StatusCode);
        Assert.Equal(HttpStatusCode.Created, foreign.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheCenterOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("DimIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "cc-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(CostCentersRoot, new { code = "C-1", name = "Marketing" }, key);
        using var replay = await http.PostIdempotentAsync(CostCentersRoot, new { code = "C-1", name = "Marketing" }, key);
        var list = await http.ReadDataAsync(CostCentersRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Theory]
    [MemberData(nameof(Roots))]
    public async Task Update_ChangesOnlyTheFieldsThatAreSent(string root)
    {
        var world = await factory.SeedLedgerWorldAsync(Tag("DimUpdate", root));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await http.PostAsJsonAsync(root, new { code = "C-1", name = "Marketing" });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var renamed = await http.PutAsJsonAsync($"{root}/{id}", new { name = "Sales" });
        using var deactivated = await http.PutAsJsonAsync($"{root}/{id}", new { is_active = false });
        using var recoded = await http.PutAsJsonAsync($"{root}/{id}", new { code = "C-2" });
        using var same = await http.PutAsJsonAsync($"{root}/{id}", new { code = "C-2", name = "Sales" });
        var data = (await recoded.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal("Sales", (await renamed.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.False((await deactivated.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.Equal(("C-2", "Sales", false), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Roots))]
    public async Task Update_RejectsATakenCodeABlankNameAndAnUnknownCenter(string root)
    {
        var world = await factory.SeedLedgerWorldAsync(Tag("DimUpdateBad", root));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostAsJsonAsync(root, new { code = "C-1", name = "Marketing" });
        using var second = await http.PostAsJsonAsync(root, new { code = "C-2", name = "Sales" });
        var id = (await second.ReadJsonAsync()).GetProperty("data").Id();

        using var taken = await http.PutAsJsonAsync($"{root}/{id}", new { code = "C-1" });
        using var blank = await http.PutAsJsonAsync($"{root}/{id}", new { name = " " });
        using var unknown = await http.PutAsJsonAsync($"{root}/{Guid.NewGuid()}", new { name = "Ghost" });
        using var invalidUnknown = await http.PutAsJsonAsync($"{root}/{Guid.NewGuid()}", new { name = " " });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).GetProperty("errors").TryGetProperty("code", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidUnknown.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Roots))]
    public async Task Update_OfACenterOfAnotherTenantAnswers404(string root)
    {
        var world = await factory.SeedLedgerWorldAsync(Tag("DimForeign", root));
        var other = await factory.SeedLedgerWorldAsync(Tag("DimForeignOther", root));
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var created = await otherHttp.PostAsJsonAsync(root, new { code = "C-1", name = "Foreign" });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PutAsJsonAsync($"{root}/{id}", new { name = "Hijacked" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_ShowsTheCostCentersByCodeWithTheirActiveFilter()
    {
        var world = await factory.SeedLedgerWorldAsync("DimList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateCostCenterAsync("C-2");
        _ = await http.CreateCostCenterAsync("C-1");
        using var retired = await http.PostAsJsonAsync(CostCentersRoot, new { code = "C-3", name = "Retired", is_active = false });
        _ = await http.PostAsJsonAsync(ProfitCentersRoot, new { code = "P-1", name = "Profit" });

        var all = await http.ReadDataAsync(CostCentersRoot);
        var active = await http.ReadDataAsync(CostCentersRoot + "?active=true");
        var inactive = await http.ReadDataAsync(CostCentersRoot + "?active=false");
        var descending = await http.ReadDataAsync(CostCentersRoot + "?sort_by=code&sort_dir=desc");
        var profits = await http.ReadDataAsync(ProfitCentersRoot);

        Assert.Equal(["C-1", "C-2", "C-3"], Codes(all));
        Assert.Equal(["C-1", "C-2"], Codes(active));
        Assert.Equal(["C-3"], Codes(inactive));
        Assert.Equal(["C-3", "C-2", "C-1"], Codes(descending));
        Assert.Equal(["P-1"], Codes(profits));
    }

    [Fact]
    public async Task List_ProfitCentersFilterByActiveAndPage()
    {
        var world = await factory.SeedLedgerWorldAsync("DimProfitList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostAsJsonAsync(ProfitCentersRoot, new { code = "P-1", name = "One" });
        _ = await http.PostAsJsonAsync(ProfitCentersRoot, new { code = "P-2", name = "Two", is_active = false });
        _ = await http.PostAsJsonAsync(ProfitCentersRoot, new { code = "P-3", name = "Three" });

        var inactive = await http.ReadDataAsync(ProfitCentersRoot + "?active=0");
        using var page = await http.GetAtAsync(ProfitCentersRoot + "?per_page=2&page=2");
        var json = await page.ReadJsonAsync();
        var meta = json.GetProperty("meta");

        Assert.Equal(["P-2"], Codes(inactive));
        Assert.Equal(["P-3"], Codes(json.GetProperty("data")));
        Assert.Equal((2, 3, 2, 2), (meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32(), meta.GetProperty("current_page").GetInt32()));
    }

    [Fact]
    public async Task List_UsesAPageSizeOf200ByDefaultAndReturnsGridValues()
    {
        var world = await factory.SeedLedgerWorldAsync("DimGrid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateCostCenterAsync("C-1");
        _ = await http.PostAsJsonAsync(CostCentersRoot, new { code = "C-2", name = "Retired", is_active = false });

        using var page = await http.GetAtAsync(CostCentersRoot);
        using var values = await http.GetAtAsync(CostCentersRoot + "?grid_values=activity_state");
        var meta = (await page.ReadJsonAsync()).GetProperty("meta");
        var states = (await values.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(v => v.GetProperty("value").GetString()).Order(StringComparer.Ordinal);

        Assert.Equal(200, meta.GetProperty("per_page").GetInt32());
        Assert.Equal(["active", "inactive"], states);
    }

    [Theory]
    [MemberData(nameof(Roots))]
    public async Task List_DoesNotShowTheCentersOfAnotherTenant(string root)
    {
        var world = await factory.SeedLedgerWorldAsync(Tag("DimIsolation", root));
        var other = await factory.SeedLedgerWorldAsync(Tag("DimIsolationOther", root));
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await otherHttp.PostAsJsonAsync(root, new { code = "FOREIGN", name = "Foreign" });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostAsJsonAsync(root, new { code = "OWN", name = "Own" });

        var own = await http.ReadDataAsync(root);

        Assert.Equal(["OWN"], Codes(own));
    }

    [Fact]
    public async Task ACostCenterIsAcceptedAndResolvedByTheLedgerAccounts()
    {
        var world = await factory.SeedLedgerWorldAsync("DimAccount");
        var other = await factory.SeedLedgerWorldAsync("DimAccountOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var center = await http.CreateCostCenterAsync("CC-77");
        var foreign = await otherHttp.CreateCostCenterAsync("CC-88");

        var account = await http.CreateAccountAsync("6000", type: "expense", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["default_cost_center_id"] = center.Id() });
        using var unknown = await http.PostAsJsonAsync(AccountsRoot, new { account_code = "6001", name = "x", account_type = "expense", normal_balance = "debit", default_cost_center_id = Guid.NewGuid() });
        using var foreignCenter = await http.PostAsJsonAsync(AccountsRoot, new { account_code = "6002", name = "x", account_type = "expense", normal_balance = "debit", default_cost_center_id = foreign.Id() });
        using var shown = await http.GetAtAsync($"{AccountsRoot}/{account.Id()}");
        var listed = await http.ReadDataAsync(AccountsRoot);

        Assert.Equal("CC-77", account.GetProperty("default_cost_center_code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).GetProperty("errors").TryGetProperty("default_cost_center_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignCenter.StatusCode);
        Assert.Equal("CC-77", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("default_cost_center_code").GetString());
        Assert.Equal("CC-77", listed[0].GetProperty("default_cost_center_code").GetString());
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreHandledByTheirAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("DimAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var center = await owner.CreateCostCenterAsync("C-1");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { code = "C-9", name = "Nine" };
        var item = $"{CostCentersRoot}/{center.Id()}";

        using var anonymousList = await anonymous.GetAtAsync(CostCentersRoot);
        using var anonymousProfitList = await anonymous.GetAtAsync(ProfitCentersRoot);
        using var anonymousCreate = await anonymous.PostAsJsonAsync(CostCentersRoot, body);
        using var anonymousUpdate = await anonymous.PutAsJsonAsync(item, body);
        using var deniedList = await denied.GetAtAsync(CostCentersRoot);
        using var deniedCreate = await denied.PostAsJsonAsync(ProfitCentersRoot, body);
        using var deniedUpdate = await denied.PutAsJsonAsync(item, body);
        using var readerList = await reader.GetAtAsync(CostCentersRoot);
        using var readerProfitList = await reader.GetAtAsync(ProfitCentersRoot);
        using var readerCreate = await reader.PostAsJsonAsync(CostCentersRoot, body);
        using var readerCreateProfit = await reader.PostAsJsonAsync(ProfitCentersRoot, body);
        using var readerUpdate = await reader.PutAsJsonAsync(item, body);

        Assert.All(new[] { anonymousList, anonymousProfitList, anonymousCreate, anonymousUpdate }, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.All(new[] { deniedList, deniedCreate, deniedUpdate, readerCreate, readerCreateProfit, readerUpdate }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerProfitList.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(CostCentersRoot, new { });
        using var update = await client.PutAsJsonAsync($"{CostCentersRoot}/{id}", new { });
        using var createProfit = await client.PostAsJsonAsync(ProfitCentersRoot, new { });
        using var updateProfit = await client.PutAsJsonAsync($"{ProfitCentersRoot}/{id}", new { });

        Assert.All(new[] { create, update, createProfit, updateProfit }, r => Assert.Equal(419, (int)r.StatusCode));
    }

    private static string Tag(string label, string root) =>
        label + (root.Contains("cost", StringComparison.Ordinal) ? "Cost" : "Profit");

    private static IReadOnlyList<string> Codes(JsonElement rows) =>
        [.. rows.EnumerateArray().Select(r => r.GetProperty("code").GetString()!)];
}

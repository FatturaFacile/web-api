// <copyright file="LedgerAccountsTreeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAccountsTreeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Tree_NestsTheAccountsAndReturnsTheTotals()
    {
        var world = await factory.SeedLedgerWorldAsync("TreeNest");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var root = await http.CreateAccountAsync("1", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_postable"] = false, ["template_code"] = "ch_kmu_pme" });
        var child = await http.CreateAccountAsync("10", root.Id());
        _ = await http.CreateAccountAsync("100", child.Id());
        _ = await http.CreateAccountAsync("2", type: "liability", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_active"] = false });
        _ = await http.CreateMappingAsync(MappingBody(child.Id()));

        using var response = await http.GetAtAsync(TreeRoot);
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        var meta = json.GetProperty("meta");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["1", "2"], data.Codes());
        var nestedChild = data[0].GetProperty("children")[0];
        Assert.Equal("10", nestedChild.GetProperty("account_code").GetString());
        Assert.Equal(2, nestedChild.GetProperty("level").GetInt32());
        Assert.Equal(1, nestedChild.GetProperty("outgoing_mappings_count").GetInt32());
        Assert.Equal("100", nestedChild.GetProperty("children")[0].GetProperty("account_code").GetString());
        Assert.False(nestedChild.GetProperty("has_postings").GetBoolean());
        Assert.Equal(4, meta.GetProperty("total_accounts").GetInt32());
        Assert.Equal(3, meta.GetProperty("postable_accounts").GetInt32());
        Assert.Equal(3, meta.GetProperty("active_accounts").GetInt32());
        Assert.Equal(3, meta.GetProperty("max_depth").GetInt32());
        Assert.Equal(["ch_kmu_pme"], meta.GetProperty("standards").EnumerateArray().Select(s => s.GetString()));
        Assert.Equal(JsonValueKind.Object, meta.GetProperty("ui_copy").ValueKind);
        Assert.NotEmpty(meta.GetProperty("ui_copy").EnumerateObject());
    }

    [Fact]
    public async Task Tree_FiltersByTemplateTypeActiveAndSearch()
    {
        var world = await factory.SeedLedgerWorldAsync("TreeFilter");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var root = await http.CreateAccountAsync("1", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["template_code"] = "ch_kmu_pme" });
        _ = await http.CreateAccountAsync("10", root.Id(), configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["template_code"] = "ch_kmu_pme" });
        _ = await http.CreateAccountAsync("2", type: "liability");
        _ = await http.CreateAccountAsync("3", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_active"] = false });

        var template = await http.ReadDataAsync(TreeRoot + "?template_code=ch_kmu_pme");
        var liabilities = await http.ReadDataAsync(TreeRoot + "?type=liability");
        var inactive = await http.ReadDataAsync(TreeRoot + "?active=false");
        var search = await http.ReadDataAsync(TreeRoot + "?search=account%2010");
        var nothing = await http.ReadDataAsync(TreeRoot + "?search=zzz");

        Assert.Equal(["1"], template.Codes());
        Assert.Equal(["2"], liabilities.Codes());
        Assert.Equal(["3"], inactive.Codes());
        Assert.Equal(["1"], search.Codes());
        Assert.Equal("10", search[0].GetProperty("children")[0].GetProperty("account_code").GetString());
        Assert.Equal(0, nothing.GetArrayLength());
    }

    [Fact]
    public async Task Tree_OfAnEmptyChartIsEmpty()
    {
        var world = await factory.SeedLedgerWorldAsync("TreeEmpty");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(TreeRoot);
        var json = await response.ReadJsonAsync();

        Assert.Equal(0, json.GetProperty("data").GetArrayLength());
        Assert.Equal(0, json.GetProperty("meta").GetProperty("total_accounts").GetInt32());
    }

    [Fact]
    public async Task Tree_IsReadableByTheReadOnlyAccountantButNotWithoutAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("TreeAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousTree = await anonymous.GetAtAsync(TreeRoot);
        using var deniedTree = await denied.GetAtAsync(TreeRoot);
        using var readerTree = await reader.GetAtAsync(TreeRoot);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousTree.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedTree.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerTree.StatusCode);
    }
}

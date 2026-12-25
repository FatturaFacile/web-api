// <copyright file="GroupConsolidationStructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the perimeters, ownership tree and exchange rates of the group consolidation.</summary>
/// <param name="factory">The application.</param>
public sealed class GroupConsolidationStructureTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/group-consolidation";
    private const string Perimeters = Root + "/perimeters";

    /// <summary>The dictionary and chart are served; a reader cannot write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookups_AndPermissions()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcDict");
        using var http = client;
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var dictionary = await DataAsync(await client.GetAtAsync(Root + "/dictionary"));
        var all = await DataAsync(await client.GetAtAsync(Root + "/coa-presets"));
        var one = await DataAsync(await client.GetAtAsync(Root + "/coa-presets?standard=ifrs_10"));
        using var read = await reader.GetAtAsync(Perimeters);
        using var write = await reader.PostJsonAsync(Perimeters, Perimeter("RO"));

        Assert.Equal(2, dictionary.GetProperty("companies").GetArrayLength());
        Assert.Equal("CONS.ENUM.STANDARD.OIC_17", dictionary.GetProperty("standards")[0].GetProperty("label_key").GetString());
        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal(1, one.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    /// <summary>A perimeter is created, listed, changed, audited and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Perimeters_AreManaged()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcCrud");
        using var http = client;

        var created = await DataAsync(await client.PostJsonAsync(Perimeters, Perimeter("G-1")), HttpStatusCode.Created);
        var path = Perimeters + "/" + created.GetProperty("id").GetString();
        using var duplicate = await client.PostJsonAsync(Perimeters, Perimeter("G-1"));
        using var empty = await client.PostJsonAsync(Perimeters, new { });
        using var backwards = await client.PutJsonAsync(path, new { period_end = "2020-01-01" });
        using var stranger = await client.PutJsonAsync(path, new { holding_tenant_id = Guid.NewGuid() });
        var changed = await DataAsync(await client.PutJsonAsync(path, new { name = "Renamed" }));
        var listed = await DataAsync(await client.GetAtAsync(Perimeters + "?fiscal_year=2026&status=draft"));
        var audit = await DataAsync(await client.GetAtAsync(path + "/audit-trail"));
        using var deleted = await client.DeleteAtAsync(path);
        using var gone = await client.GetAtAsync(path);

        Assert.Equal("draft", created.GetProperty("status").GetString());
        Assert.Equal(world.Parent, created.GetProperty("holding_tenant_id").GetGuid());
        Assert.Equal("1.0000", created.GetProperty("fx_tolerance").GetString());
        Assert.Equal("perimeter_code_taken", await CodeAsync(duplicate, HttpStatusCode.UnprocessableEntity));
        Assert.True((await empty.ReadJsonAsync()).HasError("code"));
        Assert.True((await backwards.ReadJsonAsync()).HasError("period_end"));
        Assert.Equal("company_not_found", await CodeAsync(stranger, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("Renamed", changed.GetProperty("name").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(2, audit.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("perimeter_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The ownership tree and the rates of a perimeter are maintained.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Structure_IsMaintained()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcTree");
        using var http = client;
        var perimeter = await DataAsync(await client.PostJsonAsync(Perimeters, Perimeter("T-1")), HttpStatusCode.Created);
        var path = Perimeters + "/" + perimeter.GetProperty("id").GetString();
        var nodes = path + "/nodes";

        var holding = await DataAsync(await client.PostJsonAsync(nodes, Node("H", parent: null, 100, world.Parent)), HttpStatusCode.Created);
        var holdingId = holding.GetProperty("id").GetGuid();
        var sub = await DataAsync(await client.PostJsonAsync(nodes, Node("S", holdingId, 40, company: null)), HttpStatusCode.Created);
        var subId = sub.GetProperty("id").GetGuid();
        using var taken = await client.PostJsonAsync(nodes, Node("S", holdingId, 10, company: null));
        using var reused = await client.PostJsonAsync(nodes, Node("X", holdingId, 10, world.Parent));
        using var unknownParent = await client.PostJsonAsync(nodes, Node("Y", Guid.NewGuid(), 10, company: null));
        using var unknownCompany = await client.PostJsonAsync(nodes, Node("Z", holdingId, 10, Guid.NewGuid()));
        using var cycle = await client.PutJsonAsync($"{Root}/nodes/{holdingId}", new { parent_node_id = subId });
        var changed = await DataAsync(await client.PutJsonAsync($"{Root}/nodes/{subId}", new { direct_ownership_pct = 75, consolidation_method = "full_100" }));
        var listed = await DataAsync(await client.GetAtAsync(nodes));
        using var treeResponse = await client.GetAtAsync(path + "/ownership-tree");
        var tree = await treeResponse.ReadJsonAsync();
        var rates = await DataAsync(await client.PutJsonAsync(
            path + "/fx-rates",
            new { rates = new object[] { new { currency = "EUR", rate_type = "closing", rate = "0.94" }, new { node_id = subId, currency = "EUR", rate_type = "historical", rate = 0.97, rate_date = "2024-05-01" } } }));
        var stored = await DataAsync(await client.GetAtAsync(path + "/fx-rates"));
        using var foreignNode = await client.PutJsonAsync(path + "/fx-rates", new { rates = new[] { new { node_id = Guid.NewGuid(), currency = "EUR", rate_type = "historical", rate = 1 } } });
        using var parentFirst = await client.DeleteAtAsync($"{Root}/nodes/{holdingId}");
        using var removed = await client.DeleteAtAsync($"{Root}/nodes/{subId}");
        var left = await DataAsync(await client.GetAtAsync(path + "/fx-rates"));
        using var gone = await client.DeleteAtAsync($"{Root}/nodes/{subId}");

        Assert.False(holding.GetProperty("is_external").GetBoolean());
        Assert.Equal("equity_method", sub.GetProperty("consolidation_method").GetString());
        Assert.Equal("40.0000", sub.GetProperty("effective_ownership_pct").GetString());
        Assert.Equal("60.0000", sub.GetProperty("nci_pct").GetString());
        Assert.False(sub.GetProperty("has_package").GetBoolean());
        Assert.Equal("node_code_taken", await CodeAsync(taken, HttpStatusCode.UnprocessableEntity));
        Assert.True((await reused.ReadJsonAsync()).HasError("company_tenant_id"));
        Assert.Equal("parent_not_found", await CodeAsync(unknownParent, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("company_not_found", await CodeAsync(unknownCompany, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("ownership_cycle", await CodeAsync(cycle, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("75.0000", changed.GetProperty("effective_ownership_pct").GetString());
        Assert.Equal(2, listed.GetArrayLength());
        Assert.True(tree.GetProperty("meta").GetProperty("valid").GetBoolean());
        Assert.Equal(1, tree.GetProperty("data")[0].GetProperty("children").GetArrayLength());
        Assert.Equal(2, rates.GetArrayLength());
        Assert.Equal(2, stored.GetArrayLength());
        Assert.Equal("node_not_found", await CodeAsync(foreignNode, HttpStatusCode.NotFound));
        Assert.Equal("node_has_children", await CodeAsync(parentFirst, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(1, left.GetArrayLength());
        Assert.Equal("node_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    private static object Perimeter(string code) => new
    {
        code,
        name = "Group",
        presentation_currency = "CHF",
        accounting_standard = "swiss_gaap_fer_30",
        fiscal_year = 2026,
        period_start = "2026-01-01",
        period_end = "2026-12-31",
    };

    private static object Node(string code, Guid? parent, int direct, Guid? company) => new
    {
        parent_node_id = parent,
        code,
        name = "Entity " + code,
        company_tenant_id = company,
        country = "CH",
        functional_currency = "CHF",
        direct_ownership_pct = direct,
    };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using (response)
        {
            Assert.Equal(expected, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data");
        }
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}

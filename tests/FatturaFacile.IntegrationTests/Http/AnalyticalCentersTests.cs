// <copyright file="AnalyticalCentersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The cost and profit center tree of the analytical accounting.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalCentersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytical/centers";

    [Fact]
    public async Task Center_IsCreatedShownChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnCenters");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var created = await client.PostAsJsonAsync(Root, new { code = "PLANT", name = "Plant", name_translations = new { it = "Stabilimento", de = "Werk" }, center_type = "COST_CENTER", category = "PRODUCTION", manager_name = "Rossi", valid_from = "2027-01-01", valid_to = "2027-12-31", default_cost_element_type = "FIXED_DIRECT", metadata = new { floor = 3 } });
        var center = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{center.Id()}";
        using var shown = await reader.GetAtAsync(path);
        using var changed = await client.PutAsJsonAsync(path, new { name = "Main plant", is_active = false, valid_to = "2027-06-30", metadata = (object?)null });
        using var untouched = await client.PutAsJsonAsync(path, new { });
        using var deleted = await client.DeleteAtAsync(path);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var missingShow = await reader.GetAtAsync(path);
        using var missingChange = await client.PutAsJsonAsync(path, new { name = "Gone" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("PLANT", "Plant", "COST_CENTER", "PRODUCTION", "Rossi", true, 0, "2027-01-01", "2027-12-31", "FIXED_DIRECT"), (Text(center, "code"), Text(center, "name"), Text(center, "center_type"), Text(center, "category"), Text(center, "manager_name"), center.GetProperty("is_active").GetBoolean(), center.GetProperty("depth").GetInt32(), Text(center, "valid_from"), Text(center, "valid_to"), Text(center, "default_cost_element_type")));
        Assert.Equal($"/{center.Id()}/", Text(center, "path"));
        Assert.Equal("Stabilimento", center.GetProperty("name_translations").GetProperty("it").GetString());
        Assert.Equal(3, center.GetProperty("metadata").GetProperty("floor").GetInt32());
        Assert.Equal(JsonValueKind.Null, center.GetProperty("parent_id").ValueKind);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("PLANT", Text((await shown.ReadJsonAsync()).GetProperty("data"), "code"));
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var after = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("PLANT", "Main plant", false, "2027-06-30", JsonValueKind.Null), (Text(after, "code"), Text(after, "name"), after.GetProperty("is_active").GetBoolean(), Text(after, "valid_to"), after.GetProperty("metadata").ValueKind));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingChange.StatusCode);
    }

    [Fact]
    public async Task Centers_AreListedByCode_AndFiltered()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.GetAtAsync(Root);
        _ = await Create(client, "B2", category: "LOGISTICS");
        _ = await Create(client, "A1", category: "PRODUCTION");
        var profit = await Create(client, "P1", type: "PROFIT_CENTER", category: "PROFIT");
        using var off = await client.PostAsJsonAsync($"{Root}/{profit}/deactivate", new { });
        using var all = await client.GetAtAsync(Root);
        using var profits = await client.GetAtAsync($"{Root}?center_type=PROFIT_CENTER");
        using var production = await client.GetAtAsync($"{Root}?category=PRODUCTION");
        using var active = await client.GetAtAsync($"{Root}?is_active=true");
        using var inactive = await client.GetAtAsync($"{Root}?is_active=false");
        using var paged = await client.GetAtAsync($"{Root}?per_page=2&page=2");

        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, off.StatusCode);
        Assert.Equal(["A1", "B2", "P1"], Codes(await all.ReadJsonAsync()));
        Assert.Equal(["P1"], Codes(await profits.ReadJsonAsync()));
        Assert.Equal(["A1"], Codes(await production.ReadJsonAsync()));
        Assert.Equal(["A1", "B2"], Codes(await active.ReadJsonAsync()));
        Assert.Equal(["P1"], Codes(await inactive.ReadJsonAsync()));
        Assert.Single((await paged.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Tree_IsNestedFlatAndNavigable()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnTree");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var root = await Create(client, "ROOT");
        var second = await Create(client, "Z-LAST", parent: root);
        var first = await Create(client, "B-FIRST", parent: root);
        var leaf = await Create(client, "LEAF", parent: first);
        _ = await Create(client, "OTHER");
        using var tree = await reader.GetAtAsync($"{Root}/tree");
        using var subtree = await reader.GetAtAsync($"{Root}/tree?root_id={first}");
        using var unknownRoot = await reader.GetAtAsync($"{Root}/tree?root_id={Guid.NewGuid()}");
        using var wrongRoot = await reader.GetAtAsync($"{Root}/tree?root_id=nope");
        using var flat = await reader.GetAtAsync($"{Root}/flat");
        using var ancestors = await reader.GetAtAsync($"{Root}/{leaf}/ancestors");
        using var descendants = await reader.GetAtAsync($"{Root}/{root}/descendants");
        using var missingAncestors = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}/ancestors");
        using var missingDescendants = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}/descendants");
        using var off = await client.PostAsJsonAsync($"{Root}/{second}/deactivate", new { });
        using var treeActive = await reader.GetAtAsync($"{Root}/tree?active_only=1");
        using var flatActive = await reader.GetAtAsync($"{Root}/flat?active_only=true");

        var nested = (await tree.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["OTHER", "ROOT"], nested.Select(n => Text(n, "code")));
        var children = nested[1].GetProperty("children").EnumerateArray().ToList();
        Assert.Equal(["B-FIRST", "Z-LAST"], children.Select(n => Text(n, "code")));
        Assert.Equal(("LEAF", 2), (Text(children[0].GetProperty("children")[0], "code"), children[0].GetProperty("children")[0].GetProperty("depth").GetInt32()));
        var sub = (await subtree.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["B-FIRST"], sub.Select(n => Text(n, "code")));
        Assert.Empty((await unknownRoot.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await wrongRoot.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var rows = (await flat.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["OTHER", "ROOT", "B-FIRST", "LEAF", "Z-LAST"], rows.Select(r => Text(r, "code")));
        Assert.Equal($"/{root}/{first}/{leaf}/", Text(rows[3], "path"));
        Assert.False(rows[3].TryGetProperty("children", out _));
        Assert.Equal(["B-FIRST", "ROOT"], Codes(await ancestors.ReadJsonAsync()));
        Assert.Equal(["B-FIRST", "LEAF", "Z-LAST"], Codes(await descendants.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.NotFound, missingAncestors.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDescendants.StatusCode);
        Assert.Equal(HttpStatusCode.OK, off.StatusCode);
        var activeRoot = (await treeActive.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(n => string.Equals(Text(n, "code"), "ROOT", StringComparison.Ordinal));
        Assert.Equal(["B-FIRST"], activeRoot.GetProperty("children").EnumerateArray().Select(n => Text(n, "code")));
        Assert.Equal(["OTHER", "ROOT", "B-FIRST", "LEAF"], Codes(await flatActive.ReadJsonAsync()));
    }

    [Fact]
    public async Task Move_RefreshesThePathsOfTheSubtree()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnMove");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var a = await Create(client, "A");
        var b = await Create(client, "B");
        var child = await Create(client, "B1", parent: b);
        var leaf = await Create(client, "B11", parent: child);
        using var moved = await client.PutAsJsonAsync($"{Root}/{b}", new { parent_id = a });
        using var leafShown = await client.GetAtAsync($"{Root}/{leaf}");
        using var detached = await client.PutAsJsonAsync($"{Root}/{b}", new { parent_id = (Guid?)null });
        using var leafAgain = await client.GetAtAsync($"{Root}/{leaf}");

        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        var shown = (await leafShown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(($"/{a}/{b}/{child}/{leaf}/", 3), (Text(shown, "path"), shown.GetProperty("depth").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, detached.StatusCode);
        var again = (await leafAgain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(($"/{b}/{child}/{leaf}/", 2), (Text(again, "path"), again.GetProperty("depth").GetInt32()));
    }

    [Fact]
    public async Task Deactivate_CanTakeTheWholeSubtree()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDeactivate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var a = await Create(client, "A");
        var a1 = await Create(client, "A1", parent: a);
        var b = await Create(client, "B");
        var b1 = await Create(client, "B1", parent: b);
        var c = await Create(client, "C");
        var c1 = await Create(client, "C1", parent: c);
        using var alone = await client.PostAsJsonAsync($"{Root}/{a}/deactivate", new { });
        using var childStays = await client.GetAtAsync($"{Root}/{a1}");
        using var byQuery = await client.PostAsJsonAsync($"{Root}/{b}/deactivate?with_descendants=true", new { });
        using var byBody = await client.PostAsJsonAsync($"{Root}/{c}/deactivate", new { with_descendants = true });
        using var missing = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/deactivate", new { });
        using var queryChild = await client.GetAtAsync($"{Root}/{b1}");
        using var bodyChild = await client.GetAtAsync($"{Root}/{c1}");

        Assert.False((await alone.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.True((await childStays.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, byQuery.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byBody.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.False((await queryChild.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.False((await bodyChild.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Deactivate_ReadsTheFlagFromTheBodyInEveryForm()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDeactivateBody");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var a = await Create(client, "A");
        var a1 = await Create(client, "A1", parent: a);
        using var bare = await client.PostAsync($"{Root}/{a}/deactivate", content: null);
        using var broken = await client.PostAsync($"{Root}/{a}/deactivate", new StringContent("{broken", System.Text.Encoding.UTF8, "application/json"));
        using var list = await client.PostAsJsonAsync($"{Root}/{a}/deactivate", Array.Empty<int>());
        using var other = await client.PostAsJsonAsync($"{Root}/{a}/deactivate", new { with_descendants = new[] { 1 } });
        using var unrelated = await client.PostAsJsonAsync($"{Root}/{a}/deactivate", new { something = true });
        using var stillActive = await client.GetAtAsync($"{Root}/{a1}");
        using var numeric = await client.PostAsJsonAsync($"{Root}/{a}/deactivate", new { with_descendants = 1 });
        using var afterNumeric = await client.GetAtAsync($"{Root}/{a1}");
        using var reactivate = await client.PutAsJsonAsync($"{Root}/{a1}", new { is_active = true });
        using var textual = await client.PostAsJsonAsync($"{Root}/{a}/deactivate", new { with_descendants = "yes" });
        using var afterText = await client.GetAtAsync($"{Root}/{a1}");

        foreach (var response in new[] { bare, broken, list, other, unrelated, numeric, textual })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        Assert.True((await stillActive.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.False((await afterNumeric.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, reactivate.StatusCode);
        Assert.False((await afterText.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Center_WithChildren_CannotBeDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDeleteTree");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var parent = await Create(client, "PARENT");
        var child = await Create(client, "CHILD", parent: parent);
        using var refused = await client.DeleteAtAsync($"{Root}/{parent}");
        using var leaf = await client.DeleteAtAsync($"{Root}/{child}");
        using var now = await client.DeleteAtAsync($"{Root}/{parent}");
        using var reused = await client.PostAsJsonAsync(Root, Body("PARENT"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("analytical_center_has_children", (await refused.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NoContent, leaf.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, now.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Center_OfAnotherTenant_StaysInvisible()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnCentersTenant");
        var other = await factory.SeedPurchasesWorldAsync("AnCentersOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var id = await Create(client, "MINE");
        using var strangerList = await stranger.GetAtAsync(Root);
        using var strangerTree = await stranger.GetAtAsync($"{Root}/tree");
        using var strangerShow = await stranger.GetAtAsync($"{Root}/{id}");
        using var strangerDelete = await stranger.DeleteAtAsync($"{Root}/{id}");
        using var sameCode = await stranger.PostAsJsonAsync(Root, Body("MINE"));
        using var asParent = await stranger.PostAsJsonAsync(Root, Body("CHILD", parent: id));

        Assert.Empty((await strangerList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await strangerTree.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Created, sameCode.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, asParent.StatusCode);
    }

    [Fact]
    public async Task Centers_AreGuardedByTheModuleAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnCentersAccess");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var id = await Create(client, "GUARDED");
        using var readerWrites = await reader.PostAsJsonAsync(Root, Body("NOPE"));
        using var readerChanges = await reader.PutAsJsonAsync($"{Root}/{id}", new { name = "x" });
        using var readerDeactivates = await reader.PostAsJsonAsync($"{Root}/{id}/deactivate", new { });
        using var readerDeletes = await reader.DeleteAtAsync($"{Root}/{id}");
        using var memberReads = await member.GetAtAsync(Root);
        using var memberTree = await member.GetAtAsync($"{Root}/tree");

        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerChanges.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDeactivates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDeletes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberTree.StatusCode);
    }

    internal static object Body(string code, string? parent = null, string type = "COST_CENTER", string category = "STRUCTURAL") =>
        new { code, name = code + " name", parent_id = parent, center_type = type, category };

    private static async Task<string> Create(HttpClient client, string code, string? parent = null, string type = "COST_CENTER", string category = "STRUCTURAL")
    {
        using var response = await client.PostAsJsonAsync(Root, Body(code, parent, type, category));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static string[] Codes(JsonElement body) => [.. body.GetProperty("data").EnumerateArray().Select(r => Text(r, "code"))];

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}

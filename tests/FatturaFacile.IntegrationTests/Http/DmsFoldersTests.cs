// <copyright file="DmsFoldersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The folders of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsFoldersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/folders";

    /// <summary>Owners create folders, at the top or under another folder, and the list hides what a role may not see.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Folders_AreCreatedAndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsFolderList");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var top = await owner.PostAsJsonAsync(Route, new { name = "  Contracts  " });
        var parent = (await top.ReadJsonAsync()).GetProperty("data");
        using var child = await owner.PostAsJsonAsync(Route, new { name = "Signed", parent_id = parent.GetProperty("id").GetGuid(), access_roles = new[] { " accountant ", "accountant" } });
        var nested = (await child.ReadJsonAsync()).GetProperty("data");
        using var sameNameElsewhere = await owner.PostAsJsonAsync(Route, new { name = "Signed" });
        var asOwner = await ListAsync(owner);
        var asMember = await ListAsync(member);
        var asReader = await ListAsync(reader);

        Assert.Equal(HttpStatusCode.Created, top.StatusCode);
        Assert.Equal("Contracts", parent.GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, parent.GetProperty("parent_id").ValueKind);
        Assert.Empty(parent.GetProperty("access_roles").EnumerateArray());
        Assert.NotEqual(JsonValueKind.Null, parent.GetProperty("created_at").ValueKind);
        Assert.Equal(HttpStatusCode.Created, child.StatusCode);
        Assert.Equal(parent.GetProperty("id").GetGuid(), nested.GetProperty("parent_id").GetGuid());
        Assert.Equal(["accountant"], nested.GetProperty("access_roles").EnumerateArray().Select(r => r.GetString()));
        Assert.Equal(HttpStatusCode.Created, sameNameElsewhere.StatusCode);
        Assert.Equal(["Contracts", "Signed", "Signed"], asOwner.Select(f => f.GetProperty("name").GetString()));
        Assert.Equal(["Contracts", "Signed"], asMember.Select(f => f.GetProperty("name").GetString()));
        // The read-only accountant is not the "accountant" the folder is restricted to
        Assert.Equal(["Contracts", "Signed"], asReader.Select(f => f.GetProperty("name").GetString()));
    }

    /// <summary>A folder needs a name, a real parent and a name no sibling has; only owners and administrators change folders.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsFolderCreateRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var existing = await factory.SeedFolderAsync(world.Tenant, "Existing");
        var foreign = await factory.SeedFolderAsync(world.Foreign, "Foreign");

        using var noName = await owner.PostAsJsonAsync(Route, new { parent_id = existing });
        using var tooLong = await owner.PostAsJsonAsync(Route, new { name = new string('n', 191) });
        using var badParent = await owner.PostAsJsonAsync(Route, new { name = "A", parent_id = Guid.NewGuid() });
        using var foreignParent = await owner.PostAsJsonAsync(Route, new { name = "A", parent_id = foreign });
        using var badRoles = await owner.PostAsJsonAsync(Route, new { name = "A", access_roles = new[] { new string('r', 61) } });
        using var wrongRoles = await owner.PostAsJsonAsync(Route, new { name = "A", access_roles = "admin" });
        using var taken = await owner.PostAsJsonAsync(Route, new { name = "existing" });
        using var asMember = await member.PostAsJsonAsync(Route, new { name = "Member folder" });
        using var asReader = await reader.PostAsJsonAsync(Route, new { name = "Reader folder" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noName.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badParent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignParent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRoles.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongRoles.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
    }

    /// <summary>A folder is renamed, moved and opened to other roles; what is not sent stays.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_ChangesWhatIsSent()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsFolderUpdate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var top = await factory.SeedFolderAsync(world.Tenant, "Top");
        var other = await factory.SeedFolderAsync(world.Tenant, "Other");
        var child = await factory.SeedFolderAsync(world.Tenant, "Child", top, "admin");

        using var renamed = await owner.PutAsJsonAsync($"{Route}/{child}", new { name = "Renamed" });
        var kept = (await renamed.ReadJsonAsync()).GetProperty("data");
        using var moved = await owner.PutAsJsonAsync($"{Route}/{child}", new { name = "Renamed", parent_id = other, access_roles = new[] { "accountant" } });
        var changed = (await moved.ReadJsonAsync()).GetProperty("data");
        using var sameNameBelow = await owner.PutAsJsonAsync($"{Route}/{top}", new { name = "top" });
        using var toTheTop = await owner.PutAsJsonAsync($"{Route}/{child}", new { name = "Renamed", parent_id = (Guid?)null, access_roles = Array.Empty<string>() });
        var released = (await toTheTop.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal("Renamed", kept.GetProperty("name").GetString());
        Assert.Equal(top, kept.GetProperty("parent_id").GetGuid());
        Assert.Equal(["admin"], kept.GetProperty("access_roles").EnumerateArray().Select(r => r.GetString()));
        Assert.Equal(other, changed.GetProperty("parent_id").GetGuid());
        Assert.Equal(["accountant"], changed.GetProperty("access_roles").EnumerateArray().Select(r => r.GetString()));
        Assert.Equal(HttpStatusCode.OK, sameNameBelow.StatusCode);
        Assert.Equal(JsonValueKind.Null, released.GetProperty("parent_id").ValueKind);
        Assert.Empty(released.GetProperty("access_roles").EnumerateArray());
    }

    /// <summary>A folder cannot go below itself, take a sibling's name or lose its name; unknown folders are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsFolderUpdateRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var top = await factory.SeedFolderAsync(world.Tenant, "Top");
        var middle = await factory.SeedFolderAsync(world.Tenant, "Middle", top);
        var leaf = await factory.SeedFolderAsync(world.Tenant, "Leaf", middle);
        var sibling = await factory.SeedFolderAsync(world.Tenant, "Sibling", top);
        var foreign = await factory.SeedFolderAsync(world.Foreign, "Foreign");

        using var underItself = await owner.PutAsJsonAsync($"{Route}/{top}", new { name = "Top", parent_id = top });
        using var underLeaf = await owner.PutAsJsonAsync($"{Route}/{top}", new { name = "Top", parent_id = leaf });
        using var taken = await owner.PutAsJsonAsync($"{Route}/{middle}", new { name = "sibling" });
        using var noName = await owner.PutAsJsonAsync($"{Route}/{middle}", new { parent_id = top });
        using var badRoles = await owner.PutAsJsonAsync($"{Route}/{middle}", new { name = "Middle", access_roles = new[] { " " } });
        using var unknown = await owner.PutAsJsonAsync($"{Route}/{Guid.NewGuid()}", new { name = "X" });
        using var foreignFolder = await owner.PutAsJsonAsync($"{Route}/{foreign}", new { name = "X" });
        using var asMember = await member.PutAsJsonAsync($"{Route}/{sibling}", new { name = "Mine" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, underItself.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, underLeaf.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noName.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRoles.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignFolder.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
    }

    /// <summary>Only an empty folder can be deleted, and only by owners and administrators.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Delete_NeedsAnEmptyFolder()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsFolderDelete");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var empty = await factory.SeedFolderAsync(world.Tenant, "Empty");
        var parent = await factory.SeedFolderAsync(world.Tenant, "Parent");
        _ = await factory.SeedFolderAsync(world.Tenant, "Child", parent);
        var filled = await factory.SeedFolderAsync(world.Tenant, "Filled");
        _ = await factory.SeedDocumentAsync(world.Tenant, "Inside", folder: filled);

        using var asMember = await member.DeleteAsync($"{Route}/{empty}");
        using var withChild = await owner.DeleteAsync($"{Route}/{parent}");
        using var withDocument = await owner.DeleteAsync($"{Route}/{filled}");
        using var deleted = await owner.DeleteAsync($"{Route}/{empty}");
        using var again = await owner.DeleteAsync($"{Route}/{empty}");
        var names = (await ListAsync(owner)).ConvertAll(f => f.GetProperty("name").GetString());

        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withChild.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withDocument.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.DoesNotContain("Empty", names);
        Assert.Contains("Parent", names);
    }

    private static async Task<List<JsonElement>> ListAsync(HttpClient client)
    {
        using var response = await client.GetAsync(Route);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }
}

// <copyright file="DmsTagsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The tags of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsTagsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/tags";

    /// <summary>Tags are created, listed by name, and deleted; every name is unique in the company whatever its letter case.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tags_AreCreatedListedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTagCrud");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var foreign = await factory.SeedTagAsync(world.Foreign, "Urgent");

        using var first = await owner.PostAsJsonAsync(Route, new { name = "  Urgent  ", color = "#ff0000" });
        using var second = await member.PostAsJsonAsync(Route, new { name = "alpha" });
        using var taken = await owner.PostAsJsonAsync(Route, new { name = "URGENT" });
        var created = (await first.ReadJsonAsync()).GetProperty("data");
        var listed = await reader.GetAtAsync(Route);
        var names = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        using var deleted = await owner.DeleteAtAsync($"{Route}/{created.GetProperty("id").GetGuid()}");
        using var again = await owner.DeleteAtAsync($"{Route}/{created.GetProperty("id").GetGuid()}");
        using var foreignDelete = await owner.DeleteAtAsync($"{Route}/{foreign}");
        var after = (await (await owner.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(t => t.GetProperty("name").GetString());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("Urgent", created.GetProperty("name").GetString());
        Assert.Equal("#ff0000", created.GetProperty("color").GetString());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(["alpha", "Urgent"], names.Select(t => t.GetProperty("name").GetString()));
        Assert.Equal(JsonValueKind.Null, names[0].GetProperty("color").ValueKind);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(["alpha"], after);
    }

    /// <summary>A tag needs a name and fits its limits; readers cannot write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTagRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var noName = await owner.PostAsJsonAsync(Route, new { color = "red" });
        using var blank = await owner.PostAsJsonAsync(Route, new { name = "   " });
        using var tooLong = await owner.PostAsJsonAsync(Route, new { name = new string('n', 81) });
        using var longColor = await owner.PostAsJsonAsync(Route, new { name = "A", color = new string('c', 21) });
        using var wrongType = await owner.PostAsJsonAsync(Route, new { name = new[] { "A" } });
        using var asReader = await reader.PostAsJsonAsync(Route, new { name = "Reader tag" });
        using var asReaderDelete = await reader.DeleteAtAsync($"{Route}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noName.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longColor.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReaderDelete.StatusCode);
    }

    /// <summary>Files filed in a dossier carry the tags of the request, show them, and lose them when the tag is deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DossierUpload_AppliesTheTags()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTagDossier");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await factory.SeedContactAsync(world.Tenant, "Tagged Ltd");
        var urgent = await factory.SeedTagAsync(world.Tenant, "Urgent");
        var legal = await factory.SeedTagAsync(world.Tenant, "Legal");
        var foreign = await factory.SeedTagAsync(world.Foreign, "Foreign");

        using var created = await owner.PostDossierAsync("contact", contact, [("a.txt", "alpha"u8.ToArray())], ("tag_ids[]", urgent.ToString()), ("tag_ids[]", legal.ToString()), ("tag_ids[]", urgent.ToString()));
        using var unknown = await owner.PostDossierAsync("contact", contact, [("b.txt", "beta"u8.ToArray())], ("tag_ids[]", Guid.NewGuid().ToString()));
        using var notMine = await owner.PostDossierAsync("contact", contact, [("c.txt", "gamma"u8.ToArray())], ("tag_ids[]", foreign.ToString()));
        using var malformed = await owner.PostDossierAsync("contact", contact, [("d.txt", "delta"u8.ToArray())], ("tag_ids[]", "nope"));
        var document = (await created.ReadJsonAsync()).GetProperty("data")[0].GetProperty("document");
        var id = document.GetProperty("id").GetGuid();
        using var delete = await owner.DeleteAtAsync($"{Route}/{urgent}");
        var detail = (await (await owner.GetAtAsync($"{DmsTestSupport.Root}/documents/{id}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(["Legal", "Urgent"], document.GetProperty("tags").EnumerateArray().Select(t => t.GetProperty("name").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notMine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(["Legal"], detail.GetProperty("tags").EnumerateArray().Select(t => t.GetProperty("name").GetString()));
    }
}

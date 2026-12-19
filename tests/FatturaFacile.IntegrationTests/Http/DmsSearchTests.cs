// <copyright file="DmsSearchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The search of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsSearchTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/search";

    /// <summary>The text is looked up in titles and descriptions, with a snippet, and only documents the caller may see are found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Search_FindsTextAndHidesWhatTheRoleCannotSee()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsSearchText");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var visible = await factory.SeedSearchableAsync(world.Tenant, "Lease agreement Zurich", description: "Signed " + new string('x', 200) + " lease clause " + new string('y', 200));
        _ = await factory.SeedSearchableAsync(world.Tenant, "Secret lease", confidential: true);
        _ = await factory.SeedSearchableAsync(world.Tenant, "Other file");
        _ = await factory.SeedSearchableAsync(world.Foreign, "Lease of another company");
        var scanned = await factory.SeedSearchableAsync(world.Tenant, "Scan 7", ocrText: "Total due, per the INVOICE number 7");

        var asOwner = await SearchAsync(owner, "q=lease");
        var asMember = await SearchAsync(member, "q=LEASE");
        var all = await SearchAsync(owner, string.Empty);
        var none = await SearchAsync(owner, "q=nothing-here");

        var viaOcr = await SearchAsync(member, "q=invoice");
        var short_ = await SearchAsync(owner, "q=scan");

        Assert.Equal(2, asOwner.Count);
        Assert.Equal([visible], asMember.Select(d => d.GetProperty("id").GetGuid()));
        Assert.Equal(4, all.Count);
        Assert.Empty(none);
        Assert.Equal([scanned], viaOcr.Select(d => d.GetProperty("id").GetGuid()));
        Assert.Equal("Total due, per the INVOICE number 7", viaOcr[0].GetProperty("snippet").GetString());
        Assert.Equal("scan 7", short_[0].GetProperty("snippet").GetString());
        var snippet = asMember[0].GetProperty("snippet").GetString();
        Assert.Contains("lease clause", snippet, StringComparison.Ordinal);
        Assert.StartsWith("...", snippet, StringComparison.Ordinal);
        Assert.EndsWith("...", snippet, StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, all[0].GetProperty("snippet").ValueKind);
    }

    /// <summary>Filters narrow the search: type, folder, tags, links, dates, source, confidential and signature state.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Search_AppliesTheFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsSearchFilters");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var folder = await factory.SeedFolderAsync(world.Tenant, "Contracts");
        var contact = await factory.SeedContactAsync(world.Tenant, "Linked Ltd");
        var urgent = await factory.SeedTagAsync(world.Tenant, "Urgent");
        var legal = await factory.SeedTagAsync(world.Tenant, "Legal");
        var plain = await factory.SeedDocumentAsync(world.Tenant, "Plain");
        var filed = await factory.SeedDocumentAsync(world.Tenant, "Filed", folder: folder);
        var secret = await factory.SeedDocumentAsync(world.Tenant, "Secret", confidential: true);
        await factory.TagDocumentAsync(world.Tenant, filed, urgent);
        await factory.TagDocumentAsync(world.Tenant, filed, legal);
        await factory.TagDocumentAsync(world.Tenant, plain, urgent);
        using var uploaded = await owner.PostDossierAsync("contact", contact, [("linked.txt", "linked-text"u8.ToArray())], ("document_type", "letter"));
        var linked = (await uploaded.ReadJsonAsync()).GetProperty("data")[0].GetProperty("document").GetProperty("id").GetGuid();
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var tomorrow = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal([filed], await IdsAsync(owner, $"folder_id={folder}"));
        Assert.Equal([linked], await IdsAsync(owner, "document_type=letter"));
        Assert.Equal([linked], await IdsAsync(owner, $"linkable_type=contact&linkable_id={contact}"));
        Assert.Equal([linked], await IdsAsync(owner, "linkable_type=contact"));
        Assert.Equal([linked], await IdsAsync(owner, $"linkable_id={contact}"));
        Assert.Equal([filed], await IdsAsync(owner, "tags[]=urgent&tags[]=LEGAL"));
        Assert.Equal(2, (await IdsAsync(owner, "tags=Urgent")).Count);
        Assert.Empty(await IdsAsync(owner, "tags[]=Unknown"));
        Assert.Equal([secret], await IdsAsync(owner, "confidential=true"));
        Assert.Equal(3, (await IdsAsync(owner, "confidential=false")).Count);
        Assert.Equal([linked], await IdsAsync(owner, "source=web&document_type=letter"));
        Assert.Equal(4, (await IdsAsync(owner, $"date_from={today}&date_to={today}")).Count);
        Assert.Empty(await IdsAsync(owner, $"date_to={yesterday}"));
        Assert.Empty(await IdsAsync(owner, $"date_from={tomorrow}"));
        Assert.Equal(4, (await IdsAsync(owner, "signature_status=none")).Count);
        Assert.Empty(await IdsAsync(owner, "signature_status=pending"));
        Assert.Equal(4, (await SearchAsync(owner, "per_page=5&page=1")).Count);
    }

    /// <summary>Invalid filters are refused with 422.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Search_RejectsInvalidFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsSearchRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var queries = new[]
        {
            "q=" + new string('q', 201),
            "document_type=" + new string('t', 101),
            "linkable_type=planet",
            "linkable_id=nope",
            "folder_id=nope",
            "tags[]=" + new string('t', 101),
            "date_from=2026-02-01&date_to=2026-01-01",
            "date_from=01/02/2026",
            "signature_status=maybe",
            "source=carrier-pigeon",
            "confidential=perhaps",
            "per_page=4",
            "per_page=101",
        };

        foreach (var query in queries)
        {
            using var response = await owner.GetAtAsync($"{Route}?{query}");
            Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, query);
        }
    }

    private static async Task<List<JsonElement>> SearchAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Route}?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(e => e.Clone())];
    }

    private static async Task<List<Guid>> IdsAsync(HttpClient client, string query) =>
        [.. (await SearchAsync(client, query)).Select(d => d.GetProperty("id").GetGuid())];
}

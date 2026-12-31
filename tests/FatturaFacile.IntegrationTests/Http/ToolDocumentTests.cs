// <copyright file="ToolDocumentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The private drafts of the "Tools" section.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ToolDocumentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Quotes = "/api/v1/tools/quote/documents";

    /// <summary>A draft is created, listed, read, changed and deleted; unknown JSON names are kept as sent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Draft_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsLifecycle");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        object body = new { title = " Offer 1 ", schema_version = 1, payload = new { customerName = "Rossi", total_amount = 10.5 } };

        var created = await owner.CreateAsync(Quotes, body);
        var id = created.Id();
        using var listed = await owner.GetAtAsync(Quotes);
        using var shown = await owner.GetAtAsync($"{Quotes}/{id}");
        using var updated = await owner.PutJsonAsync($"{Quotes}/{id}", new { title = "Offer 2", schema_version = 1, payload = new { }, lock_version = 0 });
        using var stale = await owner.PutJsonAsync($"{Quotes}/{id}", new { title = "Offer 3", schema_version = 1, payload = new { }, lock_version = 0 });
        using var unversioned = await owner.PutJsonAsync($"{Quotes}/{id}", new { title = "Offer 3", schema_version = 1, payload = new { } });
        using var otherTool = await owner.GetAtAsync($"/api/v1/tools/commercial-letter/documents/{id}");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ToolDocuments.IgnoreQueryFilters().SingleAsync(d => d.TenantId == world.Tenant));
        using var deleted = await owner.DeleteAtAsync($"{Quotes}/{id}");
        using var gone = await owner.GetAtAsync($"{Quotes}/{id}");

        Assert.Equal("Offer 1", created.GetProperty("title").GetString());
        Assert.Equal("Rossi", created.GetProperty("payload").GetProperty("customerName").GetString());
        var list = await listed.DataAsync();
        Assert.Equal(1, list.GetArrayLength());
        Assert.False(list[0].TryGetProperty("payload", out _));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(1, (await updated.DataAsync()).GetProperty("lock_version").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unversioned.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherTool.StatusCode);
        Assert.Equal("Offer 2", stored.Title);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Another member of the same company cannot see or change a draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Draft_IsPrivateToItsOwner()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsPrivate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var colleague = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await owner.CreateAsync(Quotes, new { title = "Mine", schema_version = 1, payload = new { } })).Id();

        using var listed = await colleague.GetAtAsync(Quotes);
        using var shown = await colleague.GetAtAsync($"{Quotes}/{id}");
        using var deleted = await colleague.DeleteAtAsync($"{Quotes}/{id}");

        Assert.Equal(0, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.NotEqual(HttpStatusCode.OK, deleted.StatusCode);
    }

    /// <summary>Invalid content, unknown tools, tools without drafts and anonymous calls are rejected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Draft_IsValidated()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient();

        using var noTitle = await owner.PostJsonAsync(Quotes, new { title = string.Empty, schema_version = 1, payload = new { } });
        using var notAnObject = await owner.PostJsonAsync(Quotes, new { title = "t", schema_version = 1, payload = new[] { 1 } });
        using var tooLarge = await owner.PostJsonAsync(Quotes, new { title = "t", schema_version = 1, payload = new { text = new string('x', 512 * 1024) } });
        using var noVersion = await owner.PostJsonAsync(Quotes, new { title = "t", payload = new { } });
        using var unknown = await owner.GetAtAsync("/api/v1/tools/nope/documents");
        using var withoutDrafts = await owner.PostJsonAsync("/api/v1/tools/pdf-editor/documents", new { title = "t", schema_version = 1, payload = new { } });
        using var unsigned = await anonymous.GetAsync(new Uri(Quotes, UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTitle.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnObject.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLarge.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noVersion.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, withoutDrafts.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }
}

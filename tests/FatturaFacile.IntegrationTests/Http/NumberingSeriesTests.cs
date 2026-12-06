// <copyright file="NumberingSeriesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class NumberingSeriesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/invoicing/numbering-series";

    [Fact]
    public async Task Crud_CreatesListsAndUpdatesASeries()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var store = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = 2031, prefix = "FT/", padding = 5 });
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        using var other = await client.PostAsJsonAsync(Root, new { document_type = "quote", fiscal_year = 2031 });
        using var list = await client.GetAtAsync(Root);
        using var filtered = await client.GetAtAsync($"{Root}?document_type=invoice&fiscal_year=2031");
        using var put = await client.PutAsJsonAsync($"{Root}/{created.Id()}", new { prefix = "FA-", padding = 6, next_number = 12 });
        var updated = (await put.ReadJsonAsync()).GetProperty("data");
        using var patch = await client.PatchAsJsonAsync($"{Root}/{created.Id()}", new { next_number = 20 });

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.Equal(("invoice", 2031, "FT/", 5, 0, 1, false), (created.GetProperty("document_type").GetString(), created.GetProperty("fiscal_year").GetInt32(), created.GetProperty("prefix").GetString(), created.GetProperty("padding").GetInt32(), created.GetProperty("last_number").GetInt32(), created.GetProperty("next_number").GetInt32(), created.GetProperty("in_use").GetBoolean()));
        Assert.Equal("FT/2031-00001", created.GetProperty("next_document_number").GetString());
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);
        Assert.Equal("QT-", (await other.ReadJsonAsync()).GetProperty("data").GetProperty("prefix").GetString());
        Assert.Equal(2, (await list.ReadJsonAsync()).Strings("document_type").Length);
        Assert.Equal(["invoice"], (await filtered.ReadJsonAsync()).Strings("document_type"));
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(("FA-", 6, 11), (updated.GetProperty("prefix").GetString(), updated.GetProperty("padding").GetInt32(), updated.GetProperty("last_number").GetInt32()));
        Assert.Equal("FA-2031-000012", updated.GetProperty("next_document_number").GetString());
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
    }

    [Fact]
    public async Task DocumentTypes_ListsTheNumberedTypesWithTheirPrefix()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesTypes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/document-types");
        var types = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("invoice", types.Strings("document_type"));
        Assert.Contains("INV-", types.Strings("default_prefix"));
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Root, new { document_type = "invoice", fiscal_year = 2032 });

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var duplicate = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = 2032 });
        using var type = await client.PostAsJsonAsync(Root, new { document_type = "bogus", fiscal_year = 2032 });
        using var year = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = 1999 });
        using var prefix = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = 2033, prefix = "not valid!" });
        using var padding = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = 2033, padding = 11 });
        using var next = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = 2033, next_number = 0 });
        using var malformed = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = "abc" });

        foreach (var response in new[] { empty, duplicate, type, year, prefix, padding, next, malformed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("document_type") && emptyBody.HasError("fiscal_year"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("fiscal_year"));
        Assert.True((await type.ReadJsonAsync()).HasError("document_type"));
        Assert.True((await year.ReadJsonAsync()).HasError("fiscal_year"));
        Assert.True((await prefix.ReadJsonAsync()).HasError("prefix"));
        Assert.True((await padding.ReadJsonAsync()).HasError("padding"));
        Assert.True((await next.ReadJsonAsync()).HasError("next_number"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("fiscal_year"));
    }

    [Fact]
    public async Task Update_OfASeriesInUse_IsRefusedUnlessTheNumberMovesForward()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesInUse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var series = await client.CreateAsync(Root, new { document_type = "invoice", fiscal_year = 2034, next_number = 10 });

        using var prefix = await client.PutAsJsonAsync($"{Root}/{series.Id()}", new { prefix = "ZZ-" });
        using var backwards = await client.PutAsJsonAsync($"{Root}/{series.Id()}", new { next_number = 3 });
        using var forwards = await client.PutAsJsonAsync($"{Root}/{series.Id()}", new { next_number = 30 });
        using var invalid = await client.PutAsJsonAsync($"{Root}/{series.Id()}", new { prefix = "bad prefix", padding = 0, next_number = 0 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, prefix.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.OK, forwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var body = await invalid.ReadJsonAsync();
        Assert.True(body.HasError("prefix") && body.HasError("padding") && body.HasError("next_number"));
    }

    [Fact]
    public async Task List_RefusesAMalformedFilter_AndAnswersTheGridValues()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesGrid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Root, new { document_type = "invoice", fiscal_year = 2035 });
        _ = await client.CreateAsync(Root, new { document_type = "quote", fiscal_year = 2035 });

        using var bad = await client.GetAtAsync($"{Root}?fiscal_year=abc");
        using var range = await client.GetAtAsync($"{Root}?fiscal_year=1900");
        using var paged = await client.GetAtAsync($"{Root}?per_page=1&page=2&sort_by=document_type");
        using var values = await client.GetAtAsync($"{Root}?grid_values=document_type");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.True((await bad.ReadJsonAsync()).HasError("fiscal_year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, range.StatusCode);
        Assert.Equal(HttpStatusCode.OK, paged.StatusCode);
        Assert.Single((await paged.ReadJsonAsync()).Strings("document_type"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task UnknownSeries_IsNotFound_AndAnotherTenantsSeriesIsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("SeriesTenancy");
        var other = await factory.SeedCatalogWorldAsync("SeriesTenancyOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherClient.CreateAsync(Root, new { document_type = "invoice", fiscal_year = 2036 });

        using var put = await client.PutAsJsonAsync($"{Root}/{foreign.Id()}", new { prefix = "HIJ-" });
        using var unknown = await client.PutAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { prefix = "X-" });
        using var list = await client.GetAtAsync(Root);
        using var sameKey = await client.PostAsJsonAsync(Root, new { document_type = "invoice", fiscal_year = 2036 });

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.DoesNotContain(foreign.Id(), (await list.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.Created, sameKey.StatusCode);
    }
}

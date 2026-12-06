// <copyright file="QuotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuotesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = QuotesTestSupport.Root;

    [Fact]
    public async Task Store_NumbersTheQuoteComputesTheTotalsAndKeepsTheLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, QuotesTestSupport.Body(contact));
        var second = await client.CreateQuoteAsync(contact);
        var body = (await created.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal("QT-2026-0001", body.GetProperty("quote_number").GetString());
        Assert.Equal("QT-2026-0002", second.GetProperty("quote_number").GetString());
        Assert.Equal("draft", body.GetProperty("status").GetString());
        Assert.Equal((100m, 22m, 122m), (body.GetProperty("total_net").AsDecimal(), body.GetProperty("total_tax").AsDecimal(), body.GetProperty("total_gross").AsDecimal()));
        var line = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal("Widget", line.GetProperty("description").GetString());
        Assert.Equal(30m, line.GetProperty("cost_price").AsDecimal());
        Assert.Equal("Acme", body.GetProperty("contact").GetProperty("name").GetString());
    }

    [Fact]
    public async Task Show_ReturnsTheQuoteAndHidesCostsFromReadOnlyRoles()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await owner.CreateQuoteAsync(contact)).Id();

        using var asOwner = await owner.GetAtAsync($"{Root}/{id}");
        using var asReader = await reader.GetAtAsync($"{Root}/{id}");
        var ownerLine = (await asOwner.ReadJsonAsync()).GetProperty("data").GetProperty("items")[0];
        var readerLine = (await asReader.ReadJsonAsync()).GetProperty("data").GetProperty("items")[0];

        Assert.Equal(HttpStatusCode.OK, asOwner.StatusCode);
        Assert.Equal(HttpStatusCode.OK, asReader.StatusCode);
        Assert.True(ownerLine.TryGetProperty("cost_price", out _));
        Assert.False(readerLine.TryGetProperty("cost_price", out _));
        Assert.False(readerLine.TryGetProperty("labor_cost", out _));
    }

    [Fact]
    public async Task Show_AndMutations_OfAnUnknownQuoteAreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var show = await client.GetAtAsync(path);
        using var patch = await client.PatchAsJsonAsync(path, new { notes = "x" });
        using var delete = await client.DeleteAtAsync(path);
        using var revise = await client.PostAsJsonAsync(path + "/revise", new { });
        using var sign = await client.PostAsJsonAsync(path + "/signature", new { signed_by = "Jane", signature_base64 = QuotesTestSupport.PngBase64 });

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, patch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, revise.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, sign.StatusCode);
    }

    [Fact]
    public async Task Store_WithInvalidFields_ReportsEveryError()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var typed = await client.PostAsJsonAsync(Root, new { contact_id = "x", date = "nope", currency = 5, items = "x" });
        using var unknownContact = await client.PostAsJsonAsync(Root, QuotesTestSupport.Body(Guid.CreateVersion7()));
        var emptyBody = await empty.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "contact_id", "date", "currency", "items" })
        {
            Assert.True(emptyBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownContact.StatusCode);
        Assert.True((await unknownContact.ReadJsonAsync()).HasError("contact_id"));
    }

    [Fact]
    public async Task Update_PatchesFieldsAndPutReplacesTheLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();

        var patched = await client.PatchQuoteAsync(id, new { notes = "Changed", valid_until = "2026-12-31" });
        using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { items = new[] { new { description = "Only", quantity = 1, unit_price = 10, tax_rate = 0 } } });
        var replaced = (await put.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("Changed", patched.GetProperty("notes").GetString());
        Assert.Equal("2026-12-31", patched.GetProperty("valid_until").GetString());
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("Only", Assert.Single(replaced.GetProperty("items").EnumerateArray()).GetProperty("description").GetString());
        Assert.Equal(10m, replaced.GetProperty("total_net").AsDecimal());
    }

    [Fact]
    public async Task Update_FollowsTheStatusMachineAndLocksAcceptedQuotes()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();
        _ = await client.PatchQuoteAsync(id, new { status = "sent" });

        using var invalid = await client.PatchAsJsonAsync($"{Root}/{id}", new { status = "approved" });
        var accepted = await client.PatchQuoteAsync(id, new { status = "accepted" });
        using var locked = await client.PatchAsJsonAsync($"{Root}/{id}", new { notes = "no" });
        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("status"));
        Assert.Equal("accepted", accepted.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deleted.StatusCode);
    }

    [Fact]
    public async Task Update_RefusesAcceptingAQuotePastItsValidity()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact, "2026-01-01", "2026-01-02")).Id();
        _ = await client.PatchQuoteAsync(id, new { status = "sent" });

        using var accept = await client.PatchAsJsonAsync($"{Root}/{id}", new { status = "accepted" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, accept.StatusCode);
        Assert.True((await accept.ReadJsonAsync()).HasError("quote"));
    }

    [Fact]
    public async Task Destroy_RemovesTheQuote()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var show = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
    }

    [Fact]
    public async Task Index_SupportsStatusFilterSortingAndPagination()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateQuoteAsync(contact, "2026-01-10");
        _ = await client.CreateQuoteAsync(contact, "2026-02-10");
        _ = await client.CreateQuoteAsync(contact, "2026-03-10");
        _ = await client.PatchQuoteAsync(first.Id(), new { status = "sent" });

        using var all = await client.GetAtAsync(Root);
        using var sent = await client.GetAtAsync(Root + "?status=sent");
        using var blankStatus = await client.GetAtAsync(Root + "?status=%20");
        using var ascending = await client.GetAtAsync(Root + "?sort_by=date&sort_dir=asc");
        using var page = await client.GetAtAsync(Root + "?sort_by=date&sort_dir=asc&per_page=2&page=2");
        using var filter = await client.GetAtAsync(Root + "?filter[status][]=draft&sort_by=date");
        using var values = await client.GetAtAsync(Root + "?grid_values=status");
        var allBody = await all.ReadJsonAsync();
        var pageBody = await page.ReadJsonAsync();

        Assert.Equal(["2026-03-10", "2026-02-10", "2026-01-10"], allBody.Strings("date"));
        Assert.Equal("Acme", allBody.GetProperty("data")[0].GetProperty("contact").GetProperty("name").GetString());
        Assert.Equal(["QT-2026-0001"], (await sent.ReadJsonAsync()).Strings("quote_number"));
        Assert.Equal(3, (await blankStatus.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["2026-01-10", "2026-02-10", "2026-03-10"], (await ascending.ReadJsonAsync()).Strings("date"));
        Assert.Equal(["2026-03-10"], pageBody.Strings("date"));
        Assert.Equal((2, 3, 2), (pageBody.GetProperty("meta").GetProperty("current_page").GetInt32(), pageBody.GetProperty("meta").GetProperty("total").GetInt32(), pageBody.GetProperty("meta").GetProperty("last_page").GetInt32()));
        Assert.Equal(2, (await filter.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Expire_MovesOverdueOpenQuotesToExpired()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var overdue = (await client.CreateQuoteAsync(contact, "2026-01-01", "2026-01-02")).Id();
        var current = (await client.CreateQuoteAsync(contact, "2026-01-01", "2999-01-01")).Id();

        using var response = await client.PostAsJsonAsync(Root + "/expire", new { });
        using var expired = await client.GetAtAsync($"{Root}/{overdue}");
        using var untouched = await client.GetAtAsync($"{Root}/{current}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("expired").GetInt32());
        Assert.Equal("expired", (await expired.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("draft", (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Revise_CreatesANewRevisionAndSupersedesTheSource()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = (await client.CreateQuoteAsync(contact)).Id();

        using var plain = await client.PostAsJsonAsync($"{Root}/{source}/revise", new { revision_notes = "Round two" });
        var revision = (await plain.ReadJsonAsync()).GetProperty("data");
        using var sourceAfter = await client.GetAtAsync($"{Root}/{source}");
        using var again = await client.PostAsJsonAsync($"{Root}/{source}/revise", new { });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        Assert.Equal(source, revision.GetProperty("revision_of_quote_id").GetString());
        Assert.Equal("Round two", revision.GetProperty("revision_notes").GetString());
        Assert.Equal(100m, revision.GetProperty("total_net").AsDecimal());
        Assert.Equal("superseded", (await sourceAfter.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task Revise_CanReplaceLinesAndTexts()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = (await client.CreateQuoteAsync(contact)).Id();

        using var response = await client.PostAsJsonAsync($"{Root}/{source}/revise", new { notes = "New", valid_until = "2999-01-01", items = new[] { new { description = "Swapped", quantity = 3, unit_price = 10, tax_rate = 0 } } });
        using var invalid = await client.PostAsJsonAsync($"{Root}/{source}/revise", new { items = Array.Empty<object>() });
        var revision = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("New", revision.GetProperty("notes").GetString());
        Assert.Equal(30m, revision.GetProperty("total_net").AsDecimal());
        Assert.Equal("Swapped", revision.GetProperty("items")[0].GetProperty("description").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("items"));
    }

    [Fact]
    public async Task Sign_StoresTheSignatureOnceAndValidatesTheImage()
    {
        var world = await factory.SeedCatalogWorldAsync("Quotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();

        using var invalid = await client.PostAsJsonAsync($"{Root}/{id}/signature", new { signed_by = "Jane", signature_base64 = "bm90LWEtcG5n" });
        using var missing = await client.PostAsJsonAsync($"{Root}/{id}/signature", new { });
        using var signed = await client.PostAsJsonAsync($"{Root}/{id}/signature", new { signed_by = "Jane", signature_base64 = QuotesTestSupport.PngBase64 });
        using var twice = await client.PostAsJsonAsync($"{Root}/{id}/signature", new { signed_by = "Jane", signature_base64 = QuotesTestSupport.PngBase64 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("signature_base64"));
        Assert.True((await missing.ReadJsonAsync()).HasError("signed_by"));
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("Jane", (await signed.ReadJsonAsync()).GetProperty("data").GetProperty("signed_by").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.True((await twice.ReadJsonAsync()).HasError("quote"));
    }
}

// <copyright file="SalesBackordersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesBackordersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = "/api/v1/sales/backorders";

    [Fact]
    public async Task OpenLines_AreListedUntilDelivered()
    {
        var world = await factory.SeedCatalogWorldAsync("Backorders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 4m, 2m);

        using var open = await client.GetAtAsync(Path);
        var rows = (await open.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        _ = await client.ShipOkAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [order.GetProperty("items")[0].Id()] = 1m } });
        using var partial = await client.GetAtAsync(Path);
        var partialBody = await partial.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, open.StatusCode);
        Assert.Equal(2, rows.Count);
        Assert.Equal(order.GetProperty("order_number").GetString(), rows[0].GetProperty("order_number").GetString());
        Assert.Equal(4m, rows.Single(r => string.Equals(r.GetProperty("sales_order_item_id").GetString(), order.GetProperty("items")[0].Id(), StringComparison.Ordinal)).GetProperty("quantity_open").AsDecimal());
        Assert.Equal(2, partialBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Contains(partialBody.GetProperty("data").EnumerateArray(), r => r.GetProperty("quantity_open").AsDecimal() == 3m);
    }

    [Fact]
    public async Task Filters_NarrowTheLines()
    {
        var world = await factory.SeedCatalogWorldAsync("BackordersFilter");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var other = await factory.AddContactAsync(world.Tenant, "Other");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateConfirmedOrderAsync(acme, 1m);
        _ = await client.CreateConfirmedOrderAsync(other, 1m, 1m);

        using var all = await client.GetAtAsync(Path);
        using var byContact = await client.GetAtAsync($"{Path}?contact_id={other}");
        using var byProduct = await client.GetAtAsync($"{Path}?product_id={await factory.AddReferencedProductAsync()}");
        using var unknownContact = await client.GetAtAsync($"{Path}?contact_id={Guid.CreateVersion7()}");
        using var paged = await client.GetAtAsync($"{Path}?per_page=5&page=1");

        Assert.Equal(3, (await all.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, (await byContact.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await byProduct.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownContact.StatusCode);
        Assert.Equal(HttpStatusCode.OK, paged.StatusCode);
        Assert.Equal(5, (await paged.ReadJsonAsync()).GetProperty("meta").GetProperty("per_page").GetInt32());
    }

    [Fact]
    public async Task PerPage_OutsideTheAllowedRange_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("BackordersPaging");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var low = await client.GetAtAsync($"{Path}?per_page=1");
        using var high = await client.GetAtAsync($"{Path}?per_page=101");
        using var valid = await client.GetAtAsync($"{Path}?per_page=100");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, low.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
        Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
    }

    [Fact]
    public async Task Orders_OfAnotherTenant_AreNotListed()
    {
        var world = await factory.SeedCatalogWorldAsync("BackordersTenant");
        var other = await factory.SeedCatalogWorldAsync("BackordersTenantOther");
        var contact = await factory.AddContactAsync(other.Tenant, "Acme");
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await otherClient.CreateConfirmedOrderAsync(contact, 1m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Path);

        Assert.Equal(0, (await response.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Access_IsEnforced()
    {
        var world = await factory.SeedCatalogWorldAsync("BackordersAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousResponse = await anonymous.GetAtAsync(Path);
        using var deniedResponse = await denied.GetAtAsync(Path);
        using var readerResponse = await reader.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerResponse.StatusCode);
    }
}

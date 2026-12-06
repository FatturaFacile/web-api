// <copyright file="DeliveryNotesStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DeliveryNotesStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7().ToString();

        using var index = await client.GetAtAsync(DeliveryNotesTestSupport.Root);
        using var delete = await client.DeleteAtAsync($"{DeliveryNotesTestSupport.Root}/{id}");
        using var ship = await client.ShipAsync(id);

        Assert.Equal(HttpStatusCode.BadRequest, index.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, delete.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, ship.StatusCode);
        Assert.Equal("missing_request_context", (await index.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

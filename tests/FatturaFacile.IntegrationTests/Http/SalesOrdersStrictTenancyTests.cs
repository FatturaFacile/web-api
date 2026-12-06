// <copyright file="SalesOrdersStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrdersStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var index = await client.GetAtAsync(SalesOrdersTestSupport.Root);
        using var store = await client.PostAsJsonAsync(SalesOrdersTestSupport.Root, new { });
        using var lines = await client.GetAtAsync(SalesOrdersTestSupport.LinesRoot);

        Assert.Equal(HttpStatusCode.BadRequest, index.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, store.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, lines.StatusCode);
        Assert.Equal("missing_request_context", (await index.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

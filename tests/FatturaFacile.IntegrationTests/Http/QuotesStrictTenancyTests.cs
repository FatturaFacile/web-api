// <copyright file="QuotesStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuotesStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var index = await client.GetAtAsync(QuotesTestSupport.Root);
        using var store = await client.PostAsJsonAsync(QuotesTestSupport.Root, new { });

        Assert.Equal(HttpStatusCode.BadRequest, index.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, store.StatusCode);
        Assert.Equal("missing_request_context", (await index.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

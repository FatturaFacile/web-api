// <copyright file="TenantSettingsStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class TenantSettingsStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var get = await client.GetAsync(new Uri("/api/v1/settings/tenant", UriKind.Relative));
        using var put = await client.PutAsJsonAsync("/api/v1/settings/tenant", new { name = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, get.StatusCode);
        Assert.Equal("missing_request_context", (await get.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }
}

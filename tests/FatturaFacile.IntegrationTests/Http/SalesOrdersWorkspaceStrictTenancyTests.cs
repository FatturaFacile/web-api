// <copyright file="SalesOrdersWorkspaceStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesOrdersWorkspaceStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    private const string Root = SalesOrdersWorkspaceTestSupport.Root;

    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var atp = await client.PostAsJsonAsync($"{Root}/atp-check", new { });
        using var backorders = await client.GetAtAsync($"{Root}/backorders");
        using var ddt = await client.PostAsJsonAsync($"{Root}/{id}/create-ddt", new { });

        Assert.Equal(HttpStatusCode.BadRequest, atp.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, backorders.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, ddt.StatusCode);
        Assert.Equal("missing_request_context", (await atp.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

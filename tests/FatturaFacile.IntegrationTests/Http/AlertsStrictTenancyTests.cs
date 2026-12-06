// <copyright file="AlertsStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AlertsStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Theory]
    [InlineData("/api/v1/alerts")]
    [InlineData("/api/v1/alerts/active")]
    public async Task MissingRequestContext_IsABadRequest(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

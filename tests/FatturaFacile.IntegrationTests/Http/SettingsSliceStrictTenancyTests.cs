// <copyright file="SettingsSliceStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SettingsSliceStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Theory]
    [InlineData("GET", "/api/v1/settings/document-quota")]
    [InlineData("GET", "/api/v1/settings/users")]
    [InlineData("GET", "/api/v1/settings/preferences")]
    [InlineData("PUT", "/api/v1/settings/preferences/company")]
    [InlineData("POST", "/api/v1/settings/exchange-rates/sync")]
    public async Task MissingRequestContext_IsABadRequest(string method, string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (!string.Equals(method, "GET", StringComparison.Ordinal))
        {
            request.Content = JsonContent.Create(new { });
        }

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

// <copyright file="PurchasesStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PurchasesStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequestOnEveryEndpoint()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var endpoint in PurchasesEndpoints.All(id, id, id, id, id))
        {
            using var request = endpoint.ToRequest();
            using var response = await client.SendAsync(request);
            Assert.True(response.StatusCode == HttpStatusCode.BadRequest, endpoint.Describe(response));
            Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }
}

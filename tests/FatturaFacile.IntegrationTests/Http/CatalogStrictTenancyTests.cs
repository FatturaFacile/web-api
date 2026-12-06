// <copyright file="CatalogStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CatalogStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Theory]
    [InlineData("/api/v1/catalog/brands")]
    [InlineData("/api/v1/catalog/categories")]
    [InlineData("/api/v1/catalog/units")]
    [InlineData("/api/v1/catalog/payment-terms")]
    [InlineData("/api/v1/catalog/price-lists")]
    [InlineData("/api/v1/catalog/price-lists/resolve-price?product_id=00000000-0000-7000-8000-000000000001")]
    [InlineData("/api/v1/catalog/customs-taric-codes")]
    [InlineData("/api/v1/catalog/free-trade-agreements")]
    public async Task MissingRequestContext_IsABadRequest(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Theory]
    [InlineData("/api/v1/catalog/brands")]
    [InlineData("/api/v1/catalog/customs-taric-codes")]
    public async Task MissingRequestContext_AlsoBlocksWrites(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync(path, new { name = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task PaymentTermSchedule_RequiresTheRequestContextToo()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.GetAtAsync($"/api/v1/catalog/payment-terms/{Guid.CreateVersion7()}/schedule?amount=10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

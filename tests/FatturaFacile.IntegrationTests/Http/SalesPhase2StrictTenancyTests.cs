// <copyright file="SalesPhase2StrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesPhase2StrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Theory]
    [InlineData("/api/v1/sales/discount-policies")]
    [InlineData("/api/v1/sales/pricing/price")]
    [InlineData("/api/v1/sales/kpis")]
    [InlineData("/api/v1/sales/backorders")]
    [InlineData("/api/v1/sales/returns")]
    [InlineData("/api/v1/sales/payment-imports")]
    public async Task MissingRequestContext_IsABadRequest(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task MissingRequestContext_IsABadRequestOnWritesAndOrderActions()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var policy = await client.PostAsJsonAsync("/api/v1/sales/discount-policies", new { });
        using var salesReturn = await client.PostAsJsonAsync(SalesReturnsTestSupport.Root, new { });
        using var approve = await client.PostAsJsonAsync($"{SalesReturnsTestSupport.Root}/{id}/approve", new { });
        using var upload = await client.UploadImportAsync("<x/>");
        using var availability = await client.GetAtAsync($"{SalesOrdersTestSupport.Root}/{id}/availability");
        using var reserve = await client.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{id}/reserve", new { });

        foreach (var response in new[] { policy, salesReturn, approve, upload, availability, reserve })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}

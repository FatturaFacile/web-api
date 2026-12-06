// <copyright file="CrmStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CrmStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Theory]
    [InlineData("/api/v1/crm/clients")]
    [InlineData("/api/v1/crm/suppliers")]
    [InlineData("/api/v1/crm/contacts")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/addresses")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/persons")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/hierarchy")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/overview")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/statement")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/statistics")]
    [InlineData("/api/v1/crm/portal-settings")]
    public async Task MissingRequestContext_IsABadRequest(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).Code());
    }

    [Theory]
    [InlineData("/api/v1/crm/contacts")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/addresses")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/persons")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/fiscal/verify")]
    [InlineData("/api/v1/crm/contacts/00000000-0000-7000-8000-000000000001/statement/email")]
    [InlineData("/api/v1/crm/fiscal/lookup")]
    public async Task MissingRequestContext_AlsoBlocksWrites(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync(path, new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task MissingRequestContext_BlocksPortalSettingsUpdates()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.PutAsJsonAsync("/api/v1/crm/portal-settings", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

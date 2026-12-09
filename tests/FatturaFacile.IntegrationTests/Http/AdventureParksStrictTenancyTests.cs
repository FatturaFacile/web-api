// <copyright file="AdventureParksStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Theory]
    [InlineData("/api/v1/adventure-parks/ppe")]
    [InlineData("/api/v1/adventure-parks/ppe/alerts")]
    [InlineData("/api/v1/adventure-parks/workshops")]
    [InlineData("/api/v1/adventure-parks/courses/daily-opening-check")]
    [InlineData("/api/v1/adventure-parks/slots")]
    [InlineData("/api/v1/adventure-parks/slots/availability")]
    [InlineData("/api/v1/adventure-parks/tickets")]
    [InlineData("/api/v1/adventure-parks/tickets/by-code/ABC")]
    [InlineData("/api/v1/adventure-parks/lookups")]
    public async Task MissingRequestContext_IsABadRequest(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", await response.ProblemCodeAsync());
    }

    [Theory]
    [InlineData("/api/v1/adventure-parks/ppe")]
    [InlineData("/api/v1/adventure-parks/slots")]
    [InlineData("/api/v1/adventure-parks/tickets")]
    [InlineData("/api/v1/adventure-parks/tickets/00000000-0000-7000-8000-000000000001/no-show")]
    public async Task MissingRequestContext_AlsoBlocksWrites(string path)
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync(path, new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("missing_request_context", await response.ProblemCodeAsync());
    }
}

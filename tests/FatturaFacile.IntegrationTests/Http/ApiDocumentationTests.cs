// <copyright file="ApiDocumentationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ApiDocumentationTests
{
    private const string Developer = "developer@api.test";

    private const string Stranger = "stranger@api.test";

    [Theory]
    [InlineData("/api/documentation")]
    [InlineData("/docs/api")]
    public async Task Reference_IsOpenOutsideProduction(string path)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative));
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("/api/v1/companies", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Document_ReturnsTheSpecificationAndHonoursIfNoneMatch()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var first = await client.GetAsync(new Uri("/docs", UriKind.Relative));
        var document = await first.ReadJsonAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/docs");
        request.Headers.IfNoneMatch.Add(first.Headers.ETag ?? new EntityTagHeaderValue("\"missing\""));
        using var second = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.True(document.GetProperty("paths").TryGetProperty("/api/v1/companies", out _));
        Assert.Equal(HttpStatusCode.NotModified, second.StatusCode);
    }

    [Theory]
    [InlineData("/docs/api-docs.json", "application/json")]
    [InlineData("/docs/api.json", "application/json")]
    [InlineData("/docs/api-docs.yaml", "application/yaml")]
    public async Task DocumentAliases_ServeTheSpecification(string path, string mediaType)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative));
        var document = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(mediaType, response.Content.Headers.ContentType?.MediaType);
        Assert.NotNull(response.Headers.ETag);
        Assert.Contains("/api/v1/companies", document, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/storage/report.pdf")]
    [InlineData("/storage/%2e%2e%2fappsettings.json?signature=forged")]
    [InlineData("/docs/asset/swagger-ui.js")]
    public async Task UnportedFileRoutes_NeitherReadNorWrite(string path)
    {
        await using var factory = new ApiFactory();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var uri = new Uri(path, UriKind.Relative);

        using var read = await client.GetAsync(uri);
        using var content = new StringContent("payload");
        using var write = await client.PutAsync(uri, content);

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, write.StatusCode);
    }

    [Theory]
    [InlineData("/api/documentation")]
    [InlineData("/docs")]
    [InlineData("/docs/api")]
    [InlineData("/docs/api-docs.json")]
    [InlineData("/docs/api-docs.yaml")]
    [InlineData("/docs/api.json")]
    public async Task Disabled_AnswersNotFound(string path)
    {
        await using var factory = new DocumentationFactory(enabled: false, requireAuthentication: false);
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/documentation")]
    [InlineData("/docs")]
    [InlineData("/docs/api-docs.json")]
    [InlineData("/docs/api-docs.yaml")]
    [InlineData("/docs/api.json")]
    public async Task Protected_AllowsOnlyAdministratorsAndListedAddresses(string path)
    {
        await using var factory = new DocumentationFactory(enabled: true, requireAuthentication: true);
        _ = await factory.InGlobalScopeAsync(context => TestData.AddUserAsync(context, Developer));
        _ = await factory.InGlobalScopeAsync(context => TestData.AddUserAsync(context, Stranger));
        var uri = new Uri(path, UriKind.Relative);

        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var anonymousResponse = await anonymous.GetAsync(uri);
        using var stranger = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(Stranger);
        using var strangerResponse = await stranger.GetAsync(uri);
        using var developer = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(Developer);
        using var developerResponse = await developer.GetAsync(uri);
        using var administrator = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        using var administratorResponse = await administrator.GetAsync(uri);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, strangerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, developerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, administratorResponse.StatusCode);
    }

    [Fact]
    public async Task Root_RedirectsPermanentlyToTheWebsite()
    {
        await using var factory = new ApiFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAsync(new Uri("/", UriKind.Relative));

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal(new Uri("https://www.fatturafacile.eu/"), response.Headers.Location);
    }

    private sealed class DocumentationFactory(bool enabled, bool requireAuthentication) : ApiFactory
    {
        protected override void ConfigureSettings(IDictionary<string, string?> settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            settings["ApiDocumentation:Enabled"] = enabled ? "true" : "false";
            settings["ApiDocumentation:RequireAuthentication"] = requireAuthentication ? "true" : "false";
            settings["ApiDocumentation:AllowedEmails:0"] = " DEVELOPER@api.test ";
        }
    }
}

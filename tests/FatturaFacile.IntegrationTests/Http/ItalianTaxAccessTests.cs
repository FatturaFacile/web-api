// <copyright file="ItalianTaxAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Authentication, role and CSRF checks of the CU, F24 and tax endpoints.
/// </summary>
/// <param name="factory">The factory.</param>
public sealed class ItalianTaxAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        foreach (var (method, path) in Endpoints())
        {
            using var response = await SendAsync(client, method, path);
            Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, $"{method} {path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task AUserDeniedTheModules_IsForbiddenEverywhere()
    {
        using var world = await factory.SeedItalianTaxWorldAsync("TaxDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        foreach (var (method, path) in Endpoints())
        {
            using var response = await SendAsync(client, method, path);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{method} {path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task AReadOnlyUser_ReadsButCannotPost()
    {
        using var world = await factory.SeedItalianTaxWorldAsync("TaxReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var (method, path) in Endpoints())
        {
            using var response = await SendAsync(client, method, path);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden == (method == HttpMethod.Post), $"{method} {path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryPost()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        foreach (var (method, path) in Endpoints().Where(e => e.Method == HttpMethod.Post))
        {
            using var response = await SendAsync(client, method, path);
            Assert.True((int)response.StatusCode == 419, $"{method} {path}: {response.StatusCode}");
        }
    }

    private static IEnumerable<(HttpMethod Method, string Path)> Endpoints()
    {
        yield return (HttpMethod.Get, $"{CuRoot}/certifications/{Guid.CreateVersion7()}/pdf");
        yield return (HttpMethod.Get, $"{CuRoot}/2025");
        yield return (HttpMethod.Post, $"{CuRoot}/2025/build");
        yield return (HttpMethod.Get, $"{CuRoot}/2025/file");
        yield return (HttpMethod.Post, $"{CuRoot}/2025/issue");
        yield return (HttpMethod.Get, $"{CuRoot}/2025/validation");
        yield return (HttpMethod.Post, $"{F24Root}/payments/{Guid.CreateVersion7()}/payments");
        yield return (HttpMethod.Get, $"{F24Root}/2025");
        yield return (HttpMethod.Get, $"{F24Root}/2025/reconciliation");
        yield return (HttpMethod.Post, $"{F24Root}/2025/sync");
        yield return (HttpMethod.Get, $"{TaxRoot}/enasarco/status");
        yield return (HttpMethod.Post, $"{TaxRoot}/preview");
        yield return (HttpMethod.Get, $"{TaxRoot}/stamp-duty/quarterly");
        yield return (HttpMethod.Get, $"{TaxRoot}/withholdings/report");
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string path)
    {
        using var request = new HttpRequestMessage(method, new Uri(path, UriKind.Relative));
        if (method == HttpMethod.Post)
        {
            request.Content = JsonContent.Create(new { });
        }

        return await client.SendAsync(request);
    }
}

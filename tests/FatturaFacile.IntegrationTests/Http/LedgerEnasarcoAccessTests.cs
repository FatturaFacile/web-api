// <copyright file="LedgerEnasarcoAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.EnasarcoTestSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerEnasarcoAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task SaveParameter_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("EnIdemPut");
        var key = "en-put-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PutIdempotentJsonAsync(EnasarcoParametersRoot, ParameterBody(), key);
        using var replay = await world.Client.PutIdempotentJsonAsync(EnasarcoParametersRoot, ParameterBody(), key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Generate_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("EnIdemPost");
        var key = "en-post-" + Guid.NewGuid().ToString("N");
        var body = new { year = 2026, quarter = 1, agent_type = "single_mandate" };
        _ = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody());

        using var first = await world.Client.PostIdempotentAsync(EnasarcoStatementsRoot, body, key);
        using var replay = await world.Client.PostIdempotentAsync(EnasarcoStatementsRoot, body, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task EveryEndpoint_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("EnAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        (HttpMethod Method, string Path)[] endpoints =
        [
            (HttpMethod.Get, EnasarcoParametersRoot),
            (HttpMethod.Put, EnasarcoParametersRoot),
            (HttpMethod.Get, EnasarcoStatementsRoot + "?year=2026&quarter=1"),
            (HttpMethod.Post, EnasarcoStatementsRoot),
            (HttpMethod.Get, EnasarcoSummaryRoot + "?year=2026"),
        ];

        foreach (var (method, path) in endpoints)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, await StatusAsync(anonymous, method, path));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(denied, method, path));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(reader, method, path));
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var save = await client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody());
        using var generate = await client.PostAsJsonAsync(EnasarcoStatementsRoot, new { year = 2026, quarter = 1, agent_type = "single_mandate" });

        Assert.Equal([419, 419], [(int)save.StatusCode, (int)generate.StatusCode]);
    }

    private static async Task<HttpStatusCode> StatusAsync(HttpClient client, HttpMethod method, string path)
    {
        using var request = new HttpRequestMessage(method, path);
        if (method != HttpMethod.Get)
        {
            request.Content = JsonContent.Create(new { });
        }

        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }
}

// <copyright file="PrivacyGovernanceCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PrivacyGovernanceCrossCuttingTests(PrivacyFactory factory) : IClassFixture<PrivacyFactory>
{
    private const string Id = "00000000-0000-7000-8000-000000000001";

    public static TheoryData<string, string> ReadEndpoints => new()
    {
        { "GET", PrivacyTestSupport.Breaches },
        { "GET", PrivacyTestSupport.Breaches + "/active-countdown" },
        { "GET", PrivacyTestSupport.Breaches + "/" + Id + "/notification-dossier" },
        { "GET", PrivacyTestSupport.Consents },
        { "GET", PrivacyTestSupport.Dsar },
        { "GET", PrivacyTestSupport.Dsar + "/" + Id },
        { "GET", PrivacyTestSupport.Dsar + "/" + Id + "/download-package" },
        { "GET", PrivacyTestSupport.Retention },
        { "GET", PrivacyTestSupport.Retention + "/runs" },
        { "GET", PrivacyTestSupport.Ropa },
        { "GET", PrivacyTestSupport.Ropa + "/export" },
    };

    public static TheoryData<string, string> WriteEndpoints => new()
    {
        { "POST", PrivacyTestSupport.Breaches },
        { "PUT", PrivacyTestSupport.Breaches + "/" + Id },
        { "POST", PrivacyTestSupport.Consents },
        { "POST", PrivacyTestSupport.Dsar },
        { "POST", PrivacyTestSupport.Dsar + "/" + Id + "/execute-erasure" },
        { "POST", PrivacyTestSupport.Dsar + "/" + Id + "/extend" },
        { "POST", PrivacyTestSupport.Dsar + "/" + Id + "/generate-package" },
        { "POST", PrivacyTestSupport.Dsar + "/" + Id + "/verify-identity" },
        { "POST", PrivacyTestSupport.Retention + "/run-now" },
        { "PUT", PrivacyTestSupport.Retention + "/" + Id },
        { "POST", PrivacyTestSupport.Ropa },
        { "POST", PrivacyTestSupport.Ropa + "/seed-defaults" },
        { "PUT", PrivacyTestSupport.Ropa + "/" + Id },
        { "DELETE", PrivacyTestSupport.Ropa + "/" + Id },
    };

    public static TheoryData<string, string> AllEndpoints
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var row in ReadEndpoints.Concat(WriteEndpoints))
            {
                data.Add((string)row[0], (string)row[1]);
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task Anonymous_IsUnauthorized(string method, string path)
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await Send(client, method, path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task AMemberDeniedTheSystemModule_IsForbidden(string method, string path)
    {
        var world = await factory.SeedPrivacyWorldAsync("xcut-denied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var response = await Send(client, method, path);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(WriteEndpoints))]
    public async Task AReadOnlyMember_CannotWrite(string method, string path)
    {
        var world = await factory.SeedPrivacyWorldAsync("xcut-reader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await Send(client, method, path);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("read_only_access", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReadingTheRegisters_NeedsASystemRole()
    {
        // The registers belong to the system module: owners and administrators only
        var world = await factory.SeedPrivacyWorldAsync("xcut-read");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { PrivacyTestSupport.Breaches, PrivacyTestSupport.Consents, PrivacyTestSupport.Dsar, PrivacyTestSupport.Retention, PrivacyTestSupport.Ropa })
        {
            using var allowed = await owner.GetAtAsync(path);
            using var refused = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PostAsJsonAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody());
        using var withoutTokenDelete = await client.DeleteAtAsync($"{PrivacyTestSupport.Ropa}/{Id}");
        using var request = new HttpRequestMessage(HttpMethod.Post, PrivacyTestSupport.Ropa + "/seed-defaults") { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        Assert.NotEqual(419, (int)withToken.StatusCode);
    }

    [Theory]
    [InlineData("breaches")]
    [InlineData("dsar")]
    [InlineData("ropa")]
    public async Task Store_ReplaysAnIdempotentRequest(string resource)
    {
        var world = await factory.SeedPrivacyWorldAsync("xcut-idem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = resource switch
        {
            "breaches" => PrivacyTestSupport.BreachBody(),
            "dsar" => PrivacyTestSupport.DsarBody(),
            _ => PrivacyTestSupport.RopaBody(),
        };
        var path = $"{PrivacyTestSupport.Root}/{resource}";
        var key = "privacy-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").Id();
        var replayId = (await replay.ReadJsonAsync()).GetProperty("data").Id();
        using var index = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.False(first.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(firstId, replayId);
        Assert.Equal(1, (await index.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static Task<HttpResponseMessage> Send(HttpClient client, string method, string path)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (!string.Equals(method, "GET", StringComparison.Ordinal) && !string.Equals(method, "DELETE", StringComparison.Ordinal))
        {
            request.Content = JsonContent.Create(new { });
        }

        return client.SendAsync(request);
    }
}

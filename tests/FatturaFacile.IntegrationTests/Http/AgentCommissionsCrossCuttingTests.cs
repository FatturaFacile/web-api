// <copyright file="AgentCommissionsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AgentCommissionsTestSupport.Root;

    private const string SomeId = "00000000-0000-7000-8000-000000000001";

    public static TheoryData<string> ReadPaths { get; } =
    [
        "/agents",
        "/representatives/available",
        "/zones",
        "/rules",
        "/agents/" + SomeId,
        "/rules/resolve?agent_profile_id=" + SomeId,
        "/ledger",
        "/ledger/" + SomeId,
        "/lookups",
        "/enasarco/overview",
        "/fiscal-parameters",
        "/statements",
        "/statements/" + SomeId,
        "/statements/" + SomeId + "/pdf",
    ];

    public static TheoryData<string, string> WritePaths { get; } = new()
    {
        { "POST", "/agents" },
        { "PUT", "/agents/" + SomeId },
        { "DELETE", "/agents/" + SomeId },
        { "POST", "/zones" },
        { "PUT", "/zones/" + SomeId },
        { "DELETE", "/zones/" + SomeId },
        { "POST", "/rules" },
        { "PUT", "/rules/" + SomeId },
        { "DELETE", "/rules/" + SomeId },
        { "POST", "/sync" },
        { "PUT", "/fiscal-parameters" },
        { "DELETE", "/fiscal-parameters/" + SomeId },
        { "POST", "/statements" },
        { "POST", "/statements/preview" },
        { "POST", "/statements/" + SomeId + "/approve" },
        { "POST", "/statements/" + SomeId + "/void" },
        { "POST", "/statements/" + SomeId + "/self-billing" },
        { "POST", "/statements/" + SomeId + "/pay" },
        { "POST", "/statements/" + SomeId + "/send" },
    };

    [Fact]
    public async Task EveryEndpoint_RequiresAuthentication()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        foreach (var path in new[] { "/agents", "/agents/" + SomeId, "/representatives/available", "/zones", "/rules", "/rules/resolve", "/ledger", "/ledger/" + SomeId, "/lookups", "/enasarco/overview", "/fiscal-parameters", "/exports/cu", "/exports/enasarco", "/statements", "/statements/" + SomeId, "/statements/" + SomeId + "/pdf" })
        {
            using var response = await anonymous.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        foreach (var path in new[] { "/agents", "/zones", "/rules", "/sync", "/statements", "/statements/preview", "/statements/" + SomeId + "/approve", "/statements/" + SomeId + "/void", "/statements/" + SomeId + "/self-billing", "/statements/" + SomeId + "/pay", "/statements/" + SomeId + "/send" })
        {
            using var response = await anonymous.PostAsJsonAsync(Root + path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // A fiscal parameter is saved per key, without an identifier in the path
        using var saveParameter = await anonymous.PutAsJsonAsync(Root + "/fiscal-parameters", new { });
        using var deleteParameter = await anonymous.DeleteAtAsync(Root + "/fiscal-parameters/" + SomeId);
        Assert.Equal(HttpStatusCode.Unauthorized, saveParameter.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, deleteParameter.StatusCode);

        foreach (var path in new[] { "/agents/" + SomeId, "/zones/" + SomeId, "/rules/" + SomeId })
        {
            using var update = await anonymous.PutAsJsonAsync(Root + path, new { });
            using var delete = await anonymous.DeleteAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Unauthorized, update.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
        }
    }

    [Theory]
    [MemberData(nameof(ReadPaths))]
    public async Task ReadEndpoints_AreOpenToTheReadRolesAndClosedToTheOthers(string path)
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Read");

        foreach (var email in new[] { world.OwnerEmail, world.SalesEmail, world.ReaderEmail, world.GrantedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var allowed = await client.GetAtAsync(Root + path);
            Assert.NotEqual(HttpStatusCode.Forbidden, allowed.StatusCode);
            Assert.NotEqual(HttpStatusCode.Unauthorized, allowed.StatusCode);
        }

        foreach (var email in new[] { world.MemberEmail, world.DeniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var denied = await client.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
            Assert.Equal("module_access_denied", await denied.ProblemCodeAsync());
        }
    }

    [Theory]
    [MemberData(nameof(WritePaths))]
    public async Task WriteEndpoints_AreClosedToReadOnlyRolesAndToPeopleWithoutAccess(string method, string path)
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Write");

        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var readOnly = await reader.SendAsync(Request(method, path));
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var noAccess = await member.SendAsync(Request(method, path));

        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("read_only_access", await readOnly.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Forbidden, noAccess.StatusCode);
        Assert.Equal("module_access_denied", await noAccess.ProblemCodeAsync());
    }

    [Fact]
    public async Task APersonGrantedTheWritePermission_MaintainsTheConditions()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Grant");
        using var granted = await factory.CreateBearerClientAsync(world.GrantedEmail);

        using var zone = await granted.PostAsJsonAsync(Root + "/zones", new { code = "GR", name = "Granted" });
        using var list = await granted.GetAtAsync(Root + "/zones");

        Assert.Equal(HttpStatusCode.Created, zone.StatusCode);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PostAsJsonAsync(Root + "/zones", new { code = "CSRF", name = "Csrf" });
        using var withoutTokenUpdate = await client.PutAsJsonAsync($"{Root}/rules/{Guid.CreateVersion7()}", new { });
        using var withoutTokenDelete = await client.DeleteAtAsync($"{Root}/agents/{Guid.CreateVersion7()}");
        using var request = new HttpRequestMessage(HttpMethod.Post, Root + "/zones") { Content = JsonContent.Create(new { code = "CSRF", name = "Csrf" }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenUpdate.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        using var withoutTokenSync = await client.PostAsJsonAsync(Root + "/sync", new { });
        using var withoutTokenSave = await client.PutAsJsonAsync(Root + "/fiscal-parameters", new { code = "vat_rate", value = 8 });
        using var withoutTokenStatement = await client.PostAsJsonAsync(Root + "/statements", new { });
        using var withoutTokenApprove = await client.PostAsJsonAsync($"{Root}/statements/{Guid.CreateVersion7()}/approve", new { });
        Assert.Equal(419, (int)withoutTokenSync.StatusCode);
        Assert.Equal(419, (int)withoutTokenSave.StatusCode);
        Assert.Equal(419, (int)withoutTokenStatement.StatusCode);
        Assert.Equal(419, (int)withoutTokenApprove.StatusCode);
        Assert.Equal(HttpStatusCode.Created, withToken.StatusCode);
    }

    [Theory]
    [InlineData("/zones")]
    [InlineData("/rules")]
    [InlineData("/agents")]
    public async Task Create_WithIdempotencyKey_ReplaysTheStoredResponse(string path)
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Idempotency");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var key = "agents-" + Guid.NewGuid().ToString("N");
        object body = path switch
        {
            "/zones" => new { code = "IDEM", name = "Idem" },
            "/rules" => new { name = "Idem", rate_type = "percentage", rate = 4 },
            _ => new { sales_representative_id = world.Anna, agent_type = "direct", fiscal_regime = "none" },
        };

        using var first = await sales.PostIdempotentAsync(Root + path, body, key);
        using var replay = await sales.PostIdempotentAsync(Root + path, body, key);
        using var reused = await sales.PostIdempotentAsync(Root + path, new { other = 1 }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.False(first.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
    }

    private static HttpRequestMessage Request(string method, string path) =>
        new(new HttpMethod(method), Root + path) { Content = JsonContent.Create(new { }) };
}

// <copyright file="AiCognitiveCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiCognitiveCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiCognitiveTestSupport.Root;

    private const string SomeId = "00000000-0000-7000-8000-000000000001";

    public static TheoryData<string> SuggestionReadPaths { get; } = ["/suggestions", "/suggestions/" + SomeId];

    public static TheoryData<string> AdminReadPaths { get; } = ["/settings", "/usage-audit"];

    public static TheoryData<string, string> SuggestionWritePaths { get; } = new()
    {
        { "POST", "/suggestions/extract" },
        { "POST", "/suggestions/" + SomeId + "/approve" },
        { "POST", "/suggestions/" + SomeId + "/reject" },
    };

    public static TheoryData<string, string> AdminWritePaths { get; } = new()
    {
        { "PUT", "/settings/providers/ollama" },
        { "PUT", "/settings/rules/extraction_contact" },
    };

    [Fact]
    public async Task EveryEndpoint_RequiresAuthentication()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        foreach (var path in new[] { "/settings", "/suggestions", "/suggestions/" + SomeId, "/usage-audit" })
        {
            using var response = await anonymous.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        foreach (var path in new[] { "/suggestions/extract", "/suggestions/" + SomeId + "/approve", "/suggestions/" + SomeId + "/reject" })
        {
            using var response = await anonymous.PostAsJsonAsync(Root + path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        foreach (var path in new[] { "/settings/providers/ollama", "/settings/rules/extraction_contact" })
        {
            using var response = await anonymous.PutAsJsonAsync(Root + path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Theory]
    [MemberData(nameof(SuggestionReadPaths))]
    public async Task SuggestionReads_AreOpenToTheReviewRolesAndClosedToTheOthers(string path)
    {
        var world = await factory.SeedAiWorldAsync("Review");

        foreach (var email in new[] { world.OwnerEmail, world.SalesEmail, world.ReaderEmail })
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
    [MemberData(nameof(AdminReadPaths))]
    public async Task AdministrationReads_AreOpenToTheOwnerOnly(string path)
    {
        var world = await factory.SeedAiWorldAsync("Admin");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var allowed = await owner.GetAtAsync(Root + path);
        using var denied = await sales.GetAtAsync(Root + path);

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("module_access_denied", await denied.ProblemCodeAsync());
    }

    [Theory]
    [MemberData(nameof(SuggestionWritePaths))]
    public async Task SuggestionWrites_AreClosedToReadOnlyRolesAndToPeopleWithoutAccess(string method, string path)
    {
        var world = await factory.SeedAiWorldAsync("SuggestionWrite");

        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var readOnly = await reader.SendAsync(Request(method, path));
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var noAccess = await member.SendAsync(Request(method, path));

        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("read_only_access", await readOnly.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Forbidden, noAccess.StatusCode);
        Assert.Equal("module_access_denied", await noAccess.ProblemCodeAsync());
    }

    [Theory]
    [MemberData(nameof(AdminWritePaths))]
    public async Task AdministrationWrites_AreClosedToEveryoneButTheOwner(string method, string path)
    {
        var world = await factory.SeedAiWorldAsync("AdminWrite");

        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var denied = await sales.SendAsync(Request(method, path));

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("module_access_denied", await denied.ProblemCodeAsync());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var extract = await client.PostAsJsonAsync(Root + "/suggestions/extract", new { });
        using var approve = await client.PostAsJsonAsync($"{Root}/suggestions/{SomeId}/approve", new { });
        using var reject = await client.PostAsJsonAsync($"{Root}/suggestions/{SomeId}/reject", new { });
        using var provider = await client.PutAsJsonAsync(Root + "/settings/providers/ollama", new { });
        using var rule = await client.PutAsJsonAsync(Root + "/settings/rules/extraction_contact", new { });
        using var withToken = new HttpRequestMessage(HttpMethod.Put, Root + "/settings/rules/extraction_contact")
        {
            Content = JsonContent.Create(new { is_enabled = true, auto_approve_enabled = false, auto_approve_min_confidence = 0.95, data_classification = "confidential_pii" }),
        };
        withToken.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var accepted = await client.SendAsync(withToken);

        Assert.Equal(419, (int)extract.StatusCode);
        Assert.Equal(419, (int)approve.StatusCode);
        Assert.Equal(419, (int)reject.StatusCode);
        Assert.Equal(419, (int)provider.StatusCode);
        Assert.Equal(419, (int)rule.StatusCode);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
    }

    [Fact]
    public async Task Extract_WithIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedAiWorldAsync("Idempotency");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var key = "ai-" + Guid.NewGuid().ToString("N");
        var body = new { kind = "contact", source_type = "email", text = "Please create the customer Rossi SA in Zurich." };

        using var first = await sales.PostIdempotentAsync(Root + "/suggestions/extract", body, key);
        using var replay = await sales.PostIdempotentAsync(Root + "/suggestions/extract", body, key);
        using var reused = await sales.PostIdempotentAsync(Root + "/suggestions/extract", new { other = 1 }, key);

        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
    }

    [Fact]
    public async Task Suggestion_OfAnotherCompany_IsNotFound()
    {
        var world = await factory.SeedAiWorldAsync("Isolation");
        var foreignSuggestion = await factory.AddAiSuggestionAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await owner.GetAtAsync($"{Root}/suggestions/{foreignSuggestion}");
        using var approve = await owner.PostAsJsonAsync($"{Root}/suggestions/{foreignSuggestion}/approve", new { });
        using var reject = await owner.PostAsJsonAsync($"{Root}/suggestions/{foreignSuggestion}/reject", new { reason = "not mine" });
        using var list = await owner.GetAtAsync(Root + "/suggestions");

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal("ai_suggestion_not_found", await show.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, approve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, reject.StatusCode);
        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    private static HttpRequestMessage Request(string method, string path) =>
        new(new HttpMethod(method), Root + path) { Content = JsonContent.Create(new { }) };
}

// <copyright file="AiOrchestratorPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiOrchestratorPolicyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiOrchestratorTestSupport.Root;

    public static TheoryData<string, string> AllEndpoints { get; } = new()
    {
        { "GET", "/routing-policies" },
        { "PUT", "/routing-policies/ChatCopilot" },
        { "POST", "/routing-policies/test-connectivity" },
        { "PUT", "/residency" },
        { "PUT", "/budget-cap" },
        { "GET", "/telemetry/consumption" },
    };

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task EveryEndpoint_RequiresAuthentication(string method, string path)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "CloudAllowed" });

        Assert.Equal(419, (int)response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task Modules_AreClosedToAMemberAndToADeniedAdministrator(string method, string path)
    {
        var world = await factory.SeedAiWorldAsync("OrchModules");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "orchdenied", TenantRoles.Admin, "deny:ai_orchestrator");

        foreach (var email in new[] { world.MemberEmail, deniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path) { Content = JsonContent.Create(new { }) });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("module_access_denied", await response.ProblemCodeAsync());
        }
    }

    [Fact]
    public async Task ReadOnlyRoles_ReadButNeverWrite()
    {
        var world = await factory.SeedAiWorldAsync("OrchReader");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var read = await reader.GetAtAsync(Root + "/routing-policies");
        using var telemetry = await reader.GetAtAsync(Root + "/telemetry/consumption");
        using var write = await reader.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "CloudAllowed" });
        using var test = await reader.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", provider = "LocalOllama" });

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.OK, telemetry.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, test.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheCatalogueAndTheCapabilitiesWithoutAPolicy()
    {
        var world = await factory.SeedAiWorldAsync("OrchIndex");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.GetAtAsync(Root + "/routing-policies");
        using var saved = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", LocalBody("llama3.3:70b"));
        using var after = await owner.GetAtAsync(Root + "/routing-policies");

        var first = await empty.ReadJsonAsync();
        Assert.Equal(0, first.GetProperty("data").GetArrayLength());
        Assert.Equal(5, first.GetProperty("meta").GetProperty("missing_capabilities").GetArrayLength());
        Assert.Equal(6, first.GetProperty("meta").GetProperty("providers").GetArrayLength());
        Assert.Equal("https://generativelanguage.googleapis.com", first.GetProperty("meta").GetProperty("providers")[0].GetProperty("default_base_url").GetString());
        Assert.Equal(3, first.GetProperty("meta").GetProperty("currencies").GetArrayLength());
        Assert.Equal(3, first.GetProperty("meta").GetProperty("residency_modes").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var second = await after.ReadJsonAsync();
        Assert.Equal(1, second.GetProperty("data").GetArrayLength());
        Assert.Equal(4, second.GetProperty("meta").GetProperty("missing_capabilities").GetArrayLength());
    }

    [Fact]
    public async Task Update_SavesALocalPolicyWithItsDefaultEndpoint()
    {
        var world = await factory.SeedAiWorldAsync("OrchLocal");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PutAsJsonAsync(Root + "/routing-policies/DocumentVisionOcr", LocalBody("qwen2.5vl:7b"));

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("DocumentVisionOcr", data.GetProperty("task_capability").GetString());
        Assert.Equal("LocalOllama", data.GetProperty("primary_provider").GetString());
        Assert.Equal("http://localhost:11434", data.GetProperty("endpoint_base_url").GetString());
        Assert.False(data.GetProperty("has_api_key").GetBoolean());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.True(data.GetProperty("enable_pii_scrubbing_before_cloud_call").GetBoolean());
        Assert.Equal("CHF", data.GetProperty("budget_currency").GetString());
    }

    [Fact]
    public async Task Update_NeverReturnsKeysAndKeepsThemUntilTheyAreRemovedOrTheProviderChanges()
    {
        var world = await factory.SeedAiWorldAsync("OrchKeys");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var withoutKey = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", CloudBody(apiKey: null));
        using var created = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", CloudBody("sk-secret-1234"));
        using var kept = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", CloudBody(apiKey: null));
        using var removed = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalOllama", model_identifier = "llama3.3:70b", data_residency_mode = "CloudAllowed", remove_api_key = true });
        using var switched = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", CloudBody(apiKey: null));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutKey.StatusCode);
        Assert.Equal("ai_orch_api_key_required", await withoutKey.ProblemCodeAsync());
        var made = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.True(made.GetProperty("has_api_key").GetBoolean());
        Assert.Equal("1234", made.GetProperty("api_key_last4").GetString());
        Assert.Null(made.GetProperty("endpoint_base_url").GetString());
        Assert.False(made.TryGetProperty("encrypted_api_key", out _));
        Assert.True((await kept.ReadJsonAsync()).GetProperty("data").GetProperty("has_api_key").GetBoolean());
        Assert.False((await removed.ReadJsonAsync()).GetProperty("data").GetProperty("has_api_key").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, switched.StatusCode);
    }

    [Fact]
    public async Task Update_StoresAFallbackWithItsOwnKeyAndDropsItWhenNoneIsSent()
    {
        var world = await factory.SeedAiWorldAsync("OrchFallback");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var saved = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new
        {
            primary_provider = "OpenAi",
            model_identifier = "gpt-4o",
            api_key = "sk-primary-9999",
            fallback_provider = "AnthropicClaude",
            fallback_api_key = "sk-claude-4321",
            fallback_endpoint_base_url = "https://eu.anthropic.example/",
            data_residency_mode = "CloudAllowed",
            enable_pii_scrubbing_before_cloud_call = false,
            is_active = false,
        });
        using var kept = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new
        {
            primary_provider = "OpenAi",
            model_identifier = "gpt-4o",
            fallback_provider = "AnthropicClaude",
            fallback_model_identifier = "claude-3-5-haiku-latest",
            data_residency_mode = "CloudAllowed",
        });
        using var dropped = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", data_residency_mode = "CloudAllowed" });

        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("AnthropicClaude", data.GetProperty("fallback_provider").GetString());
        Assert.Equal("gpt-4o", data.GetProperty("fallback_model_identifier").GetString());
        Assert.Equal("https://eu.anthropic.example", data.GetProperty("fallback_endpoint_base_url").GetString());
        Assert.True(data.GetProperty("has_fallback_api_key").GetBoolean());
        Assert.False(data.GetProperty("enable_pii_scrubbing_before_cloud_call").GetBoolean());
        Assert.False(data.GetProperty("is_active").GetBoolean());
        var second = (await kept.ReadJsonAsync()).GetProperty("data");
        Assert.True(second.GetProperty("has_fallback_api_key").GetBoolean());
        Assert.Equal("claude-3-5-haiku-latest", second.GetProperty("fallback_model_identifier").GetString());
        var third = (await dropped.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, third.GetProperty("fallback_provider").ValueKind);
        Assert.False(third.GetProperty("has_fallback_api_key").GetBoolean());
    }

    [Fact]
    public async Task Update_AppliesTheDomainRules()
    {
        var world = await factory.SeedAiWorldAsync("OrchRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var sameRoute = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "k-1234", fallback_provider = "OpenAi", data_residency_mode = "CloudAllowed" });
        using var claudeEmbeddings = await owner.PutAsJsonAsync(Root + "/routing-policies/TextEmbeddingsRag", new { primary_provider = "AnthropicClaude", model_identifier = "x", api_key = "k-1234", data_residency_mode = "CloudAllowed" });
        using var claudeFallbackEmbeddings = await owner.PutAsJsonAsync(Root + "/routing-policies/TextEmbeddingsRag", new { primary_provider = "OpenAi", model_identifier = "x", api_key = "k-1234", fallback_provider = "AnthropicClaude", fallback_api_key = "k-4321", data_residency_mode = "CloudAllowed" });
        using var strictCloud = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "x", api_key = "k-1234", data_residency_mode = "StrictLocalOnPremiseOnly" });
        using var strictFallback = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalOllama", model_identifier = "x", fallback_provider = "OpenAi", fallback_api_key = "k-1234", data_residency_mode = "StrictLocalOnPremiseOnly" });
        using var regionalNoEndpoint = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "x", api_key = "k-1234", data_residency_mode = "EuChRegionOnly" });
        using var regionalWithEndpoint = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "x", api_key = "k-1234", endpoint_base_url = "https://eu.openai.example/v1", data_residency_mode = "EuChRegionOnly" });
        using var fallbackKey = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalOllama", model_identifier = "x", fallback_provider = "OpenAi", data_residency_mode = "CloudAllowed" });

        Assert.Equal("ai_orch_fallback_same_as_primary", await sameRoute.ProblemCodeAsync());
        Assert.Equal("ai_orch_capability_not_supported", await claudeEmbeddings.ProblemCodeAsync());
        Assert.Equal("ai_orch_capability_not_supported", await claudeFallbackEmbeddings.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Forbidden, strictCloud.StatusCode);
        Assert.Equal("ai_orch_residency_blocked", await strictCloud.ProblemCodeAsync());
        Assert.Equal("ai_orch_residency_blocked", await strictFallback.ProblemCodeAsync());
        Assert.Equal("ai_orch_residency_blocked", await regionalNoEndpoint.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, regionalWithEndpoint.StatusCode);
        Assert.Equal("ai_orch_api_key_required", await fallbackKey.ProblemCodeAsync());
    }

    [Theory]
    [InlineData("http://api.example.com", "ai_orch_endpoint_invalid")]
    [InlineData("ftp://api.example.com", "ai_orch_endpoint_invalid")]
    [InlineData("https://user:pass@api.example.com", "ai_orch_endpoint_invalid")]
    [InlineData("https://169.254.169.254/latest", "ai_orch_endpoint_invalid")]
    [InlineData("https://[fe80::1]/x", "ai_orch_endpoint_invalid")]
    [InlineData("not a url", "ai_orch_endpoint_invalid")]
    public async Task Update_RefusesUnsafeEndpoints(string endpoint, string code)
    {
        var world = await factory.SeedAiWorldAsync("OrchEndpoint");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "x", api_key = "k-1234", endpoint_base_url = endpoint, data_residency_mode = "CloudAllowed" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(code, await response.ProblemCodeAsync());
    }

    [Fact]
    public async Task Update_AcceptsALocalHttpEndpointAndTheVendorHostAsNull()
    {
        var world = await factory.SeedAiWorldAsync("OrchHttpLocal");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var local = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalVllm", model_identifier = "m", endpoint_base_url = "http://gpu.lan:8000/", data_residency_mode = "StrictLocalOnPremiseOnly" });
        using var vendor = await owner.PutAsJsonAsync(Root + "/routing-policies/DocumentVisionOcr", new { primary_provider = "OpenAi", model_identifier = "m", api_key = "k-1234", endpoint_base_url = "https://api.openai.com/v1/", data_residency_mode = "CloudAllowed" });

        Assert.Equal("http://gpu.lan:8000", (await local.ReadJsonAsync()).GetProperty("data").GetProperty("endpoint_base_url").GetString());
        Assert.Equal(JsonValueKind.Null, (await vendor.ReadJsonAsync()).GetProperty("data").GetProperty("endpoint_base_url").ValueKind);
    }

    [Fact]
    public async Task Update_ValidatesTheBody()
    {
        var world = await factory.SeedAiWorldAsync("OrchValidation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { });
        using var unknown = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "Nope", model_identifier = new string('m', 161), fallback_provider = "Nope", data_residency_mode = "Nope" });
        using var types = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalOllama", model_identifier = "m", data_residency_mode = "CloudAllowed", remove_api_key = "maybe", is_active = "maybe", enable_pii_scrubbing_before_cloud_call = "maybe", remove_fallback_api_key = "maybe" });
        using var tooLong = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalOllama", model_identifier = "m", data_residency_mode = "CloudAllowed", api_key = new string('k', 501), endpoint_base_url = new string('e', 501), fallback_api_key = new string('k', 501) });
        using var notFound = await owner.PutAsJsonAsync(Root + "/routing-policies/Nope", LocalBody("m"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
    }

    [Fact]
    public async Task Policies_AreIsolatedBetweenCompanies()
    {
        var world = await factory.SeedAiWorldAsync("OrchIsolation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var saved = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", LocalBody("llama3.3:70b"));
        using var theirs = await foreign.GetAtAsync(Root + "/routing-policies");
        using var theirOwn = await foreign.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", LocalBody("mistral-nemo"));
        using var mine = await owner.GetAtAsync(Root + "/routing-policies");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(0, (await theirs.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, theirOwn.StatusCode);
        var list = (await mine.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal("llama3.3:70b", list[0].GetProperty("model_identifier").GetString());
    }

    [Fact]
    public async Task Update_HonoursAnIdempotencyKey()
    {
        var world = await factory.SeedAiWorldAsync("OrchIdempotency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = new HttpRequestMessage(HttpMethod.Put, Root + "/routing-policies/ChatCopilot") { Content = JsonContent.Create(LocalBody("llama3.3:70b")) };
        first.Headers.Add("Idempotency-Key", "orch-policy-1");
        using var second = new HttpRequestMessage(HttpMethod.Put, Root + "/routing-policies/ChatCopilot") { Content = JsonContent.Create(LocalBody("llama3.3:70b")) };
        second.Headers.Add("Idempotency-Key", "orch-policy-1");

        using var one = await owner.SendAsync(first);
        using var two = await owner.SendAsync(second);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (one.StatusCode, two.StatusCode));
        Assert.Equal((await one.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString(), (await two.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
    }

    private static object LocalBody(string model) => new { primary_provider = "LocalOllama", model_identifier = model, data_residency_mode = "CloudAllowed" };

    private static object CloudBody(string? apiKey) => new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = apiKey, data_residency_mode = "CloudAllowed" };
}

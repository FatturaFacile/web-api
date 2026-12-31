// <copyright file="AiGovernanceRoutingPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiGovernanceRoutingPolicyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiGovernanceTestSupport.Root + "/routing-policies";
    private const string PoliciesRoot = AiGovernanceTestSupport.Root + "/policy";
    private const string Missing = "/00000000-0000-0000-0000-000000000001";

    public static TheoryData<string, string> AllEndpoints { get; } = new()
    {
        { "GET", string.Empty },
        { "POST", string.Empty },
        { "GET", Missing },
        { "PUT", Missing },
        { "DELETE", Missing },
        { "POST", Missing + "/test" },
    };

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task EveryEndpoint_RequiresAuthentication(string method, string path)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(AllEndpoints))]
    public async Task Module_IsClosedToMembersReadersAndDeniedAdministrators(string method, string path)
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingModules");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govrdenied", TenantRoles.Admin, "deny:ai_governance");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, deniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path) { Content = JsonContent.Create(new { }) });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            // A read-only role is refused by the tenant context before the module check on every write.
            Assert.Equal(string.Equals(email, world.ReaderEmail, StringComparison.Ordinal) && !string.Equals(method, "GET", StringComparison.OrdinalIgnoreCase) ? "read_only_access" : "module_access_denied", await response.ProblemCodeAsync());
        }
    }

    [Fact]
    public async Task AReadOnlyGrantReadsTheRulesButCannotChangeOrTestThem()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingViewer");
        var (_, viewerEmail) = await factory.AddMemberAsync(world.Tenant, "viewer", TenantRoles.Member, "ai_governance.view");
        var id = await factory.AddRoutingRuleAsync(world.Tenant);
        using var viewer = await factory.CreateBearerClientAsync(viewerEmail);

        using var list = await viewer.GetAtAsync(Root);
        using var show = await viewer.GetAtAsync(Root + "/" + id);
        using var create = await viewer.PostAsJsonAsync(Root, LocalBody());
        using var update = await viewer.PutAsJsonAsync(Root + "/" + id, new { model_name = "other" });
        using var delete = await viewer.DeleteAtAsync(Root + "/" + id);
        using var test = await viewer.PostAsJsonAsync(Root + "/" + id + "/test", new { });

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, test.StatusCode);
    }

    [Fact]
    public async Task Index_CreatesTheBaselinePresetsOnceAndDoesNotRecreateThemAfterTheyAreDeleted()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingPresets");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.GetAtAsync(Root);
        using var second = await owner.GetAtAsync(Root);
        var rows = (await first.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(6, rows.GetArrayLength());
        Assert.Equal(6, (await second.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(6, await factory.CountRoutingRulesAsync(world.Tenant));
        Assert.Equal(4, rows.EnumerateArray().Count(r => r.GetProperty("is_sovereign_local").GetBoolean()));
        Assert.Equal(2, rows.EnumerateArray().Count(r => !r.GetProperty("is_active").GetBoolean()));

        foreach (var row in rows.EnumerateArray())
        {
            using var delete = await owner.DeleteAtAsync(Root + "/" + row.GetProperty("id").GetGuid());
            Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        }

        using var after = await owner.GetAtAsync(Root);

        Assert.Equal(0, (await after.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, await factory.CountRoutingRulesAsync(world.Tenant));
        Assert.Equal(6, await factory.CountRoutingRulesAsync(world.Tenant, includeDeleted: true));
    }

    [Fact]
    public async Task ReadingThePolicyAlsoCreatesTheBaselinePresets()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingPolicyPresets");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var policy = await owner.GetAtAsync(PoliciesRoot);

        Assert.Equal(HttpStatusCode.OK, policy.StatusCode);
        Assert.Equal(6, await factory.CountRoutingRulesAsync(world.Tenant));
        Assert.Equal(0, await factory.CountRoutingRulesAsync(world.Foreign));
    }

    [Fact]
    public async Task Index_DoesNotCreatePresetsForACompanyThatAlreadyHasRules()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingOwnRules");
        _ = await factory.AddRoutingRuleAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root);

        Assert.Equal(1, (await response.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Index_FiltersByClassFeatureAndState()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingFilters");
        _ = await factory.AddRoutingRuleAsync(world.Tenant, r =>
        {
            r.DataSensitivityClass = DataSensitivityClasses.Confidential;
            r.FeatureModule = "ocr";
        });
        _ = await factory.AddRoutingRuleAsync(world.Tenant, r =>
        {
            r.DataSensitivityClass = DataSensitivityClasses.Public;
            r.IsActive = false;
        });
        _ = await factory.AddRoutingRuleAsync(world.Foreign, r => r.DataSensitivityClass = DataSensitivityClasses.Confidential);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync(Root);
        using var byClass = await owner.GetAtAsync(Root + "?data_sensitivity_class=confidential");
        using var byFeature = await owner.GetAtAsync(Root + "?feature_module=ocr");
        using var inactive = await owner.GetAtAsync(Root + "?is_active=false");
        using var active = await owner.GetAtAsync(Root + "?is_active=true");

        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byClass.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("ocr", (await byFeature.ReadJsonAsync()).GetProperty("data")[0].GetProperty("feature_module").GetString());
        Assert.Equal("public", (await inactive.ReadJsonAsync()).GetProperty("data")[0].GetProperty("data_sensitivity_class").GetString());
        Assert.Equal("confidential", (await active.ReadJsonAsync()).GetProperty("data")[0].GetProperty("data_sensitivity_class").GetString());
    }

    [Fact]
    public async Task Index_RejectsFiltersThatCannotBeRead()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingBadFilters");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "?data_sensitivity_class=secret&feature_module=nope&is_active=maybe");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["data_sensitivity_class", "feature_module", "is_active"], await response.ErrorFieldsAsync());
    }

    [Fact]
    public async Task Store_CreatesALocalRuleWithTheDefaultsOfTheProvider()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingStoreLocal");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, LocalBody());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("confidential", data.GetProperty("data_sensitivity_class").GetString());
        Assert.Equal("ollama", data.GetProperty("primary_provider").GetString());
        Assert.Equal("llama3.1:8b", data.GetProperty("model_name").GetString());
        Assert.True(data.GetProperty("is_sovereign_local").GetBoolean());
        Assert.True(data.GetProperty("is_sovereign").GetBoolean());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.False(data.GetProperty("has_api_key").GetBoolean());
        Assert.Equal(4096, data.GetProperty("max_tokens_per_request").GetInt32());
        Assert.Equal(1, await factory.CountRoutingRulesAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_KeepsTheApiKeyOfACloudRuleEncryptedAndNeverReturnsIt()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingStoreCloud");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new
        {
            data_sensitivity_class = "internal",
            primary_provider = "azure_openai_ch_north",
            model_name = "gpt-4o",
            endpoint_url = "https://company.openai.azure.com",
            region_code = "CH",
            zero_data_retention = true,
            api_key = "sk-very-secret-value",
            max_tokens_per_request = 2048,
            temperature_cap = 0.456,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.True(data.GetProperty("has_api_key").GetBoolean());
        Assert.False(data.GetProperty("is_sovereign_local").GetBoolean());
        Assert.True(data.GetProperty("is_sovereign").GetBoolean());
        Assert.Equal(2048, data.GetProperty("max_tokens_per_request").GetInt32());
        Assert.Equal(0.46m, data.GetProperty("temperature_cap").GetDecimal());
        Assert.False(data.TryGetProperty("api_key", out _));
        Assert.False(data.TryGetProperty("encrypted_api_key", out _));

        var stored = await factory.ReadEncryptedKeyAsync(data.GetProperty("id").GetGuid());
        Assert.False(string.IsNullOrEmpty(stored));
        Assert.DoesNotContain("sk-very-secret-value", stored, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Store_RefusesRoutesThatWouldLeakSensitiveData()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingUnsafe");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var primary = await owner.PostAsJsonAsync(Root, new { data_sensitivity_class = "confidential", primary_provider = "openai_zdr", model_name = "gpt", region_code = "US", zero_data_retention = true });
        using var notLocal = await owner.PostAsJsonAsync(Root, new { data_sensitivity_class = "public", primary_provider = "openai_zdr", model_name = "gpt", is_sovereign_local = true });
        using var fallback = await owner.PostAsJsonAsync(Root, new { data_sensitivity_class = "confidential", primary_provider = "ollama", model_name = "llama3", fallback_provider = "openai_zdr", fallback_region_code = "US", fallback_zero_data_retention = false });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, primary.StatusCode);
        Assert.Equal("unsafe_primary_route", await primary.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notLocal.StatusCode);
        Assert.Equal("cloud_provider_not_local", await notLocal.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, fallback.StatusCode);
        Assert.Equal("unsafe_fallback_route", await fallback.ProblemCodeAsync());
        Assert.Equal(0, await factory.CountRoutingRulesAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_RejectsInvalidFields()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var wrong = await owner.PostAsJsonAsync(Root, new
        {
            data_sensitivity_class = "secret",
            feature_module = "nope",
            primary_provider = "nobody",
            fallback_provider = "nobody",
            model_name = new string('m', 121),
            endpoint_url = "ftp://example.org",
            region_code = "XX",
            max_tokens_per_request = 5,
        });
        using var types = await owner.PostAsJsonAsync(Root, new { data_sensitivity_class = "internal", primary_provider = "ollama", model_name = 7, is_active = "yes", is_sovereign_local = "local" });
        using var cloudHttp = await owner.PostAsJsonAsync(Root, new { data_sensitivity_class = "public", primary_provider = "openai_zdr", model_name = "gpt", endpoint_url = "http://api.example.org" });
        using var privateAddress = await owner.PostAsJsonAsync(Root, new { data_sensitivity_class = "public", primary_provider = "openai_zdr", model_name = "gpt", endpoint_url = "https://127.0.0.1" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["data_sensitivity_class", "model_name", "primary_provider"], await empty.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        var wrongFields = await wrong.ErrorFieldsAsync();
        foreach (var field in new[] { "data_sensitivity_class", "feature_module", "primary_provider", "fallback_provider", "model_name", "endpoint_url", "region_code", "max_tokens_per_request" })
        {
            Assert.Contains(field, wrongFields);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        var typeFields = await types.ErrorFieldsAsync();
        Assert.Contains("model_name", typeFields);
        Assert.Contains("is_active", typeFields);
        Assert.Contains("is_sovereign_local", typeFields);
        Assert.Equal(["endpoint_url"], await cloudHttp.ErrorFieldsAsync());
        Assert.Equal(["endpoint_url"], await privateAddress.ErrorFieldsAsync());
    }

    [Fact]
    public async Task Store_HonoursAnIdempotencyKey()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingIdempotency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.SendWithKeyAsync(HttpMethod.Post, Root, LocalBody(), "gov-routing-1");
        using var second = await owner.SendWithKeyAsync(HttpMethod.Post, Root, LocalBody(), "gov-routing-1");

        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (first.StatusCode, second.StatusCode));
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid(),
            (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
        Assert.Equal(1, await factory.CountRoutingRulesAsync(world.Tenant));
    }

    [Fact]
    public async Task Show_ReturnsTheRuleAndHidesTheRulesOfOtherCompanies()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingShow");
        var id = await factory.AddRoutingRuleAsync(world.Tenant, r => r.EncryptedApiKey = "cipher");
        var foreign = await factory.AddRoutingRuleAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var own = await owner.GetAtAsync(Root + "/" + id);
        using var stranger = await owner.GetAtAsync(Root + "/" + foreign);
        using var unknown = await owner.GetAtAsync(Root + "/" + Guid.NewGuid());

        var data = (await own.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, data.GetProperty("id").GetGuid());
        Assert.True(data.GetProperty("has_api_key").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatAreSentAndClearsTheOnesSetToNull()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingUpdate");
        var id = await factory.AddRoutingRuleAsync(world.Tenant, r =>
        {
            r.FeatureModule = "ocr";
            r.EndpointUrl = "http://localhost:11434";
            r.EncryptedApiKey = "cipher";
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var partial = await owner.PutAsJsonAsync(Root + "/" + id, new { model_name = "llama3.2", is_active = false, temperature_cap = 0.5 });
        using var cleared = await owner.PutAsJsonAsync(Root + "/" + id, new { feature_module = (string?)null, endpoint_url = (string?)null });

        var first = (await partial.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, partial.StatusCode);
        Assert.Equal("llama3.2", first.GetProperty("model_name").GetString());
        Assert.False(first.GetProperty("is_active").GetBoolean());
        Assert.Equal(0.5m, first.GetProperty("temperature_cap").GetDecimal());
        Assert.Equal("ocr", first.GetProperty("feature_module").GetString());
        Assert.True(first.GetProperty("has_api_key").GetBoolean());
        var second = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, second.GetProperty("feature_module").ValueKind);
        Assert.Equal(JsonValueKind.Null, second.GetProperty("endpoint_url").ValueKind);
        Assert.Equal("llama3.2", second.GetProperty("model_name").GetString());
    }

    [Fact]
    public async Task Update_ReplacesTheApiKeyAndRefusesUnsafeChanges()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingUpdateGuard");
        var id = await factory.AddRoutingRuleAsync(world.Tenant, r => r.DataSensitivityClass = DataSensitivityClasses.Confidential);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var key = await owner.PutAsJsonAsync(Root + "/" + id, new { api_key = "sk-new-key" });
        using var unsafeRule = await owner.PutAsJsonAsync(Root + "/" + id, new { is_sovereign_local = false, zero_data_retention = false, region_code = "US" });
        using var notLocal = await owner.PutAsJsonAsync(Root + "/" + id, new { primary_provider = "openai_zdr", is_sovereign_local = true });

        Assert.Equal(HttpStatusCode.OK, key.StatusCode);
        Assert.True((await key.ReadJsonAsync()).GetProperty("data").GetProperty("has_api_key").GetBoolean());
        Assert.False(string.IsNullOrEmpty(await factory.ReadEncryptedKeyAsync(id)));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsafeRule.StatusCode);
        Assert.Equal("unsafe_primary_route", await unsafeRule.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notLocal.StatusCode);
        Assert.Equal("cloud_provider_not_local", await notLocal.ProblemCodeAsync());
    }

    [Fact]
    public async Task Update_RejectsInvalidFieldsAndUnknownOrForeignRules()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingUpdateInvalid");
        var id = await factory.AddRoutingRuleAsync(world.Tenant);
        var foreign = await factory.AddRoutingRuleAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await owner.PutAsJsonAsync(Root + "/" + id, new { model_name = (string?)null, region_code = "XX", temperature_cap = "hot" });
        using var stranger = await owner.PutAsJsonAsync(Root + "/" + foreign, new { model_name = "x" });
        using var unknown = await owner.PutAsJsonAsync(Root + "/" + Guid.NewGuid(), new { model_name = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var fields = await invalid.ErrorFieldsAsync();
        Assert.Contains("model_name", fields);
        Assert.Contains("region_code", fields);
        Assert.Contains("temperature_cap", fields);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesTheRuleOfTheCompanyOnly()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingDestroy");
        var id = await factory.AddRoutingRuleAsync(world.Tenant);
        var foreign = await factory.AddRoutingRuleAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var deleted = await owner.DeleteAtAsync(Root + "/" + id);
        using var again = await owner.DeleteAtAsync(Root + "/" + id);
        using var stranger = await owner.DeleteAtAsync(Root + "/" + foreign);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(0, await factory.CountRoutingRulesAsync(world.Tenant));
        Assert.Equal(1, await factory.CountRoutingRulesAsync(world.Foreign));
    }

    [Fact]
    public async Task Test_ReportsThatTheProbeIsUnavailableForThePrimaryAndTheFallback()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingTest");
        var single = await factory.AddRoutingRuleAsync(world.Tenant);
        var withFallback = await factory.AddRoutingRuleAsync(world.Tenant, r =>
        {
            r.FallbackProvider = LlmProviders.Vllm;
            r.FallbackModelName = "mistral";
            r.FallbackRegionCode = RegionCodes.Ch;
            r.FallbackZeroDataRetention = true;
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var one = await owner.PostAsJsonAsync(Root + "/" + single + "/test", new { });
        using var two = await owner.PostAsJsonAsync(Root + "/" + withFallback + "/test", new { });

        Assert.Equal(HttpStatusCode.OK, one.StatusCode);
        var first = (await one.ReadJsonAsync()).GetProperty("data");
        Assert.False(first.GetProperty("ok").GetBoolean());
        Assert.Equal(1, first.GetProperty("results").GetArrayLength());
        Assert.Equal("probe_unavailable", first.GetProperty("results")[0].GetProperty("error").GetString());
        var second = (await two.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, second.GetProperty("results").GetArrayLength());
        Assert.Equal("vllm", second.GetProperty("results")[1].GetProperty("provider").GetString());
    }

    [Fact]
    public async Task Test_ReturnsNotFoundForUnknownAndForeignRules()
    {
        var world = await factory.SeedAiWorldAsync("GovRoutingTestMissing");
        var foreign = await factory.AddRoutingRuleAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await owner.PostAsJsonAsync(Root + "/" + Guid.NewGuid() + "/test", new { });
        using var stranger = await owner.PostAsJsonAsync(Root + "/" + foreign + "/test", new { });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
    }

    private static object LocalBody() => new
    {
        data_sensitivity_class = "confidential",
        primary_provider = "ollama",
        model_name = "llama3.1:8b",
        endpoint_url = "http://localhost:11434",
    };
}

// <copyright file="AiGovernancePlaygroundTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiGovernancePlaygroundTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiGovernanceTestSupport.Root;
    private const string Sample = "Pay CH9300762011623852957 to Sig. Mario Rossi, again CH9300762011623852957";

    public static TheoryData<string, string> AllEndpoints { get; } = new()
    {
        { "POST", "/playground/test-redaction" },
        { "GET", "/options" },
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
    public async Task Options_AreOpenToMembersAndReadersButNotToAUserWhoseAccessWasDenied()
    {
        var world = await factory.SeedAiWorldAsync("GovOptions");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govoptdenied", TenantRoles.Admin, "deny:ai_governance_self");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, world.OwnerEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.GetAtAsync(Root + "/options");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var refused = await denied.GetAtAsync(Root + "/options");
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal("module_access_denied", await refused.ProblemCodeAsync());
    }

    [Fact]
    public async Task Options_ListTheChoicesOfTheModule()
    {
        var world = await factory.SeedAiWorldAsync("GovOptionsList");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await member.GetAtAsync(Root + "/options");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(["public", "internal", "confidential", "restricted_hr_health_legal"], Strings(data, "sensitivity_classes"));
        Assert.Equal(["CH", "EU", "US"], Strings(data, "regions"));
        Assert.Equal(["strict", "balanced", "audit_only"], Strings(data, "redaction_modes"));
        Assert.Contains("ocr", Strings(data, "features"));
        Assert.Contains("accounting", Strings(data, "action_categories"));
        Assert.Contains("IBAN", Strings(data, "pii_entity_types"));
        var providers = data.GetProperty("providers").EnumerateArray().ToList();
        Assert.Equal(6, providers.Count);
        var ollama = providers.Single(p => string.Equals(p.GetProperty("value").GetString(), "ollama", StringComparison.Ordinal));
        Assert.True(ollama.GetProperty("is_local").GetBoolean());
        Assert.Equal("CH", ollama.GetProperty("default_region").GetString());
    }

    [Fact]
    public async Task TestRedaction_IsClosedToMembersAndReaders()
    {
        var world = await factory.SeedAiWorldAsync("GovRedactionModules");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govrdenied", TenantRoles.Admin, "deny:ai_governance");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, deniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = Sample });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            // A read-only accountant is refused before the module rule is read
            var code = string.Equals(email, world.ReaderEmail, StringComparison.Ordinal) ? "read_only_access" : "module_access_denied";
            Assert.Equal(code, await response.ProblemCodeAsync());
        }
    }

    [Fact]
    public async Task TestRedaction_ShowsThePlaceholdersTheCountsAndTheRoute()
    {
        var world = await factory.SeedAiWorldAsync("GovRedaction");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = Sample });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(Sample, data.GetProperty("original").GetString());
        Assert.Equal("Pay [IBAN_1] to Sig. [PER_1], again [IBAN_1]", data.GetProperty("redacted").GetString());
        Assert.Equal("strict", data.GetProperty("redaction_mode").GetString());
        Assert.Equal(3, data.GetProperty("entity_count").GetInt32());
        Assert.Equal(2, data.GetProperty("counts").GetProperty("IBAN").GetInt32());
        var entities = data.GetProperty("entities");
        Assert.Equal(2, entities.GetArrayLength());
        Assert.Equal("[IBAN_1]", entities[0].GetProperty("token").GetString());
        Assert.Equal(2, entities[0].GetProperty("occurrences").GetInt32());
        Assert.True(data.GetProperty("routing").GetProperty("allowed").GetBoolean());
        Assert.Equal("none", data.GetProperty("action_category").GetString());
        Assert.False(data.GetProperty("requires_hitl").GetBoolean());
    }

    [Fact]
    public async Task TestRedaction_IsOpenToAReadOnlyGrantAndPersistsNothingButThePresets()
    {
        var world = await factory.SeedAiWorldAsync("GovRedactionViewer");
        var (_, viewerEmail) = await factory.AddMemberAsync(world.Tenant, "viewer", TenantRoles.Member, "ai_governance.view");
        using var viewer = await factory.CreateBearerClientAsync(viewerEmail);

        using var first = await viewer.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = Sample });
        using var second = await viewer.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = Sample });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(6, await factory.CountRoutingRulesAsync(world.Tenant));
        Assert.Equal(0, await factory.CountActiveOptOutsAsync(world.Tenant));
    }

    [Fact]
    public async Task TestRedaction_AppliesTheRequestedModeClassFeatureAndCategory()
    {
        var world = await factory.SeedAiWorldAsync("GovRedactionOptions");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var balanced = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = "mail a@b.ch about Via Roma 1", redaction_mode = "balanced" });
        using var audit = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = "mail a@b.ch", redaction_mode = "audit_only" });
        using var hr = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = "hello", data_sensitivity_class = "public", feature_code = "copilot", action_category = "hr" });
        using var accounting = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = "hello", feature_code = "accounting_assistant" });

        var balancedData = (await balanced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("balanced", balancedData.GetProperty("redaction_mode").GetString());
        Assert.Contains("[EMAIL_1]", balancedData.GetProperty("redacted").GetString(), StringComparison.Ordinal);
        var auditData = (await audit.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("audit_only", auditData.GetProperty("redaction_mode").GetString());
        Assert.Equal("mail [EMAIL_1]", auditData.GetProperty("redacted").GetString());
        var hrData = (await hr.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("hr", hrData.GetProperty("action_category").GetString());
        Assert.True(hrData.GetProperty("requires_hitl").GetBoolean());
        var accountingData = (await accounting.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("accounting", accountingData.GetProperty("action_category").GetString());
        Assert.True(accountingData.GetProperty("requires_hitl").GetBoolean());
    }

    [Fact]
    public async Task TestRedaction_ReportsARouteThatIsNotAllowedWhenNoRuleCoversTheClass()
    {
        var world = await factory.SeedAiWorldAsync("GovRedactionRoute");
        _ = await factory.AddRoutingRuleAsync(world.Tenant, r => r.IsActive = false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = "hello", data_sensitivity_class = "internal" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var routing = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("routing");
        Assert.False(routing.GetProperty("allowed").GetBoolean());
        Assert.False(string.IsNullOrEmpty(routing.GetProperty("reason").GetString()));
    }

    [Fact]
    public async Task TestRedaction_RejectsInvalidInput()
    {
        var world = await factory.SeedAiWorldAsync("GovRedactionInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { });
        using var tooLong = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = new string('x', 20_001) });
        using var wrong = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = "x", data_sensitivity_class = "secret", feature_code = "nope", redaction_mode = "none", action_category = "legal" });
        using var types = await owner.PostAsJsonAsync(Root + "/playground/test-redaction", new { text = 5, redaction_mode = true });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["text"], await empty.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(["text"], await tooLong.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(["action_category", "data_sensitivity_class", "feature_code", "redaction_mode"], await wrong.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(["redaction_mode", "text"], await types.ErrorFieldsAsync());
    }

    private static string[] Strings(JsonElement data, string name) => [.. data.GetProperty(name).EnumerateArray().Select(e => e.GetString()!)];
}

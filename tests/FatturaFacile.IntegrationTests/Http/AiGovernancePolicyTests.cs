// <copyright file="AiGovernancePolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiGovernancePolicyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiGovernanceTestSupport.Root + "/policy";

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    public async Task EveryEndpoint_RequiresAuthentication(string method)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    public async Task Module_IsClosedToMembersReadersAndDeniedAdministrators(string method)
    {
        var world = await factory.SeedAiWorldAsync("GovPolicyModules");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govpdenied", TenantRoles.Admin, "deny:ai_governance");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, deniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root) { Content = JsonContent.Create(new { }) });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            // A read-only accountant cannot write at all: that rule answers before the module rule
            var readOnly = string.Equals(email, world.ReaderEmail, StringComparison.Ordinal) && !string.Equals(method, "GET", StringComparison.Ordinal);
            Assert.Equal(readOnly ? "read_only_access" : "module_access_denied", await response.ProblemCodeAsync());
        }
    }

    [Fact]
    public async Task AReadOnlyGrantReadsThePolicyButCannotChangeIt()
    {
        var world = await factory.SeedAiWorldAsync("GovPolicyViewer");
        var (_, viewerEmail) = await factory.AddMemberAsync(world.Tenant, "viewer", TenantRoles.Member, "ai_governance.view");
        using var viewer = await factory.CreateBearerClientAsync(viewerEmail);

        using var read = await viewer.GetAtAsync(Root);
        using var write = await viewer.PutAsJsonAsync(Root, new { is_ai_enabled = false });

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheSafeDefaultsOfACompanyThatNeverOpenedTheSettings()
    {
        var world = await factory.SeedAiWorldAsync("GovPolicyShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.GetAtAsync(Root);
        using var second = await owner.GetAtAsync(Root);

        var data = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.True(data.GetProperty("is_ai_enabled").GetBoolean());
        Assert.Equal("strict", data.GetProperty("default_redaction_mode").GetString());
        Assert.Equal(300, data.GetProperty("vault_ttl_seconds").GetInt32());
        Assert.True(data.GetProperty("require_hitl_for_accounting").GetBoolean());
        Assert.True(data.GetProperty("require_hitl_for_tax").GetBoolean());
        Assert.True(data.GetProperty("require_hitl_for_hr").GetBoolean());
        Assert.False(data.GetProperty("zero_data_retention_enforced").GetBoolean());
        string?[] defaults = ["CH", "EU"];
        string?[] defaultsActual = [.. data.GetProperty("allowed_regions").EnumerateArray().Select(r => r.GetString())];
        Assert.Equal(defaults, defaultsActual);
        var rules = data.GetProperty("pii_entity_rules");
        Assert.Equal(13, rules.EnumerateObject().Count());
        Assert.True(rules.GetProperty("IBAN").GetProperty("enabled").GetBoolean());
        Assert.Equal(0, rules.GetProperty("IBAN").GetProperty("patterns").GetArrayLength());
        Assert.Equal(data.GetProperty("id").GetGuid(), (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task Update_ChangesTheFieldsThatAreSentAndKeepsTheOthers()
    {
        var world = await factory.SeedAiWorldAsync("GovPolicyUpdate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PutAsJsonAsync(Root, new
        {
            is_ai_enabled = false,
            default_redaction_mode = "balanced",
            vault_ttl_seconds = 900,
            require_hitl_for_hr = false,
            zero_data_retention_enforced = true,
            allowed_regions = new[] { "CH" },
            // A dictionary keeps the kinds of personal data as written; an anonymous object would be sent in camel case
            pii_entity_rules = new Dictionary<string, object>(StringComparer.Ordinal) { ["IBAN"] = new { enabled = false, patterns = new[] { "/AB\\d{6}/i" } }, ["EMAIL"] = new { enabled = true } },
        });
        using var again = await owner.PutAsJsonAsync(Root, new { vault_ttl_seconds = 60 });
        using var read = await owner.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.False(data.GetProperty("is_ai_enabled").GetBoolean());
        Assert.Equal("balanced", data.GetProperty("default_redaction_mode").GetString());
        Assert.Equal(900, data.GetProperty("vault_ttl_seconds").GetInt32());
        Assert.True(data.GetProperty("require_hitl_for_accounting").GetBoolean());
        Assert.False(data.GetProperty("require_hitl_for_hr").GetBoolean());
        Assert.True(data.GetProperty("zero_data_retention_enforced").GetBoolean());
        string?[] regions = ["CH"];
        string?[] regionsActual = [.. data.GetProperty("allowed_regions").EnumerateArray().Select(r => r.GetString())];
        Assert.Equal(regions, regionsActual);
        Assert.False(data.GetProperty("pii_entity_rules").GetProperty("IBAN").GetProperty("enabled").GetBoolean());
        Assert.Equal("/AB\\d{6}/i", data.GetProperty("pii_entity_rules").GetProperty("IBAN").GetProperty("patterns")[0].GetString());
        Assert.True(data.GetProperty("pii_entity_rules").GetProperty("CF").GetProperty("enabled").GetBoolean());
        var second = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(60, second.GetProperty("vault_ttl_seconds").GetInt32());
        Assert.False(second.GetProperty("is_ai_enabled").GetBoolean());
        Assert.Equal(60, (await read.ReadJsonAsync()).GetProperty("data").GetProperty("vault_ttl_seconds").GetInt32());
    }

    [Fact]
    public async Task Update_KeepsThePoliciesOfTheCompaniesApart()
    {
        var world = await factory.SeedAiWorldAsync("GovPolicyIsolation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var changed = await owner.PutAsJsonAsync(Root, new { default_redaction_mode = "audit_only" });
        using var other = await foreign.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("strict", (await other.ReadJsonAsync()).GetProperty("data").GetProperty("default_redaction_mode").GetString());
    }

    [Fact]
    public async Task Update_RejectsInvalidSettings()
    {
        var world = await factory.SeedAiWorldAsync("GovPolicyInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var wrong = await owner.PutAsJsonAsync(Root, new
        {
            default_redaction_mode = "loose",
            vault_ttl_seconds = 5,
            allowed_regions = new[] { "MARS" },
            pii_entity_rules = new Dictionary<string, object>(StringComparer.Ordinal) { ["NOPE"] = new { enabled = true }, ["CF"] = new { patterns = new[] { "/(/" } }, ["EMAIL"] = "x" },
        });
        using var types = await owner.PutAsJsonAsync(Root, new { is_ai_enabled = "maybe", vault_ttl_seconds = "long", allowed_regions = "CH" });
        using var empty = await owner.PutAsJsonAsync(Root, new { allowed_regions = Array.Empty<string>() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(
            ["allowed_regions.0", "default_redaction_mode", "pii_entity_rules.CF.patterns.0", "pii_entity_rules.EMAIL", "pii_entity_rules.NOPE", "vault_ttl_seconds"],
            await wrong.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(["allowed_regions", "is_ai_enabled", "vault_ttl_seconds"], await types.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["allowed_regions"], await empty.ErrorFieldsAsync());
    }

    [Fact]
    public async Task Update_HonoursAnIdempotencyKey()
    {
        var world = await factory.SeedAiWorldAsync("GovPolicyIdempotency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.SendWithKeyAsync(HttpMethod.Put, Root, new { vault_ttl_seconds = 120 }, "gov-policy-1");
        using var second = await owner.SendWithKeyAsync(HttpMethod.Put, Root, new { vault_ttl_seconds = 120 }, "gov-policy-1");

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (first.StatusCode, second.StatusCode));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid(), (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
    }
}

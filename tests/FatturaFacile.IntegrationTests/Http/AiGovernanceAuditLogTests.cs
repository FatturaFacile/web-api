// <copyright file="AiGovernanceAuditLogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiGovernanceAuditLogTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiGovernanceTestSupport.Root;

    public static TheoryData<string, string> AllEndpoints { get; } = new()
    {
        { "GET", "/audit-logs" },
        { "GET", "/audit-logs/export" },
        { "GET", "/audit-logs/verify" },
        { "GET", "/audit-logs/00000000-0000-0000-0000-000000000001" },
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
        var world = await factory.SeedAiWorldAsync("GovLogModules");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govdenied", TenantRoles.Admin, "deny:ai_governance");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, world.SalesEmail, deniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path));
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("module_access_denied", await response.ProblemCodeAsync());
        }
    }

    [Fact]
    public async Task AMemberGrantedTheGovernancePermissionReadsTheRegister()
    {
        var world = await factory.SeedAiWorldAsync("GovLogGrant");
        var (_, dpoEmail) = await factory.AddMemberAsync(world.Tenant, "dpo", TenantRoles.Member, "ai_governance.view");
        _ = await factory.AddAuditLogAsync(world.Tenant);
        using var dpo = await factory.CreateBearerClientAsync(dpoEmail);

        using var response = await dpo.GetAtAsync(Root + "/audit-logs");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, (await response.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Index_PagesTheRegisterNewestFirstAndShowsOnlyTheOwnCompany()
    {
        var world = await factory.SeedAiWorldAsync("GovLogIndex");
        for (var index = 0; index < 3; index++)
        {
            _ = await factory.AddAuditLogAsync(world.Tenant);
        }

        _ = await factory.AddAuditLogAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/audit-logs?per_page=2");
        using var second = await owner.GetAtAsync(Root + "/audit-logs?per_page=2&page=2");

        var body = await response.ReadJsonAsync();
        Assert.Equal(3, body.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, body.GetProperty("meta").GetProperty("per_page").GetInt32());
        int[] firstPage = [3, 2];
        int[] firstPageActual = [.. body.GetProperty("data").EnumerateArray().Select(l => l.GetProperty("chain_sequence").GetInt32())];
        Assert.Equal(firstPage, firstPageActual);
        var secondBody = await second.ReadJsonAsync();
        int[] secondPage = [1];
        int[] secondPageActual = [.. secondBody.GetProperty("data").EnumerateArray().Select(l => l.GetProperty("chain_sequence").GetInt32())];
        Assert.Equal(secondPage, secondPageActual);
    }

    [Fact]
    public async Task Index_FiltersTheRegister()
    {
        var world = await factory.SeedAiWorldAsync("GovLogFilter");
        var user = Guid.CreateVersion7();
        _ = await factory.AddAuditLogAsync(world.Tenant, e => e with { Status = AuditStatuses.BlockedBudget, FeatureCode = FeatureCodes.Ocr, UserId = user, RequiresHitl = true, HitlStatus = HitlStatuses.Pending, DataSensitivityClass = DataSensitivityClasses.Confidential, ProviderUsed = "openai", CorrelationId = "needle-42" }, at: new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc));
        _ = await factory.AddAuditLogAsync(world.Tenant, at: new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.DeclareUserAsync(owner, world.OwnerEmail);

        foreach (var query in new[] { "status=blocked_budget", "feature_code=ocr", $"user_id={user}", "requires_hitl=true", "hitl_status=pending", "data_sensitivity_class=confidential", "provider_used=openai", "q=needle", "from=2026-01-01&to=2026-01-31" })
        {
            using var response = await owner.GetAtAsync(Root + "/audit-logs?" + query);
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(1, data.GetArrayLength());
            Assert.Equal("needle-42", data[0].GetProperty("correlation_id").GetString());
        }

        using var none = await owner.GetAtAsync(Root + "/audit-logs?to=2025-12-31");
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Index_RejectsFiltersItCannotRead()
    {
        var world = await factory.SeedAiWorldAsync("GovLogBadFilter");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.DeclareUserAsync(owner, world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/audit-logs?user_id=junk&requires_hitl=maybe&from=nope");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["from", "requires_hitl", "user_id"], await response.ErrorFieldsAsync());
    }

    [Fact]
    public async Task Show_ReturnsTheRecordWithItsRedactedPreviewsAndHashes()
    {
        var world = await factory.SeedAiWorldAsync("GovLogShow");
        var id = await factory.AddAuditLogAsync(world.Tenant, e => e with { PromptPreview = "Pay [IBAN_1]", PiiCounts = new Dictionary<string, int>(StringComparer.Ordinal) { ["IBAN"] = 2 } });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/audit-logs/" + id);

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, data.GetProperty("id").GetGuid());
        Assert.Equal(1, data.GetProperty("chain_sequence").GetInt32());
        Assert.Equal(AuditHashChain.Genesis, data.GetProperty("previous_hash").GetString());
        Assert.Equal(64, data.GetProperty("payload_hash").GetString()!.Length);
        Assert.Equal("Pay [IBAN_1]", data.GetProperty("prompt_sanitized_preview").GetString());
        Assert.Equal(2, data.GetProperty("pii_entities_detected_count").GetInt32());
        Assert.Equal(2, data.GetProperty("pii_entity_types_summary").GetProperty("IBAN").GetInt32());
        Assert.Equal("completed", data.GetProperty("status").GetString());
        Assert.Equal("not_required", data.GetProperty("hitl_status").GetString());
        Assert.True(data.GetProperty("content_intact").GetBoolean());
        Assert.True(data.GetProperty("is_sovereign_route").GetBoolean());
    }

    [Fact]
    public async Task Show_FailsWith404ForAnUnknownRecordAndForOneOfAnotherCompany()
    {
        var world = await factory.SeedAiWorldAsync("GovLogShow404");
        var foreign = await factory.AddAuditLogAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await owner.GetAtAsync(Root + "/audit-logs/" + Guid.NewGuid());
        using var other = await owner.GetAtAsync(Root + "/audit-logs/" + foreign);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task Verify_ConfirmsTheChainAndFindsATamperedRecord()
    {
        var world = await factory.SeedAiWorldAsync("GovLogVerify");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var empty = await owner.GetAtAsync(Root + "/audit-logs/verify");
        _ = await factory.AddAuditLogAsync(world.Tenant);
        var second = await factory.AddAuditLogAsync(world.Tenant);
        _ = await factory.AddAuditLogAsync(world.Foreign);
        using var intact = await owner.GetAtAsync(Root + "/audit-logs/verify");

        await factory.TamperAsync(second);
        using var broken = await owner.GetAtAsync(Root + "/audit-logs/verify");
        using var detail = await owner.GetAtAsync(Root + "/audit-logs/" + second);

        var emptyData = (await empty.ReadJsonAsync()).GetProperty("data");
        Assert.True(emptyData.GetProperty("valid").GetBoolean());
        Assert.Equal(0, emptyData.GetProperty("checked").GetInt32());
        var intactData = (await intact.ReadJsonAsync()).GetProperty("data");
        Assert.True(intactData.GetProperty("valid").GetBoolean());
        Assert.Equal(2, intactData.GetProperty("checked").GetInt32());
        Assert.Equal(JsonValueKind.Null, intactData.GetProperty("broken_at").ValueKind);
        var brokenData = (await broken.ReadJsonAsync()).GetProperty("data");
        Assert.False(brokenData.GetProperty("valid").GetBoolean());
        Assert.Equal(2, brokenData.GetProperty("broken_at").GetInt32());
        Assert.False((await detail.ReadJsonAsync()).GetProperty("data").GetProperty("content_intact").GetBoolean());
    }

    [Fact]
    public async Task Export_DownloadsTheRegisterAsACsvFileByDefault()
    {
        var world = await factory.SeedAiWorldAsync("GovLogCsv");
        _ = await factory.AddAuditLogAsync(world.Tenant, e => e with { CorrelationId = "=HYPERLINK(\"x\")" });
        _ = await factory.AddAuditLogAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/audit-logs/export");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/csv", response.Content.Headers.ContentType!.MediaType);
        Assert.StartsWith("ai-audit-register-", response.Content.Headers.ContentDisposition!.FileName!.Trim('"'), StringComparison.Ordinal);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString(), StringComparison.Ordinal);
        var lines = (await response.Content.ReadAsStringAsync()).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.StartsWith("chain_sequence,created_at,correlation_id,", lines[0], StringComparison.Ordinal);
        Assert.Contains("\"'=HYPERLINK(\"\"x\"\")\"", lines[1], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_ReturnsTheJsonRowsWithTheChainAndHonoursTheFilters()
    {
        var world = await factory.SeedAiWorldAsync("GovLogJson");
        _ = await factory.AddAuditLogAsync(world.Tenant);
        _ = await factory.AddAuditLogAsync(world.Tenant, e => e with { Status = AuditStatuses.Error });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.DeclareUserAsync(owner, world.OwnerEmail);

        using var all = await owner.GetAtAsync(Root + "/audit-logs/export?format=json");
        using var errors = await owner.GetAtAsync(Root + "/audit-logs/export?format=json&status=error");
        using var invalid = await owner.GetAtAsync(Root + "/audit-logs/export?user_id=junk");

        var data = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.True(data.GetProperty("chain").GetProperty("valid").GetBoolean());
        Assert.Equal(2, data.GetProperty("rows").GetArrayLength());
        Assert.Equal("1", data.GetProperty("rows")[0].GetProperty("chain_sequence").GetString());
        var filtered = (await errors.ReadJsonAsync()).GetProperty("data").GetProperty("rows");
        Assert.Equal(1, filtered.GetArrayLength());
        Assert.Equal("error", filtered[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }
}

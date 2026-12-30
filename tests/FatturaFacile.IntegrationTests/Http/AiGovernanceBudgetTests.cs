// <copyright file="AiGovernanceBudgetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiGovernanceBudgetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiGovernanceTestSupport.Root;

    public static TheoryData<string, string> AllEndpoints { get; } = new()
    {
        { "GET", "/budgets" },
        { "POST", "/budgets" },
        { "PUT", "/budgets/00000000-0000-0000-0000-000000000001" },
        { "DELETE", "/budgets/00000000-0000-0000-0000-000000000001" },
        { "GET", "/finops/summary" },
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
        var world = await factory.SeedAiWorldAsync("GovBudgetModules");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govbdenied", TenantRoles.Admin, "deny:ai_governance");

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
    public async Task AReadOnlyGrantReadsButNeverWrites()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetReadGrant");
        var (_, dpoEmail) = await factory.AddMemberAsync(world.Tenant, "dpo", TenantRoles.Member, "ai_governance.view");
        using var dpo = await factory.CreateBearerClientAsync(dpoEmail);

        using var read = await dpo.GetAtAsync(Root + "/budgets");
        using var summary = await dpo.GetAtAsync(Root + "/finops/summary");
        using var write = await dpo.PostAsJsonAsync(Root + "/budgets", new { currency = "CHF", monthly_token_limit = 10 });

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheBudgetsOfTheCompanyWithTheirConsumption()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetIndex");
        var id = await factory.AddBudgetAsync(world.Tenant, b =>
        {
            b.MonthlyTokenLimit = 2000;
            b.MonthlyCostLimit = 10m;
            b.AlertThresholdPercent = 40;
        });
        _ = await factory.AddBudgetAsync(world.Foreign);
        await factory.AddLedgerRowAsync(world.Tenant);
        await factory.AddLedgerRowAsync(world.Tenant, e => e with { At = new DateTime(2025, 1, 5, 0, 0, 0, DateTimeKind.Utc), InputTokens = 50, OutputTokens = 0 });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var current = await owner.GetAtAsync(Root + "/budgets");
        using var january = await owner.GetAtAsync(Root + "/budgets?period=2025-01");
        using var junk = await owner.GetAtAsync(Root + "/budgets?period=junk");

        var data = (await current.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, data.GetArrayLength());
        var budget = data[0];
        Assert.Equal(id, budget.GetProperty("id").GetGuid());
        Assert.Equal("tenant", budget.GetProperty("level").GetString());
        Assert.Equal("monthly", budget.GetProperty("period_type").GetString());
        Assert.Equal(2000, budget.GetProperty("monthly_token_limit").GetInt64());
        Assert.Equal(40, budget.GetProperty("alert_threshold_percent").GetInt32());
        var usage = budget.GetProperty("usage");
        Assert.Equal(1000, usage.GetProperty("tokens").GetInt64());
        Assert.Equal(50m, usage.GetProperty("token_percent").GetDecimal());
        // 1000 tokens at 1 CHF per thousand against a limit of 10 CHF
        Assert.Equal(10m, usage.GetProperty("cost_percent").GetDecimal());
        Assert.Equal("warning", usage.GetProperty("state").GetString());
        Assert.Equal(50, (await january.ReadJsonAsync()).GetProperty("data")[0].GetProperty("usage").GetProperty("tokens").GetInt64());
        Assert.Equal(1000, (await junk.ReadJsonAsync()).GetProperty("data")[0].GetProperty("usage").GetProperty("tokens").GetInt64());
    }

    [Fact]
    public async Task Store_CreatesABudgetForTheWholeCompany()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetStore");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root + "/budgets", new { currency = "EUR", monthly_token_limit = 5_000_000, monthly_cost_limit = 120.5, hard_cap_enabled = false, alert_threshold_percent = 90 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("tenant", data.GetProperty("level").GetString());
        Assert.Equal("all", data.GetProperty("feature_code").GetString());
        Assert.Equal("EUR", data.GetProperty("currency").GetString());
        Assert.Equal(5_000_000, data.GetProperty("monthly_token_limit").GetInt64());
        Assert.Equal(120.5m, data.GetProperty("monthly_cost_limit").GetDecimal());
        Assert.False(data.GetProperty("hard_cap_enabled").GetBoolean());
        Assert.Equal(90, data.GetProperty("alert_threshold_percent").GetInt32());
        Assert.Equal(0, data.GetProperty("usage").GetProperty("tokens").GetInt64());
        Assert.Equal("ok", data.GetProperty("usage").GetProperty("state").GetString());
    }

    [Fact]
    public async Task Store_CreatesBudgetsOfAUserADepartmentAndAFeature()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetScopes");
        var (memberId, _) = await factory.AddMemberAsync(world.Tenant, "scoped", TenantRoles.Member);
        var department = Guid.NewGuid();
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var user = await owner.PostAsJsonAsync(Root + "/budgets", new { currency = "CHF", user_id = memberId, monthly_token_limit = 100 });
        using var dept = await owner.PostAsJsonAsync(Root + "/budgets", new { currency = "CHF", department_id = department, monthly_cost_limit = 5 });
        using var feature = await owner.PostAsJsonAsync(Root + "/budgets", new { currency = "CHF", feature_code = "ocr", monthly_token_limit = 100 });

        Assert.Equal("user", (await user.ReadJsonAsync()).GetProperty("data").GetProperty("level").GetString());
        Assert.Equal("department", (await dept.ReadJsonAsync()).GetProperty("data").GetProperty("level").GetString());
        Assert.Equal("feature", (await feature.ReadJsonAsync()).GetProperty("data").GetProperty("level").GetString());
    }

    [Fact]
    public async Task Store_RejectsInvalidBudgets()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetInvalid");
        var (foreignMember, _) = await factory.AddMemberAsync(world.Foreign, "foreignmember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root + "/budgets", new { });
        using var wrong = await owner.PostAsJsonAsync(Root + "/budgets", new { currency = "USD", feature_code = "nope", monthly_token_limit = 1.5, monthly_cost_limit = -1, alert_threshold_percent = 101, hard_cap_enabled = "x" });
        using var types = await owner.PostAsJsonAsync(Root + "/budgets", new { currency = "CHF", monthly_token_limit = "many", user_id = "not-a-uuid" });
        using var stranger = await owner.PostAsJsonAsync(Root + "/budgets", new { currency = "CHF", monthly_token_limit = 10, user_id = foreignMember });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["currency", "monthly_token_limit"], await empty.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Contains("alert_threshold_percent", await wrong.ErrorFieldsAsync());
        Assert.Contains("currency", await wrong.ErrorFieldsAsync());
        Assert.Contains("feature_code", await wrong.ErrorFieldsAsync());
        Assert.Contains("monthly_cost_limit", await wrong.ErrorFieldsAsync());
        Assert.Contains("hard_cap_enabled", await wrong.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(["monthly_token_limit", "user_id"], await types.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(["user_id"], await stranger.ErrorFieldsAsync());
    }

    [Fact]
    public async Task Store_HonoursAnIdempotencyKey()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetIdempotency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { currency = "CHF", monthly_token_limit = 10 };

        using var first = await owner.SendWithKeyAsync(HttpMethod.Post, Root + "/budgets", body, "gov-budget-1");
        using var second = await owner.SendWithKeyAsync(HttpMethod.Post, Root + "/budgets", body, "gov-budget-1");
        using var list = await owner.GetAtAsync(Root + "/budgets");

        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (first.StatusCode, second.StatusCode));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid(), (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatAreSentAndClearsTheOnesSetToNull()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetUpdate");
        var id = await factory.AddBudgetAsync(world.Tenant, b =>
        {
            b.MonthlyTokenLimit = 100;
            b.MonthlyCostLimit = 9m;
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var partial = await owner.PutAsJsonAsync(Root + "/budgets/" + id, new { alert_threshold_percent = 55, feature_code = "rag" });
        using var cleared = await owner.PutAsJsonAsync(Root + "/budgets/" + id, new { monthly_cost_limit = (decimal?)null, hard_cap_enabled = false });

        var first = (await partial.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, partial.StatusCode);
        Assert.Equal(55, first.GetProperty("alert_threshold_percent").GetInt32());
        Assert.Equal("feature", first.GetProperty("level").GetString());
        Assert.Equal(100, first.GetProperty("monthly_token_limit").GetInt64());
        Assert.Equal(9m, first.GetProperty("monthly_cost_limit").GetDecimal());
        var second = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, second.GetProperty("monthly_cost_limit").ValueKind);
        Assert.False(second.GetProperty("hard_cap_enabled").GetBoolean());
        Assert.Equal(55, second.GetProperty("alert_threshold_percent").GetInt32());
    }

    [Fact]
    public async Task Update_FailsWith404ForAnUnknownBudgetAndForOneOfAnotherCompany()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetUpdate404");
        var foreign = await factory.AddBudgetAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await owner.PutAsJsonAsync(Root + "/budgets/" + Guid.NewGuid(), new { alert_threshold_percent = 5 });
        using var other = await owner.PutAsJsonAsync(Root + "/budgets/" + foreign, new { alert_threshold_percent = 5 });
        using var invalid = await owner.PutAsJsonAsync(Root + "/budgets/" + foreign, new { alert_threshold_percent = 500 });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Destroy_RemovesABudgetOnce()
    {
        var world = await factory.SeedAiWorldAsync("GovBudgetDestroy");
        var id = await factory.AddBudgetAsync(world.Tenant);
        var foreign = await factory.AddBudgetAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var removed = await owner.DeleteAtAsync(Root + "/budgets/" + id);
        using var again = await owner.DeleteAtAsync(Root + "/budgets/" + id);
        using var other = await owner.DeleteAtAsync(Root + "/budgets/" + foreign);
        using var list = await owner.GetAtAsync(Root + "/budgets");

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        var body = await removed.ReadJsonAsync();
        Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Summary_ReportsTheConsumptionTheTrafficAndTheBudgetsOfThePeriod()
    {
        var world = await factory.SeedAiWorldAsync("GovFinOps");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (memberId, _) = await factory.AddMemberAsync(world.Tenant, "spender", TenantRoles.Member);
        await factory.AddLedgerRowAsync(world.Tenant, e => e with { UserId = memberId, FeatureCode = FeatureCodes.Ocr });
        await factory.AddLedgerRowAsync(world.Tenant, e => e with { ModelName = "gpt-4o", Currency = "EUR", InputTokens = 100, OutputTokens = 100 });
        await factory.AddLedgerRowAsync(world.Foreign);
        _ = await factory.AddAuditLogAsync(world.Tenant, e => e with { PiiCounts = new Dictionary<string, int>(StringComparer.Ordinal) { ["EMAIL"] = 4 } });
        _ = await factory.AddAuditLogAsync(world.Tenant, e => e with { IsSovereignRoute = false, ProviderUsed = "openai" });
        _ = await factory.AddAuditLogAsync(world.Tenant, e => e with { ProviderUsed = null, Status = AuditStatuses.BlockedBudget });
        _ = await factory.AddAuditLogAsync(world.Tenant, e => e with { RequiresHitl = true, HitlStatus = HitlStatuses.Pending, ProviderUsed = null });
        _ = await factory.AddAuditLogAsync(world.Foreign, e => e with { RequiresHitl = true, HitlStatus = HitlStatuses.Pending });
        _ = await factory.AddBudgetAsync(world.Tenant, b => b.MonthlyTokenLimit = 4000);

        using var response = await owner.GetAtAsync(Root + "/finops/summary");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(DateTime.UtcNow.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture), data.GetProperty("billing_period").GetString());
        Assert.Contains(data.GetProperty("currency").GetString(), new[] { "CHF", "EUR" });
        var totals = data.GetProperty("totals");
        Assert.Equal(2, totals.GetProperty("requests").GetInt32());
        Assert.Equal(1200, totals.GetProperty("tokens").GetInt64());
        Assert.Equal(700, totals.GetProperty("input_tokens").GetInt64());
        Assert.Equal(4, data.GetProperty("pii_entities_redacted").GetInt32());
        var traffic = data.GetProperty("traffic");
        Assert.Equal(2, traffic.GetProperty("routed_requests").GetInt32());
        Assert.Equal(1, traffic.GetProperty("sovereign_requests").GetInt32());
        Assert.Equal(50m, traffic.GetProperty("sovereign_percent").GetDecimal());
        Assert.Equal(1, data.GetProperty("blocked_requests").GetInt32());
        Assert.Equal(1, data.GetProperty("pending_hitl").GetInt32());
        Assert.Equal(2, data.GetProperty("by_feature").GetArrayLength());
        Assert.Equal(2, data.GetProperty("by_model").GetArrayLength());
        Assert.Equal(2, data.GetProperty("by_user").GetArrayLength());
        Assert.Equal(1, data.GetProperty("by_department").GetArrayLength());
        Assert.Equal(1, data.GetProperty("budgets").GetArrayLength());
        Assert.Equal(1200, data.GetProperty("budgets")[0].GetProperty("usage").GetProperty("tokens").GetInt64());
    }

    [Fact]
    public async Task Summary_ForAnotherPeriodIsEmptyAndFullySovereign()
    {
        var world = await factory.SeedAiWorldAsync("GovFinOpsEmpty");
        await factory.AddLedgerRowAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(Root + "/finops/summary?period=2020-02");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2020-02", data.GetProperty("billing_period").GetString());
        Assert.Equal(0, data.GetProperty("totals").GetProperty("requests").GetInt32());
        Assert.Equal(100m, data.GetProperty("traffic").GetProperty("sovereign_percent").GetDecimal());
        Assert.Equal(0m, data.GetProperty("traffic").GetProperty("cloud_percent").GetDecimal());
        Assert.Equal(0, data.GetProperty("by_feature").GetArrayLength());
    }
}

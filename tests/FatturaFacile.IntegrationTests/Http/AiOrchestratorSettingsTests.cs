// <copyright file="AiOrchestratorSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiOrchestratorSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiOrchestratorTestSupport.Root;

    [Fact]
    public async Task Residency_CreatesTheMissingPoliciesInactiveAndLocal()
    {
        var world = await factory.SeedAiWorldAsync("OrchResidency");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "StrictLocalOnPremiseOnly" });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5, data.GetArrayLength());
        Assert.Equal("ChatCopilot", data[0].GetProperty("task_capability").GetString());
        foreach (var policy in data.EnumerateArray())
        {
            Assert.Equal("StrictLocalOnPremiseOnly", policy.GetProperty("data_residency_mode").GetString());
            Assert.Equal("LocalOllama", policy.GetProperty("primary_provider").GetString());
            Assert.False(policy.GetProperty("is_active").GetBoolean());
        }

        Assert.Equal("nomic-embed-text", data[2].GetProperty("model_identifier").GetString());
    }

    [Fact]
    public async Task Residency_IsRefusedWhileACapabilityUsesAProviderTheModeDoesNotAllow()
    {
        var world = await factory.SeedAiWorldAsync("OrchResidencyConflict");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var cloud = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "k-1234", data_residency_mode = "CloudAllowed" });
        using var withFallback = await owner.PutAsJsonAsync(Root + "/routing-policies/AnomalyClassification", new { primary_provider = "LocalOllama", model_identifier = "m", fallback_provider = "OpenAi", fallback_api_key = "k-1234", data_residency_mode = "CloudAllowed" });

        using var strict = await owner.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "StrictLocalOnPremiseOnly" });
        using var regional = await owner.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "EuChRegionOnly" });

        Assert.Equal(HttpStatusCode.OK, cloud.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withFallback.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strict.StatusCode);
        Assert.Equal("ai_orch_residency_conflicts", await strict.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, regional.StatusCode);
    }

    [Fact]
    public async Task Residency_NewPoliciesInheritTheModeOfTheirSiblings()
    {
        var world = await factory.SeedAiWorldAsync("OrchResidencyInherit");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var mode = await owner.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "EuChRegionOnly" });

        using var created = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalVllm", model_identifier = "m", data_residency_mode = "EuChRegionOnly" });

        Assert.Equal(HttpStatusCode.OK, mode.StatusCode);
        Assert.Equal("EuChRegionOnly", (await created.ReadJsonAsync()).GetProperty("data").GetProperty("data_residency_mode").GetString());
    }

    [Fact]
    public async Task Residency_ValidatesTheMode()
    {
        var world = await factory.SeedAiWorldAsync("OrchResidencyBad");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await owner.PutAsJsonAsync(Root + "/residency", new { });
        using var unknown = await owner.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "Nowhere" });
        using var wrongType = await owner.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = new { a = 1 } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task BudgetCap_IsWrittenOnEveryPolicyAndInheritedByNewOnes()
    {
        var world = await factory.SeedAiWorldAsync("OrchBudget");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 120.456, budget_currency = "EUR", degrade_to_local_on_budget_exceeded = false });
        using var created = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "LocalOllama", model_identifier = "m", data_residency_mode = "CloudAllowed" });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5, data.GetArrayLength());
        foreach (var policy in data.EnumerateArray())
        {
            Assert.Equal("120.46", policy.GetProperty("monthly_token_budget_cap_amount").GetString());
            Assert.Equal("EUR", policy.GetProperty("budget_currency").GetString());
            Assert.False(policy.GetProperty("degrade_to_local_on_budget_exceeded").GetBoolean());
        }

        var inherited = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("120.46", inherited.GetProperty("monthly_token_budget_cap_amount").GetString());
        Assert.Equal("EUR", inherited.GetProperty("budget_currency").GetString());
    }

    [Fact]
    public async Task BudgetCap_CanBeRemovedAndDefaultsToDegrading()
    {
        var world = await factory.SeedAiWorldAsync("OrchBudgetRemove");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var set = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 50, budget_currency = "USD" });

        using var removed = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = (decimal?)null, budget_currency = "CHF" });

        Assert.Equal(HttpStatusCode.OK, set.StatusCode);
        Assert.True((await set.ReadJsonAsync()).GetProperty("data")[0].GetProperty("degrade_to_local_on_budget_exceeded").GetBoolean());
        var policy = (await removed.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(JsonValueKind.Null, policy.GetProperty("monthly_token_budget_cap_amount").ValueKind);
        Assert.Equal("CHF", policy.GetProperty("budget_currency").GetString());
    }

    [Fact]
    public async Task BudgetCap_ValidatesTheBody()
    {
        var world = await factory.SeedAiWorldAsync("OrchBudgetBad");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await owner.PutAsJsonAsync(Root + "/budget-cap", new { budget_currency = "CHF" });
        using var zero = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 0, budget_currency = "CHF" });
        using var huge = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 1_000_000_000, budget_currency = "CHF" });
        using var text = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = "lots", budget_currency = "CHF" });
        using var currency = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 10, budget_currency = "GBP" });
        using var noCurrency = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 10 });
        using var degrade = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 10, budget_currency = "CHF", degrade_to_local_on_budget_exceeded = "maybe" });
        using var tiny = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 0.001, budget_currency = "CHF" });

        foreach (var response in new[] { missing, zero, huge, text, currency, noCurrency, degrade, tiny })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    [Fact]
    public async Task Settings_AreIsolatedBetweenCompanies()
    {
        var world = await factory.SeedAiWorldAsync("OrchSettingsIsolation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        using var mine = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 99, budget_currency = "EUR" });

        using var theirs = await foreign.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "StrictLocalOnPremiseOnly" });

        Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        var policy = (await theirs.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(JsonValueKind.Null, policy.GetProperty("monthly_token_budget_cap_amount").ValueKind);
        Assert.Equal("CHF", policy.GetProperty("budget_currency").GetString());
    }

    [Fact]
    public async Task TestConnectivity_ReportsAHostedProviderWithoutAKeyWithoutCallingIt()
    {
        var world = await factory.SeedAiWorldAsync("OrchConnectivityKey");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", provider = "OpenAi" });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.False(data.GetProperty("ok").GetBoolean());
        Assert.Equal("api_key_required", data.GetProperty("error_code").GetString());
        Assert.Equal("OpenAi", data.GetProperty("provider").GetString());
        Assert.Equal("llama3.3:70b", data.GetProperty("model").GetString());
    }

    [Fact]
    public async Task TestConnectivity_UsesTheStoredSettingsAndTheDefaultProbe()
    {
        var world = await factory.SeedAiWorldAsync("OrchConnectivityStored");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await owner.PutAsJsonAsync(Root + "/routing-policies/ChatCopilot", new { primary_provider = "OpenAi", model_identifier = "gpt-4o", api_key = "k-1234", fallback_provider = "LocalOllama", fallback_model_identifier = "mistral-nemo", data_residency_mode = "CloudAllowed" });

        using var primary = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot" });
        using var fallback = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", target = "fallback" });
        using var edited = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", provider = "GoogleGemini", model = "gemini-2.5-pro", api_key = "other-key", endpoint_base_url = "https://eu.gemini.example/" });
        using var otherProvider = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", provider = "AnthropicClaude" });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var first = (await primary.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("probe_unavailable", first.GetProperty("error_code").GetString());
        Assert.False(first.GetProperty("ok").GetBoolean());
        Assert.False(first.GetProperty("reachable").GetBoolean());
        Assert.Equal("gpt-4o", first.GetProperty("model").GetString());
        var second = (await fallback.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("LocalOllama", second.GetProperty("provider").GetString());
        Assert.Equal("mistral-nemo", second.GetProperty("model").GetString());
        Assert.Equal("probe_unavailable", (await edited.ReadJsonAsync()).GetProperty("data").GetProperty("error_code").GetString());
        Assert.Equal("api_key_required", (await otherProvider.ReadJsonAsync()).GetProperty("data").GetProperty("error_code").GetString());
    }

    [Fact]
    public async Task TestConnectivity_AppliesTheResidencyModeTheEndpointRulesAndTheMissingPolicy()
    {
        var world = await factory.SeedAiWorldAsync("OrchConnectivityRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var noPolicy = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", target = "fallback" });
        using var mode = await owner.PutAsJsonAsync(Root + "/residency", new { data_residency_mode = "StrictLocalOnPremiseOnly" });

        using var blocked = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", provider = "OpenAi", api_key = "k-1234" });
        using var unsafeEndpoint = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "ChatCopilot", provider = "LocalOllama", endpoint_base_url = "http://169.254.169.254/" });
        using var local = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "TextEmbeddingsRag", provider = "LocalVllm" });

        Assert.Equal(HttpStatusCode.NotFound, noPolicy.StatusCode);
        Assert.Equal("ai_orch_routing_policy_missing", await noPolicy.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, mode.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal("ai_orch_residency_blocked", await blocked.ProblemCodeAsync());
        Assert.Equal("ai_orch_endpoint_invalid", await unsafeEndpoint.ProblemCodeAsync());
        Assert.Equal("nomic-embed-text", (await local.ReadJsonAsync()).GetProperty("data").GetProperty("model").GetString());
    }

    [Fact]
    public async Task TestConnectivity_ValidatesTheBody()
    {
        var world = await factory.SeedAiWorldAsync("OrchConnectivityBad");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { });
        using var unknown = await owner.PostAsJsonAsync(Root + "/routing-policies/test-connectivity", new { task_capability = "Nope", target = "side", provider = "Nope", model = new string('m', 161), endpoint_base_url = new string('e', 501), api_key = new string('k', 501) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    [Fact]
    public async Task Consumption_FoldsTheCallsIntoTotalsBudgetBreakdownsAndTrend()
    {
        var world = await factory.SeedAiWorldAsync("OrchConsumption");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var budget = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 10, budget_currency = "CHF" });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 2m });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Provider = "LocalOllama", Cost = 0m, Status = "DegradedLocal", CacheHit = true });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 2.5m, Currency = "USD" });
        await factory.AddInvocationAsync(world.Foreign, new InvocationSeed { Cost = 99m });

        using var response = await owner.GetAtAsync(Root + "/telemetry/consumption");

        Assert.Equal(HttpStatusCode.OK, budget.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var totals = data.GetProperty("totals");
        Assert.Equal(3, totals.GetProperty("invocations").GetInt32());
        Assert.Equal(3000, totals.GetProperty("input_tokens").GetInt64());
        Assert.Equal(4500, totals.GetProperty("total_tokens").GetInt64());
        Assert.Equal("4.200000", totals.GetProperty("estimated_cost").GetString());
        Assert.Equal(200, totals.GetProperty("average_latency_ms").GetInt32());
        Assert.Equal(6, totals.GetProperty("pii_redacted_count").GetInt32());
        Assert.Equal(1, totals.GetProperty("cache_hits").GetInt32());
        Assert.Equal(33.33m, totals.GetProperty("cache_hit_rate").GetDecimal());
        var limits = data.GetProperty("budget");
        Assert.Equal("10.00", limits.GetProperty("monthly_cap").GetString());
        Assert.Equal(42m, limits.GetProperty("utilization_percent").GetDecimal());
        Assert.False(limits.GetProperty("exceeded").GetBoolean());
        Assert.Equal(1, data.GetProperty("by_capability").GetArrayLength());
        Assert.Equal(2, data.GetProperty("by_provider").GetArrayLength());
        Assert.Equal("OpenAi", data.GetProperty("by_provider")[0].GetProperty("key").GetString());
        Assert.Equal(2, data.GetProperty("by_status").GetArrayLength());
        Assert.Equal(1, data.GetProperty("by_model").GetArrayLength());
        Assert.Equal(1, data.GetProperty("daily").GetArrayLength());
        Assert.Equal(3, data.GetProperty("daily")[0].GetProperty("invocations").GetInt32());
    }

    [Fact]
    public async Task Consumption_FlagsAnExceededBudgetAndWorksWithoutAnyPolicy()
    {
        var world = await factory.SeedAiWorldAsync("OrchConsumptionExceeded");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var bare = await owner.GetAtAsync(Root + "/telemetry/consumption");
        using var budget = await owner.PutAsJsonAsync(Root + "/budget-cap", new { monthly_token_budget_cap_amount = 1, budget_currency = "CHF" });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { Cost = 1.5m });

        using var response = await owner.GetAtAsync(Root + "/telemetry/consumption");

        var empty = (await bare.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, empty.GetProperty("totals").GetProperty("invocations").GetInt32());
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("budget").GetProperty("monthly_cap").ValueKind);
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("budget").GetProperty("utilization_percent").ValueKind);
        Assert.Equal("CloudAllowed", empty.GetProperty("budget").GetProperty("data_residency_mode").GetString());
        Assert.Equal(HttpStatusCode.OK, budget.StatusCode);
        Assert.True((await response.ReadJsonAsync()).GetProperty("data").GetProperty("budget").GetProperty("exceeded").GetBoolean());
    }

    [Fact]
    public async Task Consumption_HonoursThePeriodAndValidatesIt()
    {
        var world = await factory.SeedAiWorldAsync("OrchConsumptionPeriod");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { CreatedAt = new DateTime(2024, 3, 10, 12, 0, 0, DateTimeKind.Utc) });
        await factory.AddInvocationAsync(world.Tenant, new InvocationSeed { CreatedAt = new DateTime(2024, 3, 20, 12, 0, 0, DateTimeKind.Utc) });

        using var march = await owner.GetAtAsync(Root + "/telemetry/consumption?from=2024-03-01&to=2024-03-15");
        using var openEnded = await owner.GetAtAsync(Root + "/telemetry/consumption?from=2024-03-15");
        using var reversed = await owner.GetAtAsync(Root + "/telemetry/consumption?from=2024-03-15&to=2024-03-01");
        using var invalid = await owner.GetAtAsync(Root + "/telemetry/consumption?from=yesterday");
        using var onlyTo = await owner.GetAtAsync(Root + "/telemetry/consumption?to=2024-03-31");

        var window = (await march.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2024-03-01", window.GetProperty("period").GetProperty("from").GetString());
        Assert.Equal("2024-03-15", window.GetProperty("period").GetProperty("to").GetString());
        Assert.Equal(1, window.GetProperty("totals").GetProperty("invocations").GetInt32());
        Assert.Equal(1, (await openEnded.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetProperty("invocations").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, onlyTo.StatusCode);
    }
}

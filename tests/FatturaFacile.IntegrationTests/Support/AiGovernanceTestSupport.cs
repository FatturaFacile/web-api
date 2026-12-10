// <copyright file="AiGovernanceTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the records the AI governance reads and sends the requests its tests repeat.
/// </summary>
public static class AiGovernanceTestSupport
{
    /// <summary>The root of the routes of the module.</summary>
    public const string Root = "/api/v1/ai-governance";

    /// <summary>Appends a record to the register of a company, chained to its last record.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="configure">Changes the default entry.</param>
    /// <param name="at">The time of the execution; now when omitted.</param>
    /// <returns>The identifier of the record.</returns>
    public static Task<Guid> AddAuditLogAsync(this ApiFactory factory, Guid tenantId, Func<AiAuditEntry, AiAuditEntry>? configure = null, DateTime? at = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var last = await context.Set<AiAuditLog>().IgnoreQueryFilters().Where(l => l.TenantId == tenantId).OrderByDescending(l => l.ChainSequence).FirstOrDefaultAsync();
            var entry = new AiAuditEntry { CorrelationId = "corr-" + Guid.NewGuid().ToString("N")[..10], FeatureCode = FeatureCodes.Copilot, ProviderUsed = "ollama", ModelUsed = "llama3", RegionCode = "CH", IsSovereignRoute = true };
            var log = AiAuditLog.Create(tenantId, (last?.ChainSequence ?? 0) + 1, last?.PayloadHash ?? AuditHashChain.Genesis, configure?.Invoke(entry) ?? entry, at ?? DateTime.UtcNow);
            _ = context.Add(log);
            _ = await context.SaveChangesAsync();
            return log.Id;
        });
    }

    /// <summary>Changes the content of a record behind the back of the register, so that its hash no longer matches.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="id">The record.</param>
    /// <returns>A task that completes when the record is changed.</returns>
    public static Task TamperAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(context =>
            context.Set<AiAuditLog>().IgnoreQueryFilters().Where(l => l.Id == id).ExecuteUpdateAsync(set => set.SetProperty(l => l.LatencyMs, 999)));
    }

    /// <summary>Stores a budget of a company.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="configure">Changes the default budget: 1000 tokens a month in francs.</param>
    /// <returns>The identifier of the budget.</returns>
    public static Task<Guid> AddBudgetAsync(this ApiFactory factory, Guid tenantId, Action<AiTokenBudget>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var budget = new AiTokenBudget { MonthlyTokenLimit = 1000, Currency = "CHF" };
            configure?.Invoke(budget);
            budget.AssignTenant(tenantId);
            _ = context.Add(budget);
            _ = await context.SaveChangesAsync();
            return budget.Id;
        });
    }

    /// <summary>Stores a consumption ledger row of a company.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="configure">Changes the default row: 600 tokens in and 400 out, now, in francs.</param>
    /// <returns>A task that completes when the row is saved.</returns>
    public static Task AddLedgerRowAsync(this ApiFactory factory, Guid tenantId, Func<AiTokenLedgerEntry, AiTokenLedgerEntry>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<bool>(async context =>
        {
            var entry = new AiTokenLedgerEntry { FeatureCode = FeatureCodes.Copilot, Provider = "ollama", ModelName = "llama3", RegionCode = "CH", InputTokens = 600, OutputTokens = 400, UnitInputCost = 1m, UnitOutputCost = 1m, Currency = "CHF", At = DateTime.UtcNow };
            _ = context.Add(AiTokenLedger.Create(tenantId, configure?.Invoke(entry) ?? entry));
            _ = await context.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>Sends a request with an idempotency key.</summary>
    /// <param name="client">The client.</param>
    /// <param name="method">The method.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <param name="key">The idempotency key.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> SendWithKeyAsync(this HttpClient client, HttpMethod method, string path, object body, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendWithKeyCoreAsync(client, method, path, body, key);
    }

    /// <summary>Gets the names of the fields of the "errors" object of a 422 answer.</summary>
    /// <param name="response">The response.</param>
    /// <returns>The field names, sorted.</returns>
    public static Task<string[]> ErrorFieldsAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ErrorFieldsCoreAsync(response);
    }

    private static async Task<HttpResponseMessage> SendWithKeyCoreAsync(HttpClient client, HttpMethod method, string path, object body, string key)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }

    private static async Task<string[]> ErrorFieldsCoreAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return [.. body.GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
    }
}

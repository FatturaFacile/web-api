// <copyright file="AiOrchestratorTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the records the AI orchestrator reads.
/// </summary>
public static class AiOrchestratorTestSupport
{
    /// <summary>The root of the routes of the orchestrator.</summary>
    public const string Root = "/api/v1/ai-orchestrator";

    /// <summary>Stores one invocation of a company.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="seed">The values of the invocation; the defaults when omitted.</param>
    /// <returns>A task that completes when the invocation is saved.</returns>
    public static Task AddInvocationAsync(this ApiFactory factory, Guid tenantId, InvocationSeed? seed = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var values = seed ?? new InvocationSeed();
        return factory.InGlobalScopeAsync(async context =>
        {
            var row = new AiInvocationTelemetry(TaskCapabilities.ChatCopilot, values.Provider, "gpt-4o", values.Status)
            {
                InputTokens = 1000,
                OutputTokens = 500,
                EstimatedCost = values.Cost,
                Currency = values.Currency,
                LatencyMs = 200,
                PiiRedactedCount = 2,
                IsCacheHit = values.CacheHit,
            };
            row.AssignTenant(tenantId);
            _ = context.Add(row);
            _ = await context.SaveChangesAsync();
            if (values.CreatedAt is { } at)
            {
                var id = row.Id;
                _ = await context.Set<AiInvocationTelemetry>()
                    .IgnoreQueryFilters()
                    .Where(r => r.Id == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(r => r.CreatedAt, at));
            }

            return 0;
        });
    }

    /// <summary>Configures the routing of a capability through the API.</summary>
    /// <param name="client">The client of an administrator.</param>
    /// <param name="capability">The capability.</param>
    /// <param name="body">The body of the request.</param>
    /// <returns>A task that completes when the policy is saved.</returns>
    public static Task SetPolicyAsync(this HttpClient client, string capability, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SavePolicyAsync(client, capability, body);
    }

    /// <summary>Changes the data residency mode of a stored policy without the checks of the API.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="capability">The capability.</param>
    /// <param name="mode">The mode.</param>
    /// <returns>A task that completes when the mode is saved.</returns>
    public static Task ForceResidencyAsync(this ApiFactory factory, Guid tenantId, string capability, string mode)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context => await context.Set<TenantAiProviderRouting>()
            .IgnoreQueryFilters()
            .Where(p => p.TenantId == tenantId && p.TaskCapability == capability)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.DataResidencyMode, mode)));
    }

    /// <summary>Reads the statuses of the telemetry rows of a company, oldest first.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The statuses with their error codes.</returns>
    public static Task<IReadOnlyList<(string Status, string? ErrorCode)>> TelemetryOfAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<(string Status, string? ErrorCode)>>(async context =>
        {
            var rows = await context.Set<AiInvocationTelemetry>().IgnoreQueryFilters().Where(r => r.TenantId == tenantId).OrderBy(r => r.CreatedAt).ToListAsync();
            return rows.ConvertAll(r => (r.Status, r.ErrorCode));
        });
    }

    private static async Task SavePolicyAsync(HttpClient client, string capability, object body)
    {
        using var response = await client.PutAsJsonAsync($"{Root}/routing-policies/{capability}", body);
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}

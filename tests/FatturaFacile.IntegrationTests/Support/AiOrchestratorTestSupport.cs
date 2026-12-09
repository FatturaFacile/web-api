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
}

// <copyright file="AiOrchestratorRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Orchestration;
using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Application.AiOrchestrator.Rag;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.AiOrchestrator.Common;

/// <summary>
/// Registration of the services of the AI orchestrator.
/// </summary>
public static class AiOrchestratorRegistration
{
    /// <summary>
    /// Registers the services of the orchestrator. The provider probe is not registered here: the infrastructure registers a safe
    /// default that never leaves the installation, and a deployment replaces it.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddAiOrchestrator(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RoutingKeyVault>();
        _ = services.AddScoped<RoutingPolicyBootstrapper>();
        _ = services.AddScoped<RoutingPolicyPresenter>();
        _ = services.AddScoped<RoutingEndpoints>();
        _ = services.AddScoped<BudgetGuard>();
        _ = services.AddScoped<TelemetryRecorder>();
        _ = services.AddScoped<IUnifiedAiOrchestrator, UnifiedAiOrchestrator>();
        _ = services.AddScoped<RagChunkStore>();
        _ = services.AddScoped<RagAccessResolver>();
        return services;
    }
}

// <copyright file="AiGovernanceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Budgets;
using FatturaFacile.Application.AiGovernance.Hitl;
using FatturaFacile.Application.AiGovernance.OptOuts;
using FatturaFacile.Application.AiGovernance.Playground;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.AiGovernance.RoutingPolicies;
using FatturaFacile.Application.AiOrchestrator.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.AiGovernance.Common;

/// <summary>
/// Registration of the services of the AI governance.
/// </summary>
public static class AiGovernanceRegistration
{
    /// <summary>Registers the services of the AI governance: the register, the budgets, the policy, the routing rules and the opt-outs.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddAiGovernance(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AiAuditLogger>();
        _ = services.AddScoped<BudgetCatalogue>();
        _ = services.AddScoped<BudgetUsageCalculator>();
        _ = services.AddScoped<HitlReviewService>();
        _ = services.AddScoped<AiPolicyProvider>();
        _ = services.AddScoped<RoutingPresets>();
        _ = services.AddScoped<SovereignRouter>();
        _ = services.AddScoped<RoutingPolicyCatalogue>();
        _ = services.AddScoped<OptOutService>();
        _ = services.AddScoped<TenantNameDictionary>();
        services.TryAddScoped<RoutingKeyVault>();
        return services;
    }
}

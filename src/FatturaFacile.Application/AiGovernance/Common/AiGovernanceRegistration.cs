// <copyright file="AiGovernanceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Budgets;
using FatturaFacile.Application.AiGovernance.Hitl;
using FatturaFacile.Application.AiGovernance.Policy;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.AiGovernance.Common;

/// <summary>
/// Registration of the services of the AI governance.
/// </summary>
public static class AiGovernanceRegistration
{
    /// <summary>Registers the services of the AI governance: the register, the budgets and the policy.</summary>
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
        return services;
    }
}

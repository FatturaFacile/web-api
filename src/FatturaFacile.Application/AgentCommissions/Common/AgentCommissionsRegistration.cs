// <copyright file="AgentCommissionsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.AgentCommissions.Zones;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// Registers the services of the agent commissions.
/// </summary>
public static class AgentCommissionsRegistration
{
    /// <summary>Registers the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddAgentCommissions(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AgentCommissionReferences>();
        _ = services.AddScoped<AgentReader>();
        _ = services.AddScoped<AgentParentGuard>();
        _ = services.AddScoped<ZoneCatalogue>();
        _ = services.AddScoped<RuleReader>();
        _ = services.AddScoped<RuleTierWriter>();
        _ = services.AddScoped<ZoneResolver>();
        _ = services.AddScoped<RuleResolver>();
        return services;
    }
}

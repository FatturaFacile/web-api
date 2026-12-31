// <copyright file="GovernanceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Governance;

/// <summary>Registers the services of governance.</summary>
public static class GovernanceRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddGovernance(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<GovernanceAccess>()
            .AddScoped<GovernanceDirectory>()
            .AddScoped<GovernanceLedger>()
            .AddScoped<GovernanceClock>()
            .AddScoped<GovernanceControls>()
            .AddScoped<GovernanceRisks>()
            .AddScoped<GovernanceAuditPlans>()
            .AddScoped<GovernanceAudits>()
            .AddScoped<GovernanceFindings>()
            .AddScoped<GovernanceActions>()
            .AddScoped<GovernanceObligations>()
            .AddScoped<GovernanceSodStore>()
            .AddScoped<GovernanceSod>()
            .AddScoped<GovernanceSodPresenter>()
            .AddScoped<GovernanceDocumentSegregation>();
    }
}

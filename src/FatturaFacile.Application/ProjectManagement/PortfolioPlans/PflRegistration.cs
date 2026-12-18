// <copyright file="PflRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Registers the services of the project portfolio.</summary>
public static class PflRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProjectPortfolioPlans(this IServiceCollection services)
    {
        _ = services.AddScoped<PflProjectBook>();
        _ = services.AddScoped<PflProjectRules>();
        _ = services.AddScoped<PflSchedule>();
        _ = services.AddScoped<PflScheduleRules>();
        return services;
    }
}

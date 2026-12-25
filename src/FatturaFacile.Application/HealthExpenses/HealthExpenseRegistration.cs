// <copyright file="HealthExpenseRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Registers the services of the health expenses module.</summary>
public static class HealthExpenseRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddHealthExpenses(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<HealthExpenseSettingsReader>();
        _ = services.AddScoped<HealthExpenseDocumentReader>();
        return services;
    }
}

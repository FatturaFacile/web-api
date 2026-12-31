// <copyright file="ResponsibilityCenterRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Registers the services of the responsibility center accounting.</summary>
public static class ResponsibilityCenterRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddResponsibilityCenters(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ResponsibilityLedger>();
        _ = services.AddScoped<InternalTransferViews>();
        return services;
    }
}

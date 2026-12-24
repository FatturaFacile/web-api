// <copyright file="CustomsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Customs;

/// <summary>Registers the services of customs.</summary>
public static class CustomsRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddCustoms(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CustomsDeclarationStore>();
        _ = services.AddScoped<CustomsDeclarationNumbering>();
        _ = services.AddScoped<CustomsDeclarationChecker>();
        _ = services.AddScoped<CustomsPartyReader>();
        return services;
    }
}

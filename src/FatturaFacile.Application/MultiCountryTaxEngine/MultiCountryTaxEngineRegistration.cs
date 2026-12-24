// <copyright file="MultiCountryTaxEngineRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Registers the services of the multi-country tax engine.</summary>
public static class MultiCountryTaxEngineRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddMultiCountryTaxEngine(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<VatNumberCheck>();
        _ = services.AddScoped<TaxRegimeResolver>();
        return services;
    }
}

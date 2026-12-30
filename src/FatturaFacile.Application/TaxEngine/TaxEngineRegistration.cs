// <copyright file="TaxEngineRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Registers the services of the international tax engine.</summary>
public static class TaxEngineRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddTaxEngine(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<TaxReferenceReader>();
        _ = services.AddScoped<TaxThresholdTracker>();
        _ = services.AddScoped<TaxCurrencyConverter>();
        _ = services.AddScoped<TaxDeterminationService>();
        _ = services.AddScoped<OssReturnStore>();
        _ = services.AddScoped<TaxSettingsStore>();

        // The Swiss strategy first: it owns the Swiss sellers and the mail-order regime.
        _ = services.AddSingleton<ICrossBorderTaxStrategy, SwissTaxStrategy>();
        _ = services.AddSingleton<ICrossBorderTaxStrategy, ItalianTaxStrategy>();
        return services;
    }
}

// <copyright file="ItalianTaxRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Registers the services of the Italian tax endpoints.
/// </summary>
public static class ItalianTaxRegistration
{
    /// <summary>Registers the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddItalianTax(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<EnasarcoYearService>();
        _ = services.AddScoped<ItalianFiscalInputResolver>();
        return services;
    }
}

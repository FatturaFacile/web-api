// <copyright file="ItalianVatInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Annual;
using FatturaFacile.Application.ItalianVat.Cu;
using FatturaFacile.Application.ItalianVat.Lipe;
using FatturaFacile.Application.ItalianVat.Prints;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.ItalianVat;

/// <summary>
/// Registers the infrastructure of the Italian VAT module.
/// </summary>
public static class ItalianVatInfrastructureRegistration
{
    /// <summary>
    /// Registers the register store and the default (unavailable) PDF renderer, which a host can replace.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddItalianVatInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<IItalianVatRegisterStore, EfItalianVatRegisterStore>();
        services.TryAddScoped<IItalianVatPrintRenderer, UnavailableItalianVatPrintRenderer>();
        services.TryAddScoped<IItalianVatCuRenderer, UnavailableItalianVatCuRenderer>();
        services.TryAddScoped<IItalianVatAnnualSummaryRenderer, UnavailableItalianVatAnnualSummaryRenderer>();
        services.TryAddSingleton<IItalianVatSignatureVerifier, X509ItalianVatSignatureVerifier>();
        return services;
    }
}

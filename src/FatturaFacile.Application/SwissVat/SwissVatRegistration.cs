// <copyright file="SwissVatRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Application.SwissVat.Setup;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.SwissVat;

/// <summary>
/// Registers the services of the Swiss VAT API (the handlers and validators of the "SwissVat.Setup", "SwissVat.Adjustments", "SwissVat.Bezugsteuer"
/// and "SwissVat.Returns" namespaces are found by the MediatR and FluentValidation scans; the classes of the desktop client in "SwissVat" keep their own
/// registration).
/// </summary>
public static class SwissVatRegistration
{
    /// <summary>
    /// Registers the Swiss VAT services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddSwissVat(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<SwissVatConfigProvider>();
        _ = services.AddScoped<SwissVatLedgerReader>();
        _ = services.AddScoped<SwissVatTaxpayer>();
        _ = services.AddScoped<SwissVatQuadraturaTranslator>();
        _ = services.AddScoped<SwissVatReturnCalculationService>();
        _ = services.AddScoped<SwissVatXmlPreparer>();
        return services;
    }
}

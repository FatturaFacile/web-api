// <copyright file="TaxPaymentRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Registers the services of the tax payment compliance module.</summary>
public static class TaxPaymentRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddTaxPayments(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<TaxCreditReservations>();
        _ = services.AddScoped<TaxpayerProfiles>();
        _ = services.AddScoped<TaxF24Store>();
        _ = services.AddScoped<TaxF24Writer>();
        _ = services.AddScoped<TaxF24Compiler>();
        _ = services.AddScoped<TaxF24SourceReader>();
        _ = services.AddScoped<TaxF24CreditOffsetter>();
        _ = services.AddScoped<TaxF24LedgerPoster>();
        _ = services.AddScoped<TaxF24PdfComposer>();
        _ = services.AddScoped<TaxRavvedimentoService>();
        _ = services.AddScoped<TaxSwissSchedules>();
        _ = services.AddScoped<TaxVstRules>();
        _ = services.AddScoped<TaxVstStore>();
        return services;
    }
}

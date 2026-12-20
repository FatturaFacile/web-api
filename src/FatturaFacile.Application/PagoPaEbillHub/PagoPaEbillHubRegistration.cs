// <copyright file="PagoPaEbillHubRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Registers the services of the PagoPA and eBill hub.</summary>
public static class PagoPaEbillHubRegistration
{
    /// <summary>Adds the services; the eBill gateways are those of Swiss eBill.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddPagoPaEbillHub(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<PagoPaEbillHubOptions>();
        _ = services.AddScoped<EbillBillerStore>();
        _ = services.AddScoped<EbillBillerPresenter>();
        _ = services.AddScoped<EbillHubTransmissionReader>();
        _ = services.AddScoped<EbillHubTransmissionLookup>();
        _ = services.AddScoped<EbillHubDelivery>();
        _ = services.AddScoped<EbillHubFallback>();
        _ = services.AddScoped<EbillHubTransmissionFactory>();
        _ = services.AddScoped<EbillHubDispatcher>();
        _ = services.AddScoped<EbillHubSynchronizer>();
        return services;
    }
}

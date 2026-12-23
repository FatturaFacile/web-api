// <copyright file="PagoPaRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Registers the services of PagoPA.</summary>
public static class PagoPaRegistration
{
    /// <summary>Adds the services; the gateways are those of the infrastructure.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddPagoPa(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<PagoPaOptions>();
        _ = services.AddScoped<PagoPaConfigStore>();
        _ = services.AddScoped<PagoPaIuvAllocator>();
        _ = services.AddScoped<PagoPaDebtPositionFactory>();
        _ = services.AddScoped<PagoPaDebtPositionReader>();
        _ = services.AddScoped<PagoPaAppIoNotifier>();
        _ = services.AddScoped<PagoPaPublisher>();
        _ = services.AddScoped<PagoPaCollectionPoster>();
        _ = services.AddScoped<PagoPaReceiptIngestor>();
        _ = services.AddScoped<PagoPaFlowImporter>();
        _ = services.AddScoped<PagoPaBankCreditFinder>();
        _ = services.AddScoped<PagoPaFlowMatcher>();
        _ = services.AddScoped<PagoPaFlowCloser>();
        _ = services.AddScoped<PagoPaFlowReconciler>();
        _ = services.AddScoped<PagoPaFlowReader>();
        return services;
    }
}

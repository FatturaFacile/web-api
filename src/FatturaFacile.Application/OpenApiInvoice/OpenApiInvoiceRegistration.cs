// <copyright file="OpenApiInvoiceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Registers the services of the OpenAPI.com Invoice integration.</summary>
public static class OpenApiInvoiceRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddOpenApiInvoice(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<OaiStore>()
            .AddScoped<OaiGatewayClient>()
            .AddScoped<OaiSettingPresenter>()
            .AddScoped<OaiAnnuaire>()
            .AddScoped<OaiCashiers>()
            .AddScoped<OaiStoreChanges>()
            .AddScoped<OaiStoreEvents>()
            .AddScoped<OaiEreports>()
            .AddScoped<OaiReceipts>()
            .AddScoped<OaiInvoices>()
            .AddScoped<OaiInvoiceTransmitter>()
            .AddScoped<OaiAttachments>()
            .AddScoped<OaiInvoiceRefresher>()
            .AddScoped<OaiCallbacks>();
    }
}

// <copyright file="EcommerceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Sync;
using FatturaFacile.Application.Ecommerce.Webhooks;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Ecommerce;

/// <summary>
/// Registers the e-commerce integration.
/// </summary>
public static class EcommerceRegistration
{
    /// <summary>
    /// Registers the channel services, the synchronisation and the webhook protection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddEcommerce(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<EcommerceChannelSecrets>();
        _ = services.AddScoped<EcommerceChannelPresenter>();
        _ = services.AddScoped<EcommerceChannelCatalogue>();
        _ = services.AddScoped<EcommerceChannelWriter>();
        _ = services.AddScoped<EcommerceProductResolver>();
        _ = services.AddScoped<EcommerceCustomerResolver>();
        _ = services.AddScoped<EcommerceOrderComposer>();
        _ = services.AddScoped<EcommerceOrderCreator>();
        _ = services.AddScoped<EcommerceOrderSynchroniser>();
        _ = services.AddScoped<EcommerceOrderImporter>();
        _ = services.AddScoped<EcommerceOrdersPuller>();
        _ = services.AddScoped<EcommerceProductPusher>();
        _ = services.AddScoped<EcommerceStockPusher>();
        _ = services.AddScoped<WebhookReplayGuard>();
        return services;
    }
}

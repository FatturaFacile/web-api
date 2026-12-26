// <copyright file="IntegrationsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.Integrations.Webhooks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Integrations;

/// <summary>Registers the services of the integrations.</summary>
public static class IntegrationsRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddIntegrations(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<ApiKeyScopeGuard>()
            .AddScoped<ApiKeyIssuer>()
            .AddScoped<ApiKeyAuthenticator>()
            .AddScoped<WebhookEndpointGate>()
            .AddScoped<WebhookSecrets>()
            .AddScoped<WebhookAudit>()
            .AddScoped<WebhookEndpointDisabler>()
            .AddScoped<WebhookDeliveryFactory>()
            .AddScoped<WebhookDeliveryReader>()
            .AddScoped<WebhookAttemptRunner>()
            .AddScoped<PaymentGatewayResolver>()
            .AddScoped<PaymentGatewaySettingsReader>()
            .AddScoped<PaymentLinkCollector>()
            .AddSingleton<IPaymentLinkGateway, LocalPaymentLinkGateway>();
        _ = services.RemoveAll<IReportingApiKeyVerifier>();
        _ = services.AddScoped<IReportingApiKeyVerifier, ApiKeyReportingVerifier>();
        return services;
    }
}

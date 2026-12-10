// <copyright file="EcommerceInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Dashboard.Widgets;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Infrastructure.Iam.Sso;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Registers the e-commerce drivers, the guarded outbound client and the placeholder ports.
/// </summary>
public static class EcommerceInfrastructureRegistration
{
    private const long MaxResponseBytes = 10_485_760;

    /// <summary>
    /// Registers the infrastructure of the e-commerce integration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddEcommerceInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddMemoryCache();
        _ = services.Configure<EcommerceOptions>(configuration.GetSection(EcommerceOptions.SectionName));
        _ = services.AddHttpClient(EcommerceDriverFactory.HttpClientName, Configure).ConfigurePrimaryHttpMessageHandler(Handler);
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<IEcommerceDriverFactory, EcommerceDriverFactory>();
        services.TryAddScoped<IOutboundHostChecker, PublicOutboundHostChecker>();
        services.TryAddSingleton<IWebhookClaimStore, MemoryWebhookClaimStore>();
        services.TryAddScoped<IEcommerceCatalog, DeferredEcommerceCatalog>();
        services.TryAddScoped<ILowStockReader, DeferredLowStockReader>();
        return services;
    }

    private static void Configure(IServiceProvider provider, HttpClient client)
    {
        client.Timeout = TimeSpan.FromSeconds(Math.Max(1, provider.GetRequiredService<IOptions<EcommerceOptions>>().Value.TimeoutSeconds));
        client.MaxResponseContentBufferSize = MaxResponseBytes;
    }

    private static HttpMessageHandler Handler(IServiceProvider provider) =>
        SsoHttpHandlerFactory.Create(new SsoHttpOptions { AllowPrivateNetworks = provider.GetRequiredService<IOptions<EcommerceOptions>>().Value.AllowPrivateNetworks });
}

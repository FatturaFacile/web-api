// <copyright file="SwissEbillInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Webhooks;
using FatturaFacile.Infrastructure.Iam.Sso;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// Registers the eBill gateways.
/// </summary>
public static class SwissEbillInfrastructureRegistration
{
    private const long MaxResponseBytes = 1_048_576;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    /// <summary>
    /// Registers the HTTP gateway (guarded against internal addresses), the sandbox simulator and the resolver.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddSwissEbillInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<SwissEbillOptions>().Bind(configuration.GetSection(SwissEbillOptions.SectionName));
        _ = services.AddMemoryCache();
        _ = services.AddHttpClient<HttpEbillGateway>(client =>
        {
            client.Timeout = Timeout;
            client.MaxResponseContentBufferSize = MaxResponseBytes;
        })
            .ConfigurePrimaryHttpMessageHandler(provider => SsoHttpHandlerFactory.Create(new SsoHttpOptions
            {
                AllowPrivateNetworks = provider.GetRequiredService<IOptions<SwissEbillOptions>>().Value.AllowPrivateGatewayHosts,
            }));
        services.TryAddSingleton<SandboxEbillGateway>();
        services.TryAddScoped<IEbillGatewayResolver, EbillGatewayResolver>();
        services.TryAddScoped<IEbillWebhookDirectory, EfEbillWebhookDirectory>();
        return services;
    }
}

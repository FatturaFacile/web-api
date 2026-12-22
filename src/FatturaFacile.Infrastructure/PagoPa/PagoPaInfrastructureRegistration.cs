// <copyright file="PagoPaInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Infrastructure.Iam.Sso;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.PagoPa;

/// <summary>Registers the PagoPA gateways.</summary>
public static class PagoPaInfrastructureRegistration
{
    private const long MaxResponseBytes = 1_048_576;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    /// <summary>Registers the HTTP gateway (guarded against internal addresses), the sandbox simulator and the resolver.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddPagoPaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<PagoPaOptions>().Bind(configuration.GetSection(PagoPaOptions.SectionName));
        _ = services.AddHttpClient<HttpPagoPaGateway>(client =>
        {
            client.Timeout = Timeout;
            client.MaxResponseContentBufferSize = MaxResponseBytes;
        })
            .ConfigurePrimaryHttpMessageHandler(provider => SsoHttpHandlerFactory.Create(new SsoHttpOptions
            {
                AllowPrivateNetworks = provider.GetRequiredService<IOptions<PagoPaOptions>>().Value.AllowPrivateGatewayHosts,
            }));
        services.TryAddSingleton<SandboxPagoPaGateway>();
        services.TryAddScoped<IPagoPaGatewayResolver, PagoPaGatewayResolver>();
        return services;
    }
}

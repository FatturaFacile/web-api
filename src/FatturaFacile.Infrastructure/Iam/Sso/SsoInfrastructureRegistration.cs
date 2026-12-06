// <copyright file="SsoInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Saml;
using FatturaFacile.Application.Iam.Sso;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// Registers the single sign-on and SAML infrastructure.
/// </summary>
public static class SsoInfrastructureRegistration
{
    private const long MaxResponseBytes = 1_048_576;

    /// <summary>
    /// Registers the outbound clients (guarded against internal addresses), the in-memory flow store, the account
    /// gateway and the default SAML validator (which refuses every response).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddSsoInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddMemoryCache();
        _ = services.Configure<SsoHttpOptions>(configuration.GetSection(SsoHttpOptions.SectionName));
        _ = services.AddHttpClient<IOidcDiscoveryClient, OidcDiscoveryClient>(Configure).ConfigurePrimaryHttpMessageHandler(Handler);
        _ = services.AddHttpClient<IOidcTokenClient, OidcTokenClient>(Configure).ConfigurePrimaryHttpMessageHandler(Handler);
        _ = services.AddHttpClient<ISamlMetadataClient, SamlMetadataClient>(Configure).ConfigurePrimaryHttpMessageHandler(Handler);
        services.TryAddSingleton<ISsoStateStore, MemorySsoStateStore>();
        services.TryAddScoped<ISsoAccountGateway, SsoAccountGateway>();
        services.TryAddScoped<ISsoDomainDirectory, EfSsoDomainDirectory>();
        services.TryAddScoped<ISamlResponseValidator, UnavailableSamlResponseValidator>();
        return services;
    }

    private static void Configure(IServiceProvider provider, HttpClient client)
    {
        client.Timeout = TimeSpan.FromSeconds(Math.Max(1, provider.GetRequiredService<IOptions<SsoHttpOptions>>().Value.TimeoutSeconds));
        client.MaxResponseContentBufferSize = MaxResponseBytes;
    }

    private static HttpMessageHandler Handler(IServiceProvider provider) =>
        SsoHttpHandlerFactory.Create(provider.GetRequiredService<IOptions<SsoHttpOptions>>().Value);
}

// <copyright file="DocumentTrustInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Infrastructure.Iam.Sso;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.DocumentTrust;

/// <summary>Registers the signature engine and the time stamp client of the preservation archive.</summary>
public static class DocumentTrustInfrastructureRegistration
{
    private const int TimeoutSeconds = 30;
    private const long MaxResponseBytes = 1_048_576;

    /// <summary>Registers the infrastructure of the document trust module.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddDocumentTrustInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<IDocumentSignatureEngine, CmsDocumentSignatureEngine>();
        _ = services
            .AddHttpClient<IPreservationTimestamper, Rfc3161PreservationTimestamper>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(TimeoutSeconds);
                client.MaxResponseContentBufferSize = MaxResponseBytes;
            })
            .ConfigurePrimaryHttpMessageHandler(provider =>
                SsoHttpHandlerFactory.Create(new SsoHttpOptions { AllowPrivateNetworks = provider.GetRequiredService<IOptions<EcommerceOptions>>().Value.AllowPrivateNetworks }));
        return services;
    }
}

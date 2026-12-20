// <copyright file="ArubaInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Infrastructure.Sdi;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Aruba;

/// <summary>Registers the infrastructure of the Aruba e-invoicing module.</summary>
public static class ArubaInfrastructureRegistration
{
    /// <summary>
    /// Registers the settings, the file store and the in-process Aruba service; a host may register its own gateway first.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddArubaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<ArubaEInvoicingOptions>().Bind(configuration.GetSection(ArubaEInvoicingOptions.SectionName));
        _ = services.AddOptions<ArubaStorageOptions>().Bind(configuration.GetSection(ArubaStorageOptions.SectionName));
        services.TryAddScoped<IArubaFileStore, FileSystemArubaFileStore>();
        services.TryAddSingleton<InProcessArubaGateway>();
        services.TryAddSingleton<IArubaGateway>(provider => provider.GetRequiredService<InProcessArubaGateway>());
        services.TryAddSingleton<IArubaSimulator>(provider => provider.GetRequiredService<InProcessArubaGateway>());
        DecorateSdiGateway(services);
        return services;
    }

    /// <summary>Lets the tenants of the Aruba channel send through Aruba; a gateway registered by the host is left as it is.</summary>
    /// <param name="services">The service collection.</param>
    private static void DecorateSdiGateway(IServiceCollection services)
    {
        var registered = services.LastOrDefault(descriptor => descriptor.ServiceType == typeof(ISdiGateway));
        if (registered?.ImplementationType != typeof(ChannelSdiGateway))
        {
            return;
        }

        _ = services.Replace(ServiceDescriptor.Scoped<ISdiGateway>(provider =>
            new ArubaSdiGateway(ActivatorUtilities.CreateInstance<ChannelSdiGateway>(provider), provider.GetRequiredService<IArubaGateway>())));
    }
}

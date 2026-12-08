// <copyright file="SdiInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Connection;
using FatturaFacile.Infrastructure.SwissFiscal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// Registers the file store, the progressive sequence, the channels, the mailbox probe and host check of the SDI module and the QR code encoder.
/// </summary>
public static class SdiInfrastructureRegistration
{
    /// <summary>
    /// Registers the services; a host may register its own channel or probe first.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddSdiInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<SdiOptions>().Bind(configuration.GetSection(SdiOptions.SectionName));
        _ = services.AddOptions<SdiStorageOptions>().Bind(configuration.GetSection(SdiStorageOptions.SectionName));
        services.TryAddScoped<ISdiFileStore, FileSystemSdiFileStore>();
        services.TryAddScoped<ISdiProgressiveSequence, EfSdiProgressiveSequence>();
        services.TryAddScoped<ISdiGateway, ChannelSdiGateway>();
        services.TryAddSingleton<IP7mReader, CmsP7mReader>();
        services.TryAddScoped<IPecMailboxProbe, PecMailboxProbe>();
        services.TryAddScoped<IPublicHostChecker, DnsPublicHostChecker>();
        services.TryAddSingleton<IQrCodeEncoder, SwissQrCodeEncoder>();
        return services;
    }
}

// <copyright file="MobileInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Sync;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Mobile;

/// <summary>
/// Registration of the adapters of the mobile app.
/// </summary>
public static class MobileInfrastructureRegistration
{
    /// <summary>Registers the adapters of the mobile app and binds its settings.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddMobileInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<MobileOptions>().Bind(configuration.GetSection(MobileOptions.SectionName));
        services.TryAddSingleton<IPkceCodeStore, MemoryPkceCodeStore>();
        services.TryAddScoped<IMobilePushGateway, LogMobilePushGateway>();
        services.TryAddScoped<IPayslipFileStore, FileSystemPayslipFileStore>();
        services.TryAddScoped<IMobileApprovalGateway, UnavailableMobileApprovalGateway>();
        services.TryAddScoped<IMobileSyncReader, EfMobileSyncReader>();
        return services;
    }
}

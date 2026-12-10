// <copyright file="TenantBackupsInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupportBootstrap;
using FatturaFacile.Application.TenantBackups;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// Registration of the adapters of the tenant backups and of the support account bootstrap.
/// </summary>
public static class TenantBackupsInfrastructureRegistration
{
    /// <summary>Registers the adapters and binds the settings.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddTenantBackupsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<BackupOptions>().Bind(configuration.GetSection(BackupOptions.SectionName));
        _ = services.AddOptions<SupportBootstrapOptions>().Bind(configuration.GetSection(SupportBootstrapOptions.SectionName));
        services.TryAddScoped<IBackupFileStore, FileSystemBackupFileStore>();
        services.TryAddSingleton<IBackupArchiveProtector, DataProtectionBackupArchiveProtector>();
        services.TryAddScoped<ITenantDataArchive, EfTenantDataArchive>();
        return services;
    }
}

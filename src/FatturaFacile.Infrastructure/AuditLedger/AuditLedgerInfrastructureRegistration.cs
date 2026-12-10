// <copyright file="AuditLedgerInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.AuditLedger;

/// <summary>
/// Registers the infrastructure of the audit ledger: the settings of the keys and the package store.
/// </summary>
public static class AuditLedgerInfrastructureRegistration
{
    /// <summary>
    /// Binds "AuditLedger" and "AuditStorage" and registers the file system package store.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddAuditLedgerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<AuditLedgerOptions>().Bind(configuration.GetSection(AuditLedgerOptions.SectionName));
        _ = services.AddOptions<AuditStorageOptions>().Bind(configuration.GetSection(AuditStorageOptions.SectionName));
        services.TryAddScoped<IAuditPackageStore, FileSystemAuditPackageStore>();
        return services;
    }
}

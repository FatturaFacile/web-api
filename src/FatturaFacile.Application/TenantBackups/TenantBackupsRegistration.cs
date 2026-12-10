// <copyright file="TenantBackupsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Registers the services of the tenant backups.
/// </summary>
public static class TenantBackupsRegistration
{
    /// <summary>Adds the tenant backup services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddTenantBackups(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<TenantBackupService>();
        _ = services.AddScoped<TenantRestoreService>();
        return services;
    }
}

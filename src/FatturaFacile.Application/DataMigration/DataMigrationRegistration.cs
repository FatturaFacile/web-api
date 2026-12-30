// <copyright file="DataMigrationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Registers the services of the data migration; it uses the record adapters of the bulk operations.</summary>
public static class DataMigrationRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddDataMigration(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<MigrationJobStore>()
            .AddScoped<MigrationTemplateCatalog>()
            .AddScoped<MigrationMappingService>()
            .AddScoped<MigrationDryRunService>()
            .AddScoped<MigrationMasterDataWriter>()
            .AddScoped<MigrationDocumentWriter>()
            .AddScoped<MigrationRollbackService>();
        return services;
    }
}

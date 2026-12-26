// <copyright file="DataExportRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.DataExport;

/// <summary>Registers the services of the data exports.</summary>
public static class DataExportRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddDataExport(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<DataExportAudit>()
            .AddScoped<DataExportLinks>()
            .AddScoped<ReportingDatasets>()
            .AddScoped<DataExportBuilder>()
            .AddScoped<AccountantArchiveBuilder>()
            .AddScoped<ExportJobPresenter>();
        services.TryAddSingleton<IReportingApiKeyVerifier, DisabledReportingApiKeyVerifier>();
        return services;
    }
}

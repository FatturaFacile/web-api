// <copyright file="CustomsInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Customs;

/// <summary>Registers the infrastructure of the customs module.</summary>
public static class CustomsInfrastructureRegistration
{
    /// <summary>Registers the file store; a host may register its own first.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCustomsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<CustomsStorageOptions>().Bind(configuration.GetSection(CustomsStorageOptions.SectionName));
        services.TryAddScoped<ICustomsFileStore, FileSystemCustomsFileStore>();
        return services;
    }
}

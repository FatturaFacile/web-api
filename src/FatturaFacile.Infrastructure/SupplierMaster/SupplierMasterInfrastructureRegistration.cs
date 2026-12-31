// <copyright file="SupplierMasterInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierMaster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.SupplierMaster;

/// <summary>Registers the company registry clients of the supplier master.</summary>
public static class SupplierMasterInfrastructureRegistration
{
    private const long MaxResponseBytes = 2_097_152;

    /// <summary>Registers the infrastructure of the supplier master.</summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddSupplierMasterInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.Configure<CompanyRegistryOptions>(configuration.GetSection(CompanyRegistryOptions.SectionName));
        _ = services.AddHttpClient<ICompanyRegistryGateway, HttpCompanyRegistryGateway>((provider, client) =>
        {
            client.Timeout = TimeSpan.FromSeconds(Math.Max(1, provider.GetRequiredService<IOptions<CompanyRegistryOptions>>().Value.TimeoutSeconds));
            client.MaxResponseContentBufferSize = MaxResponseBytes;
        });
        return services;
    }
}

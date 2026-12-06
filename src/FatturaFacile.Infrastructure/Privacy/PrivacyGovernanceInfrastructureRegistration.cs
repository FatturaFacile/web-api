// <copyright file="PrivacyGovernanceInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Governance;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Application.Privacy.Governance.Retention;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Privacy;

/// <summary>
/// Registration of the persistence-backed services of the privacy governance features.
/// </summary>
public static class PrivacyGovernanceInfrastructureRegistration
{
    /// <summary>
    /// Registers the subject data access, the retention targets, the artifact store and the (unavailable) register exporter;
    /// the settings come from the "Privacy:Governance" section. Hosts register their own implementations first to replace
    /// them.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddPrivacyGovernanceInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<PrivacyGovernanceOptions>().Bind(configuration.GetSection(PrivacyGovernanceOptions.SectionName));
        services.TryAddScoped<IDsarSubjectData, EfDsarSubjectData>();
        services.TryAddScoped<IRetentionTargets, EfRetentionTargets>();
        services.TryAddScoped<IPrivacyArtifactStore, FileSystemPrivacyArtifactStore>();
        services.TryAddScoped<IRopaRegistryExporter, UnavailableRopaRegistryExporter>();
        return services;
    }
}

// <copyright file="PrivacyGovernanceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Privacy.Governance;

/// <summary>
/// Registration of the privacy governance services (the MediatR handlers and the validators are discovered by assembly
/// scanning).
/// </summary>
public static class PrivacyGovernanceRegistration
{
    /// <summary>
    /// Registers the consent identifier hasher, the DSAR assembler and package builder and the default RoPA catalogue. The
    /// host registers the services that need persistence ("IDsarSubjectData", "IRetentionTargets", "IPrivacyArtifactStore")
    /// and the RoPA exporter ("IRopaRegistryExporter").
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddPrivacyGovernance(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<PrivacyGovernanceOptions>();
        services.TryAddSingleton<IConsentIdentifierHasher, HmacConsentIdentifierHasher>();
        _ = services.AddScoped<DsarRequestAssembler>();
        _ = services.AddScoped<DsarPackageBuilder>();
        _ = services.AddSingleton<DefaultRopaCatalogue>();
        return services;
    }
}

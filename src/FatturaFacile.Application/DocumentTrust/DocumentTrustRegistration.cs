// <copyright file="DocumentTrustRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Registers the services of the preservation archive.</summary>
public static class DocumentTrustRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddDocumentTrust(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<TrustAccess>();
        _ = services.AddScoped<TrustAudit>();
        _ = services.AddScoped<DisposalAssessor>();
        _ = services.AddScoped<DisposalPresenter>();
        _ = services.AddScoped<PreservationAccessLogger>();
        _ = services.AddScoped<PreservationPackagePresenter>();
        _ = services.AddScoped<PreservationVerifier>();
        _ = services.AddScoped<IDmsPreservationPackageSource, PreservationPackageSource>();
        _ = services.AddScoped<PreservationSettingsStore>();
        _ = services.AddScoped<PreservationRetentionPolicy>();
        _ = services.AddScoped<PreservationDocumentArchiver>();
        _ = services.AddScoped<PreservationPackageSealer>();
        _ = services.AddScoped<PreservationSealWriter>();
        return services;
    }
}

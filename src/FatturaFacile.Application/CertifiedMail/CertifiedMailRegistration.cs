// <copyright file="CertifiedMailRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Dependency injection registration of the certified mail services.
/// </summary>
public static class CertifiedMailRegistration
{
    /// <summary>Adds the certified mail services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCertifiedMail(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<EntityDirectory>();
        _ = services.AddScoped<EntityMatcher>();
        _ = services.AddScoped<DeadlineService>();
        _ = services.AddScoped<EnvelopeIngestor>();
        _ = services.AddScoped<CertifiedMailViews>();
        _ = services.AddScoped<MessageAcknowledger>();
        return services;
    }
}

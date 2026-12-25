// <copyright file="IntercompanyRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Registers the services of the module.
/// </summary>
public static class IntercompanyRegistration
{
    /// <summary>Adds the services of the intercompany module.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddIntercompany(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<IntercompanyGroupScope>();
        _ = services.AddScoped<IntercompanySettingsStore>();
        _ = services.AddScoped<IntercompanySyncLog>();
        _ = services.AddScoped<IntercompanyMirrorDocuments>();
        _ = services.AddScoped<IntercompanyMirrorRepositories>();
        _ = services.AddScoped<IntercompanyMirrorService>();
        _ = services.AddScoped<IntercompanyPresenter>();
        _ = services.AddScoped<IntercompanyTransactionAccess>();
        return services;
    }
}

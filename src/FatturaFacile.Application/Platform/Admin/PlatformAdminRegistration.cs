// <copyright file="PlatformAdminRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Registers the services of the platform administration.
/// </summary>
public static class PlatformAdminRegistration
{
    /// <summary>
    /// Registers the shared services of the platform administration (handlers and validators are scanned).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddPlatformAdmin(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<UserTenantAccessReader>();
        _ = services.AddScoped<TenantPlanDescriber>();
        _ = services.AddScoped<TenantAccessRequestAssembler>();
        _ = services.AddScoped<TenantAccessRequestDecider>();
        _ = services.AddScoped<TenantAccessRequestOutcome>();
        return services;
    }
}

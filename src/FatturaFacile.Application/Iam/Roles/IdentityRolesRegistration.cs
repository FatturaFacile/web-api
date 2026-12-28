// <copyright file="IdentityRolesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Registers the services of role management.</summary>
public static class IdentityRolesRegistration
{
    /// <summary>
    /// Adds the services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddIdentityRoles(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<RoleStore>()
            .AddScoped<EffectiveAccessReader>()
            .AddScoped<RoleRestrictionGuard>()
            .AddScoped<RoleAccess>()
            .AddScoped<RoleWriter>()
            .AddScoped<RolePresenter>();
    }
}

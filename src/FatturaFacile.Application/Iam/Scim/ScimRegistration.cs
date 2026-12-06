// <copyright file="ScimRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Registers the services of the SCIM provisioning.
/// </summary>
public static class ScimRegistration
{
    /// <summary>
    /// Registers the request context, the provisioning log and the group assembler.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddScim(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ScimRequestContext>();
        _ = services.AddScoped<ScimProvisioningLogger>();
        _ = services.AddScoped<ScimGroupAssembler>();
        return services;
    }
}

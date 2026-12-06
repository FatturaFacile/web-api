// <copyright file="DropshipmentRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Registers the services of the dropshipments of the procurement module.
/// </summary>
public static class DropshipmentRegistration
{
    /// <summary>
    /// Adds the services of the dropshipments.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddDropshipments(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DropshipmentAccess>();
        _ = services.AddScoped<DropshipmentLoader>();
        _ = services.AddScoped<DropshipVatContext>();
        _ = services.AddScoped<DropshipDdtIssuer>();
        _ = services.AddScoped<DropshipDeliveryRecorder>();
        _ = services.AddScoped<DropshipmentStore>();
        _ = services.AddScoped<DropshipOrderWriter>();
        _ = services.AddScoped<DropshipmentCreator>();
        return services;
    }
}

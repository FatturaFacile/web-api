// <copyright file="DigitalPreservationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Registers the services of the digital preservation batches.</summary>
public static class DigitalPreservationRegistration
{
    /// <summary>Adds the digital preservation services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddDigitalPreservation(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DigitalPreservationAudit>();
        _ = services.AddScoped<PreservationBatchLoader>();
        _ = services.AddScoped<PreservationBatchPresenter>();
        _ = services.AddScoped<PreservationBatchInspector>();
        _ = services.AddScoped<PreservationConfigurationStore>();
        _ = services.AddScoped<PreservationItemLoader>();
        _ = services.AddScoped<PreservationItemReader>();
        return services;
    }
}

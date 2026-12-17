// <copyright file="ManufacturingEdgeRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using FatturaFacile.Application.ManufacturingMes.Feedback;
using FatturaFacile.Application.ManufacturingMes.Sync;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ManufacturingMes;

/// <summary>Registers the services of the edge gateways and the MES integration.</summary>
public static class ManufacturingEdgeRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddManufacturingEdge(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<MesIntegrationOptions>();
        _ = services.AddScoped<GatewayAuthenticator>();
        _ = services.AddScoped<MachineStateRecorder>();
        _ = services.AddScoped<MesCallerAuthenticator>();
        _ = services.AddScoped<MesReferenceCollector>();
        _ = services.AddScoped<MesSyncFeed>();
        _ = services.AddScoped<MesFeedbackProcessor>();
        return services;
    }
}

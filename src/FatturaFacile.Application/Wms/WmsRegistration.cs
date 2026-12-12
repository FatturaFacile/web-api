// <copyright file="WmsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.CarrierServices;
using FatturaFacile.Application.Wms.CartonTypes;
using FatturaFacile.Application.Wms.DockDoors;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Wms;

/// <summary>
/// Registers the services of the WMS module.
/// </summary>
public static class WmsRegistration
{
    /// <summary>Adds the WMS services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddWms(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DockDoorReader>();
        _ = services.AddScoped<DockDoorLookups>();
        _ = services.AddScoped<CarrierServiceReader>();
        _ = services.AddScoped<CarrierServiceLookups>();
        _ = services.AddScoped<CartonTypeLookups>();
        return services;
    }
}

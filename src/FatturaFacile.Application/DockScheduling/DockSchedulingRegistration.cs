// <copyright file="DockSchedulingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Registers the services of the dock scheduling module.</summary>
public static class DockSchedulingRegistration
{
    /// <summary>Registers the collaborators shared by the dock scheduling handlers.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The result.</returns>
    public static IServiceCollection AddDockScheduling(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<DockCatalog>();
        services.TryAddScoped<DockSettingsReader>();
        services.TryAddScoped<DockSlotPlanner>();
        services.TryAddScoped<DockBookingWorkflow>();
        services.TryAddScoped<DockBookingPresenter>();
        services.TryAddScoped<DockLedger>();
        services.TryAddScoped<DockDictionary>();
        services.TryAddScoped<DockYardOperations>();
        return services;
    }
}

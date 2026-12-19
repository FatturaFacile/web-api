// <copyright file="TravelRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Travel;

/// <summary>Registers the services of the travel expense module.</summary>
public static class TravelRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddTravelExpense(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<TravelActors>();
        _ = services.AddScoped<TravelNumbers>();
        _ = services.AddScoped<TravelTripAccess>();
        _ = services.AddScoped<TravelTripPresenter>();
        _ = services.AddScoped<TravelPerDiemService>();
        _ = services.AddScoped<TravelReconciliationService>();
        return services;
    }
}

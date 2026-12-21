// <copyright file="ArtisanalGelatoRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Application.ArtisanalGelato.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ArtisanalGelato;

/// <summary>
/// Dependency injection registration for the artisanal gelato module services.
/// </summary>
public static class ArtisanalGelatoRegistration
{
    /// <summary>Adds the artisanal gelato services to the container.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddArtisanalGelato(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<GelatoRecipeGraphLoader>();
        _ = services.AddScoped<GelatoRecipeSaver>();
        _ = services.AddScoped<IRawMaterialStockPort, InventoryRawMaterialStockAdapter>();
        _ = services.AddScoped<IScalePort, ManualScaleAdapter>();
        return services;
    }
}

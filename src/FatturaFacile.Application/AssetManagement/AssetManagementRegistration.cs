// <copyright file="AssetManagementRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Assets;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.AssetManagement;

/// <summary>Registers the services of the asset management module.</summary>
public static class AssetManagementRegistration
{
    /// <summary>Adds the asset management services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddAssetManagement(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AssetReferenceLookups>();
        _ = services.AddScoped<AssetSourceReader>();
        _ = services.AddScoped<AssetTagBuilder>();
        return services;
    }
}

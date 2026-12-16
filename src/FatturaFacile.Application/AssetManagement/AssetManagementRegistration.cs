// <copyright file="AssetManagementRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Application.AssetManagement.Runs;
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
        _ = services.AddScoped<AssetBookKeeper>();
        _ = services.AddScoped<AssetLedgerPoster>();
        _ = services.AddScoped<AssetCapitalizer>();
        _ = services.AddScoped<LifecycleReferenceLookups>();
        _ = services.AddScoped<AssetCustodyKeeper>();
        _ = services.AddScoped<DepreciationEngine>();
        return services;
    }
}

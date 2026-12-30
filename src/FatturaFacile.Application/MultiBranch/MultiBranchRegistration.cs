// <copyright file="MultiBranchRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Registers the services of the multi-branch module.</summary>
public static class MultiBranchRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddMultiBranch(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<MultiBranchJurisdiction>();
        _ = services.AddScoped<BranchRecords>();
        _ = services.AddScoped<BranchViews>();
        _ = services.AddScoped<BranchReferences>();
        _ = services.AddScoped<BranchAssignmentViews>();
        _ = services.AddScoped<SequenceRecords>();
        _ = services.AddScoped<SequenceViews>();
        _ = services.AddScoped<BranchNumberAllocator>();
        _ = services.AddScoped<InternalTransferViews>();
        _ = services.AddScoped<GeoPriceListViews>();
        _ = services.AddScoped<GeoPriceOverrideWriter>();
        _ = services.AddScoped<GeoPriceCurrencyConverter>();
        return services;
    }
}

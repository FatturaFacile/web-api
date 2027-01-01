// <copyright file="InventoryOptimizationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The inventory optimization registration.</summary>
public static class InventoryOptimizationRegistration
{
    /// <summary>Runs the add inventory optimization operation.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The result.</returns>
    public static IServiceCollection AddInventoryOptimization(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<OptimizationData>();
        _ = services.AddScoped<OptimizationPolicyStore>();
        _ = services.AddScoped<OptimizationRunner>();
        _ = services.AddScoped<ClassificationReader>();
        _ = services.AddScoped<LatestCalculations>();
        _ = services.AddScoped<WarehouseNames>();
        _ = services.AddScoped<CurrencyReader>();
        _ = services.AddScoped<TransferApprover>();
        _ = services.AddScoped<RequisitionDrafter>();
        _ = services.AddScoped<ConsortiumViews>();
        _ = services.AddScoped<ConsortiumDemandCollector>();
        return services;
    }
}

// <copyright file="ManufacturingCostingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Reports;
using FatturaFacile.Application.ManufacturingCosting.Rollup;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.ManufacturingCosting.Versions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.ManufacturingCosting;

/// <summary>Registers the services of manufacturing costing.</summary>
public static class ManufacturingCostingRegistration
{
    /// <summary>Adds the services; the production structure and orders have no data until the manufacturing module replaces the default source.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddManufacturingCosting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IProductionStructureSource, NoProductionStructureSource>();
        services.TryAddScoped<IProductionOrderSource, NoProductionOrderSource>();
        _ = services.AddScoped<CostingApprovalAccess>();
        _ = services.AddScoped<CostLedgerService>();
        _ = services.AddScoped<SettlementPlanner>();
        _ = services.AddScoped<SettlementRecorder>();
        _ = services.AddScoped<CostingReportBuilder>();
        _ = services.AddScoped<StandardCostRollupEngine>();
        _ = services.AddScoped<RollupVersionStore>();
        _ = services.AddScoped<RollupRunner>();
        return services;
    }
}

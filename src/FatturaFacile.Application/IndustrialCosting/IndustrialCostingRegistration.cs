// <copyright file="IndustrialCostingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Abc;
using FatturaFacile.Application.IndustrialCosting.Reports;
using FatturaFacile.Application.IndustrialCosting.Runs;
using FatturaFacile.Application.IndustrialCosting.Wip;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.IndustrialCosting;

/// <summary>Registers the services of the industrial cost accounting.</summary>
public static class IndustrialCostingRegistration
{
    /// <summary>Adds the industrial costing services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddIndustrialCosting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<LedgerCostReader>();
        _ = services.AddScoped<AllocationRunBuilder>();
        _ = services.AddScoped<AllocationRunPresenter>();
        _ = services.AddScoped<ReportRunFinder>();
        _ = services.AddScoped<ActivityPoolReferences>();
        _ = services.AddScoped<WipValuationExporter>();
        return services;
    }
}

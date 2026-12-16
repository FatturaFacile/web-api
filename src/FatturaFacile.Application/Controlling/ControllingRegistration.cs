// <copyright file="ControllingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Allocations;
using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.Controlling.Kpis;
using FatturaFacile.Application.Controlling.Margins;
using FatturaFacile.Application.Controlling.Variance;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Controlling;

/// <summary>Registers the services of the controlling module.</summary>
public static class ControllingRegistration
{
    /// <summary>Adds the controlling services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddControlling(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ControllingLookups>();
        _ = services.AddScoped<SnapshotComputer>();
        _ = services.AddScoped<AllocationPlanner>();
        _ = services.AddScoped<AllocationRunAccess>();
        _ = services.AddScoped<MarginOverheadSynchronizer>();
        _ = services.AddScoped<MarginLabels>();
        _ = services.AddScoped<MarginReader>();
        _ = services.AddScoped<MarginExplorer>();
        _ = services.AddScoped<BudgetPlanStore>();
        _ = services.AddScoped<LedgerActuals>();
        _ = services.AddScoped<BudgetApprovalAccess>();
        _ = services.AddScoped<PlanBaselineReader>();
        _ = services.AddScoped<VarianceReader>();
        return services;
    }
}

// <copyright file="AnalyticalAccountingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Drivers;
using FatturaFacile.Application.AnalyticalAccounting.Reports;
using FatturaFacile.Application.AnalyticalAccounting.Runs;
using FatturaFacile.Application.AnalyticalAccounting.Schedules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.AnalyticalAccounting;

/// <summary>Registers the services of the analytical accounting module (Mod 018).</summary>
public static class AnalyticalAccountingRegistration
{
    /// <summary>Adds the analytical accounting services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddAnalyticalAccounting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CenterLookups>();
        _ = services.AddScoped<CenterUsage>();
        _ = services.AddScoped<ConsolidatedPeriods>();
        _ = services.AddScoped<DriverLookups>();
        _ = services.AddScoped<ScheduleLookups>();
        _ = services.AddScoped<RunCalculator>();
        _ = services.AddScoped<RunSnapshotWriter>();
        _ = services.AddScoped<RunTrace>();
        _ = services.AddScoped<ReportLedger>();
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ICenterUsageSource, EntryLineCenterUsage>());
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ICenterUsageSource, ScheduleStepCenterUsage>());
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ICenterUsageSource, RunAllocationCenterUsage>());
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IConsolidatedPeriodSource, ConsolidatedRunPeriods>());
        return services;
    }
}

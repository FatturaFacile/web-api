// <copyright file="AnalyticalAccountingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Drivers;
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
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ICenterUsageSource, EntryLineCenterUsage>());
        return services;
    }
}

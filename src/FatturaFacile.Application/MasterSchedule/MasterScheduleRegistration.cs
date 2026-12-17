// <copyright file="MasterScheduleRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.MasterSchedule;

/// <summary>Registers the master production schedule services.</summary>
public static class MasterScheduleRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddMasterSchedule(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<MpsStore>();
        _ = services.AddScoped<MpsWorkingDays>();
        _ = services.AddScoped<MpsBucketSync>();
        _ = services.AddScoped<MpsCapacityReader>();
        _ = services.AddScoped<MpsRecalculator>();
        _ = services.AddScoped<MpsItemSources>();
        _ = services.AddScoped<MpsReleaseValidator>();
        _ = services.AddScoped<MpsRccpReader>();
        _ = services.AddScoped<MpsLineWriter>();
        return services;
    }
}

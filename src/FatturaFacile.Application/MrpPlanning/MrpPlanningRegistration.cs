// <copyright file="MrpPlanningRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.MrpPlanning;

/// <summary>Registers the MRP services.</summary>
public static class MrpPlanningRegistration
{
    /// <summary>Adds the services of the MRP module.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddMrpPlanning(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<MrpStockReader>();
        _ = services.AddScoped<MrpOpenOrderReader>();
        _ = services.AddScoped<MrpCalendarReader>();
        _ = services.AddScoped<MrpSnapshotLoader>();
        _ = services.AddScoped<MrpPlanStore>();
        _ = services.AddScoped<MrpReleaser>();
        services.TryAddScoped<IMrpMasterScheduleSource, EmptyMrpMasterScheduleSource>();
        return services;
    }
}

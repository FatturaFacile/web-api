// <copyright file="ShiftPlanningRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Registers the services of shift planning.</summary>
public static class ShiftPlanningRegistration
{
    /// <summary>Adds the actors, the compliance engine and the presenter of shift planning.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, to chain calls.</returns>
    public static IServiceCollection AddShiftPlanning(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RosterActors>();
        _ = services.AddScoped<RosterEmployeeDirectory>();
        _ = services.AddScoped<RosterAbsenceSource>();
        _ = services.AddScoped<RosterComplianceValidator>();
        _ = services.AddScoped<RosterAssignmentWriter>();
        _ = services.AddScoped<RosterPresenter>();
        _ = services.AddScoped<RosterSwapChecker>();
        return services;
    }
}

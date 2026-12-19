// <copyright file="LeaveManagementRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Registers the services of the leave management module.</summary>
public static class LeaveManagementRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddLeaveManagement(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<LmActors>();
        _ = services.AddScoped<LmApprovalAuthority>();
        _ = services.AddScoped<LmHolidayMap>();
        _ = services.AddScoped<LmSecrets>();
        _ = services.AddScoped<LmStaffing>();
        _ = services.AddScoped<LmRequestBook>();
        _ = services.AddScoped<LmRequestViews>();
        _ = services.AddScoped<LmApprovalDesk>();
        return services;
    }
}

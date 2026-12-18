// <copyright file="AttendanceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Timesheets;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Attendance;

/// <summary>Registers the services of the attendance module.</summary>
public static class AttendanceRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddAttendance(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AttendanceSettings>();
        _ = services.AddScoped<AttendanceProfiles>();
        _ = services.AddScoped<AttendancePunches>();
        _ = services.AddScoped<AttendanceViews>();
        _ = services.AddScoped<GeofenceSiteBook>();
        _ = services.AddScoped<AttendanceDirectory>();
        _ = services.AddScoped<AttendanceHolidays>();
        _ = services.AddScoped<AttendanceAbsences>();
        _ = services.AddScoped<AttendanceTimeBank>();
        _ = services.AddScoped<AttendanceSummary>();
        _ = services.AddScoped<AttendanceEvaluation>();
        _ = services.AddScoped<AttendanceManualPunches>();
        _ = services.AddScoped<AttendanceProfileWriter>();
        _ = services.AddScoped<AttendanceReports>();
        _ = services.AddScoped<AttReportRenderer>();
        _ = services.AddScoped<AttendanceTerminals>();
        _ = services.AddScoped<IAttendanceHoursSource, AttendanceClockHoursSource>();
        return services;
    }
}

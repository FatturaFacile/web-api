// <copyright file="PayrollTeleworkSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the teleworking ledger tests: rows are written straight to the database.</summary>
public static class PayrollTeleworkSupport
{
    /// <summary>Adds clock-in records for the user of an employee; the employee gets a user when it has none.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="days">The day, the minutes worked and the work location.</param>
    /// <returns>A task.</returns>
    public static Task SeedClockedDaysAsync(this ApiFactory factory, Guid tenantId, Guid employeeId, params (string Date, int Minutes, string? Location)[] days)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var employee = await db.Set<Employee>().IgnoreQueryFilters().SingleAsync(e => e.Id == employeeId);
            employee.UserId ??= Guid.NewGuid();
            foreach (var (date, minutes, location) in days)
            {
                var row = new DailyTimeRecord { UserId = employee.UserId.Value, WorkDate = Day(date), WorkedMinutes = minutes, WorkLocation = location };
                row.AssignTenant(tenantId);
                _ = db.Set<DailyTimeRecord>().Add(row);
            }

            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds remote work days of the human resources module.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="days">The day and the part of the day.</param>
    /// <returns>A task.</returns>
    public static Task SeedRemoteDaysAsync(this ApiFactory factory, Guid tenantId, Guid employeeId, params (string Date, decimal Fraction)[] days)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            foreach (var (date, fraction) in days)
            {
                var row = new RemoteWorkLog { EmployeeId = employeeId, WorkDate = Day(date), DayFraction = fraction };
                row.AssignTenant(tenantId);
                _ = db.Set<RemoteWorkLog>().Add(row);
            }

            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Gets consecutive weekdays of a year as teleworking days.</summary>
    /// <param name="first">The first day, a weekday.</param>
    /// <param name="count">The number of days.</param>
    /// <returns>The days, for <see cref="PayrollTestSupport.SeedWorkLogsAsync"/>.</returns>
    public static (string Date, string Location, decimal Fraction)[] RemoteWeekdays(string first, int count)
    {
        var days = new List<(string, string, decimal)>();
        var day = Day(first);
        while (days.Count < count)
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                days.Add((day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), PayrollFrontierWorkLocations.ItalyRemote, 1m));
            }

            day = day.AddDays(1);
        }

        return [.. days];
    }

    /// <summary>Reads the work location ledger of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="employeeId">The employee.</param>
    /// <returns>The days.</returns>
    public static Task<IReadOnlyList<PayrollFrontierWorkLog>> ReadWorkLogsAsync(this ApiFactory factory, Guid employeeId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PayrollFrontierWorkLog>>(async db => await db.Set<PayrollFrontierWorkLog>().IgnoreQueryFilters().AsNoTracking().Where(l => l.EmployeeId == employeeId).OrderBy(l => l.WorkDate).ToListAsync());
    }

    /// <summary>Reads the teleworking notices of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="employeeId">The employee.</param>
    /// <returns>The notices.</returns>
    public static Task<IReadOnlyList<PayrollFrontierNotice>> ReadNoticesAsync(this ApiFactory factory, Guid employeeId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PayrollFrontierNotice>>(async db => await db.Set<PayrollFrontierNotice>().IgnoreQueryFilters().AsNoTracking().Where(n => n.EmployeeId == employeeId).ToListAsync());
    }

    private static DateOnly Day(string text) => DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}

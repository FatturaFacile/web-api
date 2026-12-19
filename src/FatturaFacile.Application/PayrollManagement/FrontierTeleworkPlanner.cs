// <copyright file="FrontierTeleworkPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks a planned period of teleworking from Italy against the threshold of the year.</summary>
/// <param name="telework">The teleworking ledger.</param>
/// <param name="frontier">The frontier profiles.</param>
public sealed class FrontierTeleworkPlanner(FrontierTelework telework, FrontierProfiles frontier)
{
    /// <summary>Works out the teleworking position of the year with a planned period added.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day, in the year of the first.</param>
    /// <param name="includeWeekends">Whether Saturdays and Sundays count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check.</returns>
    public Task<FrontierTeleworkRequestCheckDto> CheckAsync(Employee employee, DateOnly start, DateOnly end, bool includeWeekends, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return CheckCoreAsync(employee, start, end, includeWeekends, cancellationToken);
    }

    private async Task<FrontierTeleworkRequestCheckDto> CheckCoreAsync(Employee employee, DateOnly start, DateOnly end, bool includeWeekends, CancellationToken cancellationToken)
    {
        var year = start.Year;
        var rules = frontier.RulesOf(year);
        var rows = await telework.YearLogsAsync(employee.Id, year, cancellationToken).ConfigureAwait(false);
        var current = FrontierTelework.Summarize(employee, year, rows, rules);
        var leave = rows.Where(row => string.Equals(row.Location, PayrollFrontierWorkLocations.LeaveHoliday, StringComparison.Ordinal)).Select(row => row.WorkDate).ToHashSet();
        var requested = new List<DateOnly>();
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            var weekend = day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var employed = day >= employee.HireDate && (employee.TerminationDate is not { } last || day <= last);
            if ((includeWeekends || !weekend) && employed && !leave.Contains(day))
            {
                requested.Add(day);
            }
        }

        var planned = requested.ToHashSet();
        List<FrontierWorkEntry> entries = [.. rows.Where(row => !planned.Contains(row.WorkDate)).Select(row => new FrontierWorkEntry(row.WorkDate, row.Location, row.DayFraction))];
        entries.AddRange(requested.Select(day => new FrontierWorkEntry(day, PayrollFrontierWorkLocations.ItalyRemote, 1m)));
        var projected = TeleworkThresholdMonitor.Summarize(year, employee.HireDate, employee.TerminationDate, employee.FteRatio, entries, rules);
        return new FrontierTeleworkRequestCheckDto
        {
            EmployeeId = employee.Id,
            Year = year,
            StartDate = start,
            EndDate = end,
            IncludeWeekends = includeWeekends,
            RequestedDays = requested.Count,
            Allowed = !string.Equals(projected.Level, FrontierTeleworkLevels.Breach, StringComparison.Ordinal),
            Level = projected.Level,
            Current = current,
            Projected = projected,
        };
    }
}

// <copyright file="FrontierWorkLogs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads, writes and imports the work location ledger of the cross-border employees.</summary>
/// <param name="logs">The work location ledger.</param>
/// <param name="records">The daily time records.</param>
/// <param name="remote">The remote work days of the human resources module.</param>
/// <param name="frontier">The frontier profiles.</param>
public sealed class FrontierWorkLogs(
    IRepository<PayrollFrontierWorkLog> logs,
    IRepository<DailyTimeRecord> records,
    IRepository<RemoteWorkLog> remote,
    FrontierProfiles frontier)
{
    private const int FullDayMinutes = 360;
    private const int HalfDayMinutes = 180;

    /// <summary>Lists the days of a worker in a year.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days.</returns>
    public Task<IReadOnlyList<PayrollFrontierWorkLog>> YearAsync(Guid employeeId, int year, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        return logs.ListAsync(l => l.EmployeeId == employeeId && l.WorkDate >= first && l.WorkDate <= last, cancellationToken);
    }

    /// <summary>Presents the days of a worker with the teleworking position they lead to.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="rows">The days.</param>
    /// <returns>The ledger.</returns>
    public FrontierTeleworkLogsDto Present(Employee employee, int year, IEnumerable<PayrollFrontierWorkLog> rows)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(rows);
        var ordered = rows.OrderBy(row => row.WorkDate).ToList();
        return new FrontierTeleworkLogsDto
        {
            EmployeeId = employee.Id,
            EmployeeName = employee.FullName,
            Year = year,
            Logs = [.. ordered.Select(ToDto)],
            Summary = FrontierTelework.Summarize(employee, year, ordered, frontier.RulesOf(year)),
        };
    }

    /// <summary>Saves days typed in by a user: a day that is logged is replaced, the other days stay.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="inputs">The days.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger of the year.</returns>
    public Task<FrontierTeleworkLogsDto> SaveAsync(Employee employee, int year, IReadOnlyList<FrontierWorkLogInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(inputs);
        return SaveCoreAsync(employee, year, inputs, cancellationToken);
    }

    /// <summary>Imports the clock-in records and the remote days of the human resources module; the days typed in by a user are kept.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<FrontierImportResultDto> ImportAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return ImportCoreAsync(employee, year, cancellationToken);
    }

    private static FrontierWorkLogDto ToDto(PayrollFrontierWorkLog row) => new()
    {
        Id = row.Id,
        WorkDate = row.WorkDate,
        Location = row.Location,
        DayFraction = (double)row.DayFraction,
        Source = row.Source,
        Note = row.Note,
    };

    private static decimal FractionOf(int minutes) => minutes switch
    {
        >= FullDayMinutes => 1m,
        >= HalfDayMinutes => 0.5m,
        _ => 0.25m,
    };

    private async Task<FrontierTeleworkLogsDto> SaveCoreAsync(Employee employee, int year, IReadOnlyList<FrontierWorkLogInput> inputs, CancellationToken cancellationToken)
    {
        var rows = (await YearAsync(employee.Id, year, cancellationToken).ConfigureAwait(false)).ToDictionary(row => row.WorkDate);
        foreach (var input in inputs)
        {
            var day = input.WorkDate.Value!.Value;
            var existing = rows.GetValueOrDefault(day);
            var row = existing ?? new PayrollFrontierWorkLog { EmployeeId = employee.Id, WorkDate = day };
            row.Location = input.Location.Value!;
            row.DayFraction = input.DayFraction.Value ?? 1m;
            row.Note = input.Note.Value;
            row.Source = PayrollFrontierSources.Manual;
            if (existing is null)
            {
                await logs.AddAsync(row, cancellationToken).ConfigureAwait(false);
                rows[day] = row;
            }
            else
            {
                logs.Update(row);
            }
        }

        return Present(employee, year, rows.Values);
    }

    private async Task<FrontierImportResultDto> ImportCoreAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var candidates = new Dictionary<DateOnly, (string Location, decimal Fraction)>();
        if (employee.UserId is { } userId)
        {
            var clocked = await records.ListAsync(r => r.UserId == userId && r.WorkDate >= first && r.WorkDate <= last && r.WorkedMinutes > 0, cancellationToken).ConfigureAwait(false);
            foreach (var day in clocked.GroupBy(r => r.WorkDate))
            {
                var main = day.OrderByDescending(r => r.WorkedMinutes).First();
                var location = WorkLocations.IsHomeBased(main.WorkLocation) ? PayrollFrontierWorkLocations.ItalyRemote : PayrollFrontierWorkLocations.SwissOffice;
                candidates[day.Key] = (location, FractionOf(day.Sum(r => r.WorkedMinutes)));
            }
        }

        var employeeId = employee.Id;
        var homeDays = await remote.ListAsync(r => r.EmployeeId == employeeId && r.WorkDate >= first && r.WorkDate <= last, cancellationToken).ConfigureAwait(false);
        foreach (var day in homeDays)
        {
            candidates[day.WorkDate] = (PayrollFrontierWorkLocations.ItalyRemote, Math.Clamp(day.DayFraction, 0.25m, 1m));
        }

        var rows = (await YearAsync(employee.Id, year, cancellationToken).ConfigureAwait(false)).ToDictionary(row => row.WorkDate);
        var created = 0;
        var updated = 0;
        var skipped = 0;
        foreach (var (day, (location, fraction)) in candidates.OrderBy(pair => pair.Key))
        {
            if (!rows.TryGetValue(day, out var existing))
            {
                var row = new PayrollFrontierWorkLog { EmployeeId = employee.Id, WorkDate = day, Location = location, DayFraction = fraction, Source = PayrollFrontierSources.Attendance };
                await logs.AddAsync(row, cancellationToken).ConfigureAwait(false);
                rows[day] = row;
                created++;
            }
            else if (string.Equals(existing.Source, PayrollFrontierSources.Manual, StringComparison.Ordinal))
            {
                skipped++;
            }
            else if (!string.Equals(existing.Location, location, StringComparison.Ordinal) || existing.DayFraction != fraction)
            {
                existing.Location = location;
                existing.DayFraction = fraction;
                logs.Update(existing);
                updated++;
            }
        }

        return new FrontierImportResultDto { Created = created, Updated = updated, Skipped = skipped, Ledger = Present(employee, year, rows.Values) };
    }
}

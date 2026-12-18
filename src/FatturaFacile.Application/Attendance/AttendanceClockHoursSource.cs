// <copyright file="AttendanceClockHoursSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>The clocked hours of the time clock, compared with the project hours: the punches plus the daily durations.</summary>
/// <param name="events">The clock events.</param>
/// <param name="days">The daily records.</param>
public sealed class AttendanceClockHoursSource(IRepository<ClockEvent> events, IRepository<DailyTimeRecord> days) : IAttendanceHoursSource
{
    private const int MinutesPerHour = 60;

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<DateOnly, decimal>> ClockedHoursAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        ReadAsync(userId, from, to, cancellationToken);

    private async Task<IReadOnlyDictionary<DateOnly, decimal>> ReadAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        // A shift that started the evening before belongs to the day of its clock in, so one day on each side is read.
        var start = TimeClock.StartOfDayUtc(from.AddDays(-1));
        var end = TimeClock.StartOfDayUtc(to.AddDays(2));
        var punches = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= start && e.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var minutes = AttendanceDays.Walk(punches)
            .Where(f => f.Day >= from && f.Day <= to && f.WorkedMinutes > 0)
            .ToDictionary(f => f.Day, f => f.WorkedMinutes);
        var records = await days.ListAsync(d => d.UserId == userId && d.WorkDate >= from && d.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        foreach (var record in records.Where(r => r.WorkedMinutes > 0 && !minutes.ContainsKey(r.WorkDate)))
        {
            minutes[record.WorkDate] = record.WorkedMinutes;
        }

        return minutes.ToDictionary(pair => pair.Key, pair => Math.Round(pair.Value / (decimal)MinutesPerHour, 2, MidpointRounding.AwayFromZero));
    }
}

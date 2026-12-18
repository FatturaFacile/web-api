// <copyright file="AttendanceViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>Builds the responses of the time clock.</summary>
/// <param name="events">The clock events.</param>
/// <param name="timeViews">The views of the working time.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AttendanceViews(IRepository<ClockEvent> events, TimeViews timeViews, IMapper mapper)
{
    /// <summary>Builds the result of a punch.</summary>
    /// <param name="recorded">The punch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<AttPunchResultDto> PunchAsync(AttPunchRecorded recorded, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recorded);
        return PunchCoreAsync(recorded, cancellationToken);
    }

    /// <summary>Adds up the day of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="day">The local day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals.</returns>
    public async Task<AttDayTotalsDto> DayAsync(Guid userId, DateOnly day, CancellationToken cancellationToken)
    {
        var start = TimeClock.StartOfDayUtc(day.AddDays(-1));
        var end = TimeClock.StartOfDayUtc(day.AddDays(2));
        var rows = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= start && e.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        var figures = AttendanceDays.Walk(rows).FirstOrDefault(f => f.Day == day);
        return new AttDayTotalsDto
        {
            WorkDate = day.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            WorkedMinutes = figures?.WorkedMinutes ?? 0,
            BreakMinutes = figures?.BreakMinutes ?? 0,
            State = figures?.State ?? AttendanceDays.ClockedOut,
            Open = figures?.IsOpen ?? false,
        };
    }

    /// <summary>Shows a site.</summary>
    /// <param name="row">The site.</param>
    /// <returns>The view.</returns>
    public AttSiteDto Site(AttGeofenceSite row) => mapper.Map<AttSiteDto>(row);

    /// <summary>Shows a configuration.</summary>
    /// <param name="row">The configuration.</param>
    /// <param name="isDefault">Whether it was never saved.</param>
    /// <returns>The view.</returns>
    public AttSettingDto Setting(AttSetting row, bool isDefault) => mapper.Map<AttSettingDto>(row) with { IsDefault = isDefault, Id = isDefault ? null : row?.Id };

    /// <summary>Shows a clock event.</summary>
    /// <param name="value">The event.</param>
    /// <returns>The view.</returns>
    public ClockEventDto Event(ClockEvent value) => timeViews.View(value);

    private async Task<AttPunchResultDto> PunchCoreAsync(AttPunchRecorded recorded, CancellationToken cancellationToken) => new()
    {
        Event = timeViews.View(recorded.Event),
        Attendance = mapper.Map<AttClockDetailDto>(recorded.Detail),
        Duplicate = recorded.Duplicate,
        Day = await DayAsync(recorded.Detail.UserId, recorded.Detail.WorkDate, cancellationToken).ConfigureAwait(false),
    };
}

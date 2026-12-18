// <copyright file="TimeRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>
/// Writes the working time records: every insertion, correction and deletion goes to the history in the same unit of
/// work, with the values before and after, the author and the reason. Nothing is removed from the database.
/// </summary>
/// <param name="events">The clock events.</param>
/// <param name="days">The daily records.</param>
/// <param name="profiles">The recording profiles.</param>
/// <param name="periods">The guard of the closed months.</param>
/// <param name="history">The history.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
public sealed class TimeRecorder(
    IRepository<ClockEvent> events,
    IRepository<DailyTimeRecord> days,
    IRepository<TimeProfile> profiles,
    TimePeriods periods,
    TimeHistory history,
    TimeActors actors,
    TimeProvider clock)
{
    private const string StateOff = "Off";

    private const string StateWorking = "Working";

    private const string StateOnBreak = "OnBreak";

    private const string EventEntity = "TimeClockEvent";

    private const string DayEntity = "TimeDailyRecord";

    private const string AmendedReason = "amended";

    /// <summary>The employee clocks now: the sequence entry, (break start, break end)*, exit is enforced.</summary>
    /// <param name="userId">The user who clocks.</param>
    /// <param name="input">The event.</param>
    /// <param name="gps">The position, kept only with the consent of the employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded event.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The event does not follow the state of the clock.</exception>
    public Task<ClockEvent> ClockAsync(Guid userId, TimeEventInput input, GpsPoint? gps, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ClockCoreAsync(userId, input, gps, cancellationToken);
    }

    /// <summary>A manager enters an event for the past or for another employee: the sequence is not enforced.</summary>
    /// <param name="userId">The user the event belongs to.</param>
    /// <param name="occurredAt">The instant, in UTC.</param>
    /// <param name="input">The event.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded event.</returns>
    public Task<ClockEvent> RecordAsync(Guid userId, DateTime occurredAt, TimeEventInput input, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return StoreAsync(userId, occurredAt, input, reason, gps: null, cancellationToken);
    }

    /// <summary>
    /// Append-only correction: voids the original (reason "amended") and creates a replacement linked to it, so the
    /// original stays in the history (CJEU C-55/18).
    /// </summary>
    /// <param name="original">The event to correct.</param>
    /// <param name="correction">What changes.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The replacement.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The event was already deleted or replaced.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">A month involved is closed.</exception>
    public Task<ClockEvent> CorrectAsync(ClockEvent original, EventCorrection correction, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(original);
        ArgumentNullException.ThrowIfNull(correction);
        return CorrectCoreAsync(original, correction, reason, cancellationToken);
    }

    /// <summary>The event stays in the database with who deleted it and why.</summary>
    /// <param name="target">The event.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The month is closed.</exception>
    public Task DeleteAsync(ClockEvent target, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        return DeleteCoreAsync(target, reason, cancellationToken);
    }

    /// <summary>Creates or corrects the record of a day: changing an existing day needs a reason.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="day">The local day.</param>
    /// <param name="values">The values.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The month is closed.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The day exists and no reason was given.</exception>
    public Task<DailyTimeRecord> SaveDayAsync(Guid userId, DateOnly day, DailyValues values, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(values);
        return SaveDayCoreAsync(userId, day, values, reason, cancellationToken);
    }

    private static void Apply(DailyTimeRecord record, DailyValues values)
    {
        record.WorkedMinutes = values.WorkedMinutes;
        record.StartTime = values.StartTime;
        record.EndTime = values.EndTime;
        record.Note = values.Note;
        if (values.WorkLocation.HasValue)
        {
            record.WorkLocation = values.WorkLocation.Value;
            record.WorkLocationNote = values.WorkLocationNote.Or(fallback: null);
        }
    }

    private static bool IsAllowed(string state, string eventType) => state switch
    {
        StateOff => string.Equals(eventType, ClockEventTypes.In, StringComparison.Ordinal),
        StateWorking => string.Equals(eventType, ClockEventTypes.Out, StringComparison.Ordinal) || string.Equals(eventType, ClockEventTypes.BreakStart, StringComparison.Ordinal),
        StateOnBreak => string.Equals(eventType, ClockEventTypes.BreakEnd, StringComparison.Ordinal) || string.Equals(eventType, ClockEventTypes.Out, StringComparison.Ordinal),
        _ => false,
    };

    private static string StateOf(ClockEvent? last) => last switch
    {
        null => StateOff,
        _ when ClockEventTypes.StartsWork(last.EventType) => StateWorking,
        _ when string.Equals(last.EventType, ClockEventTypes.BreakStart, StringComparison.Ordinal) => StateOnBreak,
        _ => StateOff,
    };

    private static Dictionary<string, object?> AuditValues(ClockEvent value)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["occurred_at"] = TimeClock.Format(value.OccurredAt),
            ["event_type"] = value.EventType,
            ["source"] = value.Source,
            ["note"] = value.Note,
            ["source_device"] = value.SourceDevice,
            ["amended_from_id"] = value.AmendedFromId?.ToString("D"),
            ["has_gps"] = value.GpsLat is not null,
        };
        if (value.WorkLocation is not null)
        {
            values["work_location"] = value.WorkLocation;
            values["work_location_note"] = value.WorkLocationNote;
        }

        return values;
    }

    private static Dictionary<string, object?> AuditValues(DailyTimeRecord value)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["work_date"] = value.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["worked_minutes"] = value.WorkedMinutes,
            ["start_time"] = value.StartTime is { } start ? TimeClock.Format(start) : null,
            ["end_time"] = value.EndTime is { } end ? TimeClock.Format(end) : null,
            ["note"] = value.Note,
        };
        if (value.WorkLocation is not null)
        {
            values["work_location"] = value.WorkLocation;
            values["work_location_note"] = value.WorkLocationNote;
        }

        return values;
    }

    private async Task<ClockEvent> ClockCoreAsync(Guid userId, TimeEventInput input, GpsPoint? gps, CancellationToken cancellationToken)
    {
        var now = TimeClock.StartOfMinute(clock.GetUtcNow().UtcDateTime);
        var state = await StateAsync(userId, now, cancellationToken).ConfigureAwait(false);
        return IsAllowed(state, input.EventType)
            ? await StoreAsync(userId, now, input, reason: null, gps, cancellationToken).ConfigureAwait(false)
            : throw HrErrors.TimeInvalidInState(state);
    }

    private async Task<ClockEvent> CorrectCoreAsync(ClockEvent original, EventCorrection correction, string reason, CancellationToken cancellationToken)
    {
        if (original.IsVoided)
        {
            throw HrErrors.TimeEventVoided();
        }

        await periods.AssertOpenAsync(original.OccurredAt, cancellationToken).ConfigureAwait(false);
        if (correction.OccurredAt is { } moved)
        {
            await periods.AssertOpenAsync(moved, cancellationToken).ConfigureAwait(false);
        }

        var before = AuditValues(original);
        Void(original, AmendedReason);
        events.Update(original);

        var locationSent = correction.WorkLocation.HasValue;
        var replacement = new ClockEvent
        {
            UserId = original.UserId,
            OccurredAt = correction.OccurredAt ?? original.OccurredAt,
            EventType = correction.EventType ?? original.EventType,
            Source = correction.Source,
            Note = correction.Note.HasValue ? correction.Note.Value : original.Note,
            WorkLocation = locationSent ? correction.WorkLocation.Value : original.WorkLocation,
            WorkLocationNote = locationSent ? correction.WorkLocationNote.Or(fallback: null) : original.WorkLocationNote,
            AmendedFromId = original.Id,
        };
        await events.AddAsync(replacement, cancellationToken).ConfigureAwait(false);
        await history.AppendAsync(new TimeAuditDraft(original.UserId, EventEntity, replacement.Id, TimeAuditRecord.Amended, before, AuditValues(replacement), reason), cancellationToken).ConfigureAwait(false);
        return replacement;
    }

    private async Task DeleteCoreAsync(ClockEvent target, string reason, CancellationToken cancellationToken)
    {
        await periods.AssertOpenAsync(target.OccurredAt, cancellationToken).ConfigureAwait(false);
        var before = AuditValues(target);
        Void(target, reason);
        events.Update(target);
        await history.AppendAsync(new TimeAuditDraft(target.UserId, EventEntity, target.Id, TimeAuditRecord.Deleted, before, After: null, reason), cancellationToken).ConfigureAwait(false);
    }

    private async Task<DailyTimeRecord> SaveDayCoreAsync(Guid userId, DateOnly day, DailyValues values, string? reason, CancellationToken cancellationToken)
    {
        await periods.AssertDayOpenAsync(day, cancellationToken).ConfigureAwait(false);
        var record = (await days.ListAsync(x => x.UserId == userId && x.WorkDate == day, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (record is null)
        {
            record = new DailyTimeRecord { UserId = userId, WorkDate = day };
            Apply(record, values);
            await days.AddAsync(record, cancellationToken).ConfigureAwait(false);
            await history.AppendAsync(new TimeAuditDraft(userId, DayEntity, record.Id, TimeAuditRecord.Created, Before: null, AuditValues(record), reason), cancellationToken).ConfigureAwait(false);
            return record;
        }

        if (reason is null)
        {
            throw HrErrors.TimeCorrectionReasonRequired();
        }

        var before = AuditValues(record);
        Apply(record, values);
        days.Update(record);
        await history.AppendAsync(new TimeAuditDraft(userId, DayEntity, record.Id, TimeAuditRecord.Modified, before, AuditValues(record), reason), cancellationToken).ConfigureAwait(false);
        return record;
    }

    private async Task<ClockEvent> StoreAsync(Guid userId, DateTime occurredAt, TimeEventInput input, string? reason, GpsPoint? gps, CancellationToken cancellationToken)
    {
        await periods.AssertOpenAsync(occurredAt, cancellationToken).ConfigureAwait(false);

        // A position taken at home would reveal the private home of the employee: never stored for home based work.
        var position = WorkLocations.IsHomeBased(input.WorkLocation) ? null : await ResolveGpsAsync(userId, gps, cancellationToken).ConfigureAwait(false);
        var created = new ClockEvent
        {
            UserId = userId,
            OccurredAt = occurredAt,
            EventType = input.EventType,
            Source = input.Source,
            Note = input.Note,
            WorkLocation = input.WorkLocation,
            WorkLocationNote = input.WorkLocation is null ? null : input.WorkLocationNote,
            GpsLat = position?.Lat,
            GpsLng = position?.Lng,
            GeolocationConsentAt = position is null ? null : clock.GetUtcNow().UtcDateTime,
        };
        await events.AddAsync(created, cancellationToken).ConfigureAwait(false);
        await history.AppendAsync(new TimeAuditDraft(userId, EventEntity, created.Id, TimeAuditRecord.Created, Before: null, AuditValues(created), reason), cancellationToken).ConfigureAwait(false);
        return created;
    }

    /// <summary>The position is stored only when the profile allows geolocation and the privacy notice was acknowledged.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="gps">The position taken.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position to store, or null.</returns>
    private async Task<GpsPoint?> ResolveGpsAsync(Guid userId, GpsPoint? gps, CancellationToken cancellationToken)
    {
        if (gps is null)
        {
            return null;
        }

        var profile = (await profiles.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return profile is { GeolocationEnabled: true, PrivacyNoticeAcknowledgedAt: not null } ? gps : null;
    }

    private async Task<string> StateAsync(Guid userId, DateTime now, CancellationToken cancellationToken)
    {
        var since = TimeClock.StartOfDayUtc(TimeClock.LocalDay(now).AddDays(-1));
        var recent = await events.ListAsync(x => x.UserId == userId && x.VoidedAt == null && x.OccurredAt >= since, cancellationToken).ConfigureAwait(false);
        return StateOf(recent.OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).FirstOrDefault());
    }

    private void Void(ClockEvent target, string reason)
    {
        target.VoidedAt = clock.GetUtcNow().UtcDateTime;
        target.VoidedByUserId = actors.RequireUserId();
        target.VoidReason = reason;
    }
}

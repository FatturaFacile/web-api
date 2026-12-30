// <copyright file="AttendanceManualPunches.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Writes a punch that the personnel office entered or approved through the same log as every other punch: it is flagged as a manual
/// correction, carries the mandatory reason in the history, and keeps the sequence of the shift. The days are evaluated by the caller.
/// </summary>
/// <param name="recorder">The writer of the working time.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="sheets">The timesheets.</param>
/// <param name="clock">The clock.</param>
public sealed class AttendanceManualPunches(
    TimeRecorder recorder,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    IRepository<AttTimesheet> sheets,
    TimeProvider clock)
{
    private const int FutureToleranceMinutes = 5;
    private const int LookBackDays = 2;
    private const string ManualDevice = "manual";

    /// <summary>Reads the state of the shift after the last punch.</summary>
    /// <param name="last">The last punch, null when there is none.</param>
    /// <returns>Off, Working or OnBreak.</returns>
    public static string StateOf(ClockEvent? last) => last switch
    {
        null => "Off",
        _ when ClockEventTypes.StartsWork(last.EventType) => "Working",
        _ when string.Equals(last.EventType, ClockEventTypes.BreakStart, StringComparison.Ordinal) => "OnBreak",
        _ => "Off",
    };

    /// <summary>Tells whether a punch fits the state of the shift.</summary>
    /// <param name="state">The state, Off, Working or OnBreak.</param>
    /// <param name="eventType">The event type of the working time.</param>
    /// <returns>True when the punch may follow.</returns>
    public static bool IsAllowed(string state, string eventType) => state switch
    {
        "Off" => string.Equals(eventType, ClockEventTypes.In, StringComparison.Ordinal),
        "Working" => string.Equals(eventType, ClockEventTypes.Out, StringComparison.Ordinal) || string.Equals(eventType, ClockEventTypes.BreakStart, StringComparison.Ordinal),
        _ => string.Equals(eventType, ClockEventTypes.BreakEnd, StringComparison.Ordinal) || string.Equals(eventType, ClockEventTypes.Out, StringComparison.Ordinal),
    };

    /// <summary>Writes a manual punch.</summary>
    /// <param name="userId">The person the punch belongs to.</param>
    /// <param name="kind">The punch kind.</param>
    /// <param name="occurredAt">The instant, in UTC.</param>
    /// <param name="workMode">The work mode.</param>
    /// <param name="reason">The reason, kept in the history.</param>
    /// <param name="notes">The notes of the punch.</param>
    /// <param name="origin">The correction request and the reason code of an approval, null for a manual entry.</param>
    /// <param name="ipAddress">The address of the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded punch.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The punch is in the future or does not fit the shift.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The day is closed or the punch exists.</exception>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One posting, passed as the facts of the record.")]
    public async Task<AttPunchRecorded> WriteAsync(
        Guid userId,
        string kind,
        DateTime occurredAt,
        string workMode,
        string reason,
        string? notes,
        (Guid Id, string Reason)? origin,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var at = TimeClock.StartOfMinute(TimeClock.AsUtc(occurredAt));
        if (at > clock.GetUtcNow().UtcDateTime.AddMinutes(FutureToleranceMinutes))
        {
            throw AttErrors.EventInFuture();
        }

        var day = TimeClock.LocalDay(at);
        await EnsureOpenAsync(userId, day, cancellationToken).ConfigureAwait(false);
        var hash = AttendancePunches.Digest(userId, kind, at, AttChannels.Correction, ManualDevice);
        if (await details.AnyAsync(d => d.PayloadHash == hash, cancellationToken).ConfigureAwait(false))
        {
            throw AttErrors.PunchAlreadyRecorded();
        }

        await EnsureFitsAsync(userId, kind, at, cancellationToken).ConfigureAwait(false);
        var input = new TimeEventInput(AttPunchKinds.ToEventType(kind), AttChannels.ToSource(AttChannels.Correction), notes, AttWorkModes.ToLocation(workMode), WorkLocationNote: null);
        var created = await recorder.RecordAsync(userId, at, input, reason, cancellationToken).ConfigureAwait(false);
        var detail = new AttClockDetail
        {
            ClockEventId = created.Id,
            UserId = userId,
            WorkDate = day,
            WorkMode = workMode,
            Channel = AttChannels.Correction,
            BadgeOrDeviceIdentifier = null,
            PayloadHash = hash,
            IpAddress = ipAddress,
            IsManualCorrection = true,
            CorrectionRequestId = origin?.Id,
            AnomalyReason = origin?.Reason ?? "manual_entry",
        };
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        return new AttPunchRecorded(created, detail, Duplicate: false);
    }

    /// <summary>Requires the day not to be closed for payroll.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="day">The local day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The day is closed for payroll.</exception>
    public async Task EnsureOpenAsync(Guid userId, DateOnly day, CancellationToken cancellationToken)
    {
        if (await sheets.AnyAsync(s => s.UserId == userId && s.WorkDate == day && s.Status == AttTimesheetStatuses.ClosedForPayroll, cancellationToken).ConfigureAwait(false))
        {
            throw AttErrors.PeriodClosed(day);
        }
    }

    private async Task EnsureFitsAsync(Guid userId, string kind, DateTime at, CancellationToken cancellationToken)
    {
        var since = at.AddDays(-LookBackDays);
        var earlier = await events.ListAsync(e => e.UserId == userId && e.VoidedAt == null && e.OccurredAt >= since && e.OccurredAt <= at, cancellationToken).ConfigureAwait(false);
        var last = earlier.OrderByDescending(e => e.OccurredAt).ThenByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).FirstOrDefault();
        var state = StateOf(last);

        // A shift left open longer than any shift can last is over: it does not block the next clock in.
        if (last is not null && (at - last.OccurredAt).TotalMinutes > AttendanceEvaluation.MaximumShiftMinutes)
        {
            state = StateOf(last: null);
        }

        if (!IsAllowed(state, AttPunchKinds.ToEventType(kind)))
        {
            throw HrErrors.TimeInvalidInState(state);
        }
    }
}

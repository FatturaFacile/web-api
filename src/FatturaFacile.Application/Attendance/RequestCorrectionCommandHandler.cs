// <copyright file="RequestCorrectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="RequestCorrectionCommand"/>: the punch is described, not written, until the personnel office approves.</summary>
/// <param name="directory">The employees.</param>
/// <param name="actors">The caller.</param>
/// <param name="punches">The writer of the manual punches.</param>
/// <param name="corrections">The correction requests.</param>
/// <param name="history">The history of the working time.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class RequestCorrectionCommandHandler(
    AttendanceDirectory directory,
    TimeActors actors,
    AttendanceManualPunches punches,
    IRepository<AttCorrection> corrections,
    TimeHistory history,
    AttendanceViews views,
    TimeProvider clock) : IRequestHandler<RequestCorrectionCommand, AttCorrectionDto>
{
    private const int FutureToleranceMinutes = 5;

    /// <inheritdoc/>
    public Task<AttCorrectionDto> Handle(RequestCorrectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttCorrectionDto> HandleCoreAsync(RequestCorrectionCommand request, CancellationToken cancellationToken)
    {
        var userId = await directory.ResolveAsync(request.EmployeeId.Or(fallback: null), cancellationToken).ConfigureAwait(false);
        var employee = await directory.SummaryAsync(userId, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        var day = request.WorkDate.Value!.Value;
        if (day > TimeClock.LocalDay(now))
        {
            throw AttErrors.DayInFuture();
        }

        await punches.EnsureOpenAsync(userId, day, cancellationToken).ConfigureAwait(false);
        var kind = request.RequestedEventType.Value!;
        var simplified = string.Equals(kind, AttCorrection.SimplifiedDailyEntry, StringComparison.Ordinal);
        DateTime? instant = null;
        if (!simplified)
        {
            _ = TimeClock.TryParse(request.RequestedTimestamp.Value, out var typed);
            instant = TimeClock.StartOfMinute(typed);
            var punchDay = TimeClock.LocalDay(typed);
            if (punchDay != day && punchDay != day.AddDays(1))
            {
                throw AttErrors.TimestampOutsideDay(day);
            }

            if (typed > now.AddMinutes(FutureToleranceMinutes))
            {
                throw AttErrors.EventInFuture();
            }
        }

        var duration = simplified ? request.RequestedDurationMinutes.Value : null;
        var waiting = await corrections.ListAsync(c => c.UserId == userId && c.WorkDate == day && c.RequestedEventType == kind && c.Status == AttCorrectionStatuses.Pending, cancellationToken).ConfigureAwait(false);
        if (waiting.Any(c => c.RequestedTimestamp == instant && c.RequestedDurationMinutes == duration))
        {
            throw AttErrors.CorrectionAlreadyPending();
        }

        var notes = request.Notes.Or(fallback: null);
        var reasonCode = request.ReasonCode.Value!;
        var correction = new AttCorrection
        {
            UserId = userId,
            WorkDate = day,
            RequestedEventType = kind,
            RequestedTimestamp = instant,
            RequestedDurationMinutes = duration,
            RequestedWorkMode = request.RequestedWorkMode.Value!,
            ReasonCode = reasonCode,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            Status = AttCorrectionStatuses.Pending,
            RequestedByUserId = actors.RequireUserId(),
        };
        await corrections.AddAsync(correction, cancellationToken).ConfigureAwait(false);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["correction_request_id"] = correction.Id.ToString("D"),
            ["work_date"] = AttendanceMappingHelpers.Day(day),
            ["requested_event_type"] = kind,
            ["requested_timestamp"] = instant is { } at ? TimeClock.Format(at) : null,
            ["requested_duration_minutes"] = duration,
            ["status"] = AttCorrectionStatuses.Pending,
        };
        var reason = correction.Notes is null ? reasonCode : $"{reasonCode}: {correction.Notes}";
        await history.AppendAsync(new TimeAuditDraft(userId, "AttCorrection", correction.Id, TimeAuditRecord.Created, Before: null, after, reason), cancellationToken).ConfigureAwait(false);
        return views.Correction(correction, employee);
    }
}

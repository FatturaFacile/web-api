// <copyright file="ApproveCorrectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="ApproveCorrectionCommand"/>: the manual punch (or the daily duration) is written to the log, flagged as a manual
/// correction with its reason, and the day is evaluated again. Nobody decides a request about the own time.
/// </summary>
/// <param name="corrections">The correction requests.</param>
/// <param name="directory">The employees.</param>
/// <param name="actors">The caller.</param>
/// <param name="punches">The writer of the manual punches.</param>
/// <param name="recorder">The writer of the working time.</param>
/// <param name="history">The history of the working time.</param>
/// <param name="evaluation">The evaluation of the day against the labour law.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ApproveCorrectionCommandHandler(
    IRepository<AttCorrection> corrections,
    AttendanceDirectory directory,
    TimeActors actors,
    AttendanceManualPunches punches,
    TimeRecorder recorder,
    TimeHistory history,
    AttendanceEvaluation evaluation,
    IUnitOfWork unitOfWork,
    AttendanceViews views,
    TimeProvider clock) : IRequestHandler<ApproveCorrectionCommand, AttCorrectionDto>
{
    /// <inheritdoc/>
    public Task<AttCorrectionDto> Handle(ApproveCorrectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttCorrectionDto> HandleCoreAsync(ApproveCorrectionCommand request, CancellationToken cancellationToken)
    {
        var correction = await corrections.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AttErrors.CorrectionNotFound();
        if (!string.Equals(correction.Status, AttCorrectionStatuses.Pending, StringComparison.Ordinal))
        {
            throw AttErrors.CorrectionAlreadyReviewed();
        }

        var reviewer = actors.RequireUserId();
        if (correction.UserId == reviewer)
        {
            throw AttErrors.SelfReviewForbidden();
        }

        await punches.EnsureOpenAsync(correction.UserId, correction.WorkDate, cancellationToken).ConfigureAwait(false);
        var summary = (await directory.SummariesAsync([correction.UserId], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(correction.UserId);
        Guid written;
        if (string.Equals(correction.RequestedEventType, AttCorrection.SimplifiedDailyEntry, StringComparison.Ordinal))
        {
            var location = new Optional<string?>(AttWorkModes.ToLocation(correction.RequestedWorkMode));
            var values = new DailyValues(correction.RequestedDurationMinutes ?? 0, StartTime: null, EndTime: null, correction.Notes, location, default);
            written = (await recorder.SaveDayAsync(correction.UserId, correction.WorkDate, values, correction.ReasonCode, cancellationToken).ConfigureAwait(false)).Id;
        }
        else
        {
            var punch = await punches.WriteAsync(
                correction.UserId,
                correction.RequestedEventType,
                correction.RequestedTimestamp!.Value,
                correction.RequestedWorkMode,
                correction.ReasonCode,
                correction.Notes,
                (correction.Id, correction.ReasonCode),
                ipAddress: null,
                cancellationToken).ConfigureAwait(false);
            written = punch.Event.Id;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        correction.Status = AttCorrectionStatuses.Approved;
        correction.ReviewedByUserId = reviewer;
        correction.ReviewedAt = clock.GetUtcNow().UtcDateTime;
        correction.ResultingEventId = written;
        var before = new Dictionary<string, object?>(StringComparer.Ordinal) { ["correction_request_id"] = correction.Id.ToString("D"), ["status"] = AttCorrectionStatuses.Pending };
        var after = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["correction_request_id"] = correction.Id.ToString("D"),
            ["status"] = AttCorrectionStatuses.Approved,
            ["resulting_event_id"] = written.ToString("D"),
        };
        await history.AppendAsync(new TimeAuditDraft(correction.UserId, "AttCorrection", correction.Id, "Approved", before, after, correction.ReasonCode), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await evaluation.EvaluateAsync(correction.UserId, correction.WorkDate, cascade: true, cancellationToken).ConfigureAwait(false);
        return views.Correction(correction, summary);
    }
}

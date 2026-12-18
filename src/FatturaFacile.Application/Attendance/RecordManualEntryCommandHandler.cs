// <copyright file="RecordManualEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="RecordManualEntryCommand"/>: writes a manual punch for an employee through the same log as every other punch,
/// flagged as a rectification, with the mandatory reason in the history; the day, the compliance findings and the time bank follow.
/// Nobody enters punches about the own time.
/// </summary>
/// <param name="directory">The employees.</param>
/// <param name="actors">The caller.</param>
/// <param name="punches">The writer of the manual punches.</param>
/// <param name="evaluation">The evaluation of the day against the labour law.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="views">The views.</param>
public sealed class RecordManualEntryCommandHandler(
    AttendanceDirectory directory,
    TimeActors actors,
    AttendanceManualPunches punches,
    AttendanceEvaluation evaluation,
    IUnitOfWork unitOfWork,
    AttendanceViews views) : IRequestHandler<RecordManualEntryCommand, AttManualEntryDto>
{
    /// <inheritdoc/>
    public Task<AttManualEntryDto> Handle(RecordManualEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttManualEntryDto> HandleCoreAsync(RecordManualEntryCommand request, CancellationToken cancellationToken)
    {
        var userId = request.EmployeeId.Value!.Value;
        if (userId == actors.RequireUserId())
        {
            throw AttErrors.SelfReviewForbidden();
        }

        _ = await directory.EmployeeAsync(userId, cancellationToken).ConfigureAwait(false);
        _ = TimeClock.TryParse(request.OccurredAt.Value, out var instant);
        var reason = request.Reason.Value!.Trim();
        var written = await punches.WriteAsync(
            userId,
            request.EventType.Value!,
            instant,
            request.WorkMode.Or(fallback: null) ?? AttWorkModes.OnSiteOffice,
            reason,
            reason,
            origin: null,
            request.IpAddress,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var sheets = await evaluation.EvaluateAsync(userId, written.Detail.WorkDate, cascade: true, cancellationToken).ConfigureAwait(false);
        var sheet = sheets.FirstOrDefault(s => s.WorkDate == written.Detail.WorkDate);
        return new AttManualEntryDto
        {
            Event = AttendanceViews.EventDetail(written.Event, written.Detail),
            Timesheet = sheet is null ? null : views.Timesheet(sheet),
        };
    }
}

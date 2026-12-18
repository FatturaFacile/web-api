// <copyright file="RejectCorrectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="RejectCorrectionCommand"/>: the log stays as it is and the reason is recorded. Nobody decides a request about the own time.</summary>
/// <param name="corrections">The correction requests.</param>
/// <param name="directory">The employees.</param>
/// <param name="actors">The caller.</param>
/// <param name="history">The history of the working time.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
public sealed class RejectCorrectionCommandHandler(
    IRepository<AttCorrection> corrections,
    AttendanceDirectory directory,
    TimeActors actors,
    TimeHistory history,
    AttendanceViews views,
    TimeProvider clock) : IRequestHandler<RejectCorrectionCommand, AttCorrectionDto>
{
    /// <inheritdoc/>
    public Task<AttCorrectionDto> Handle(RejectCorrectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttCorrectionDto> HandleCoreAsync(RejectCorrectionCommand request, CancellationToken cancellationToken)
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

        var reason = request.RejectionReason.Value!.Trim();
        correction.Status = AttCorrectionStatuses.Rejected;
        correction.ReviewedByUserId = reviewer;
        correction.ReviewedAt = clock.GetUtcNow().UtcDateTime;
        correction.RejectionReason = reason;
        var before = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = AttCorrectionStatuses.Pending };
        var after = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = AttCorrectionStatuses.Rejected, ["rejection_reason"] = reason };
        await history.AppendAsync(new TimeAuditDraft(correction.UserId, "AttCorrection", correction.Id, "Rejected", before, after, reason), cancellationToken).ConfigureAwait(false);
        var summary = (await directory.SummariesAsync([correction.UserId], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(correction.UserId);
        return views.Correction(correction, summary);
    }
}

// <copyright file="RecordPunchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="RecordPunchCommand"/>.</summary>
/// <param name="punches">The recorder of the punches.</param>
/// <param name="views">The views.</param>
/// <param name="evaluation">The evaluation of the day against the labour law.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordPunchCommandHandler(AttendancePunches punches, AttendanceViews views, AttendanceEvaluation evaluation, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordPunchCommand, AttPunchResultDto>
{
    /// <inheritdoc/>
    public Task<AttPunchResultDto> Handle(RecordPunchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttPunchResultDto> HandleCoreAsync(RecordPunchCommand request, CancellationToken cancellationToken)
    {
        var recorded = await punches.RecordAsync(request, cancellationToken).ConfigureAwait(false);
        if (!recorded.Duplicate)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _ = await evaluation.EvaluateAsync(recorded.Detail.UserId, recorded.Detail.WorkDate, cascade: true, cancellationToken).ConfigureAwait(false);
        }

        return await views.PunchAsync(recorded, cancellationToken).ConfigureAwait(false);
    }
}

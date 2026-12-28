// <copyright file="RecordInstructorAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="RecordInstructorAttendanceCommand"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="recorder">The attendance recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordInstructorAttendanceCommandHandler(
    AssociationAreaTokenService areaTokens,
    AssociationAttendanceRecorder recorder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordInstructorAttendanceCommand, IReadOnlyList<AttendanceEntryResultDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AttendanceEntryResultDto>> Handle(RecordInstructorAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AttendanceEntryResultDto>> HandleCoreAsync(
        RecordInstructorAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: true, cancellationToken).ConfigureAwait(false);
        var course = access.Course(request.CourseId);
        var results = await recorder.RecordAsync(course, request.Date, request.Entries, access.Self?.Id, recordedByUserId: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return results;
    }
}

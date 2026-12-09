// <copyright file="JoinClassroomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// Handles <see cref="JoinClassroomCommand"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="cohorts">The cohorts.</param>
/// <param name="enrollments">The enrollments.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class JoinClassroomCommandHandler(
    AcademyLearner learner,
    IRepository<ClassroomCohort> cohorts,
    IRepository<ClassroomEnrollment> enrollments,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<JoinClassroomCommand, ClassroomEnrollmentDto>
{
    /// <inheritdoc/>
    public Task<ClassroomEnrollmentDto> Handle(JoinClassroomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClassroomEnrollmentDto> HandleCoreAsync(JoinClassroomCommand command, CancellationToken cancellationToken)
    {
        var tenantId = learner.RequireTenantId();
        var userId = learner.RequireUserId();
        var code = command.JoinCode!.Trim().ToUpperInvariant();
        var found = await cohorts.ListAsync(c => c.TenantId == tenantId && c.JoinCode == code, cancellationToken).ConfigureAwait(false);
        var cohortId = found.Count > 0 ? found[0].Id : throw AcademyErrors.Cohort();
        var existing = await enrollments
            .ListAsync(e => e.TenantId == tenantId && e.CohortId == cohortId && e.UserId == userId, cancellationToken)
            .ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return new ClassroomEnrollmentDto(cohortId, existing[0].EnrolledAt);
        }

        var enrollment = new ClassroomEnrollment(cohortId, userId, clock.UtcNow);
        enrollment.AssignTenant(tenantId);
        await enrollments.AddAsync(enrollment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ClassroomEnrollmentDto(cohortId, enrollment.EnrolledAt);
    }
}

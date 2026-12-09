// <copyright file="GetClassroomDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// Handles <see cref="GetClassroomDashboardQuery"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="cohorts">The cohorts.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="enrollments">The enrollments.</param>
/// <param name="tracks">The tracks.</param>
/// <param name="missions">The missions.</param>
/// <param name="progress">The progress rows.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="members">The member accounts.</param>
public sealed class GetClassroomDashboardQueryHandler(
    AcademyLearner learner,
    IRepository<ClassroomCohort> cohorts,
    IRepository<ClassroomAssignment> assignments,
    IRepository<ClassroomEnrollment> enrollments,
    IRepository<AcademyLearningTrack> tracks,
    IRepository<InteractiveMission> missions,
    IRepository<UserAcademyProgress> progress,
    IRepository<AcademyCertificate> certificates,
    IRepository<TenantMembership> memberships,
    IMemberDirectory members)
    : IRequestHandler<GetClassroomDashboardQuery, ClassroomDashboardDto>
{
    /// <inheritdoc/>
    public Task<ClassroomDashboardDto> Handle(GetClassroomDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ClassroomDashboardStudentDto Student(
        ClassroomEnrollment enrollment,
        string? name,
        List<UserAcademyProgress> rows,
        int missionsTotal,
        IReadOnlyList<string> certificateCodes) => new(
            enrollment.UserId,
            name ?? string.Empty,
            enrollment.EnrolledAt,
            rows.Count,
            rows.Count(p => string.Equals(p.Status, AcademyProgressStatuses.Completed, StringComparison.Ordinal)),
            missionsTotal,
            rows.Sum(p => p.XpAwarded),
            certificateCodes);

    private async Task<ClassroomDashboardDto> HandleCoreAsync(GetClassroomDashboardQuery query, CancellationToken cancellationToken)
    {
        var tenantId = learner.RequireTenantId();
        var found = await cohorts.ListAsync(c => c.TenantId == tenantId && c.Id == query.CohortId, cancellationToken).ConfigureAwait(false);
        var cohort = found.Count > 0 ? found[0] : throw AcademyErrors.Cohort();
        await EnsureAllowedAsync(tenantId, cohort, cancellationToken).ConfigureAwait(false);

        var assigned = (await assignments.ListAsync(a => a.TenantId == tenantId && a.CohortId == cohort.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.Id)
            .ToList();
        var enrolled = (await enrollments.ListAsync(e => e.TenantId == tenantId && e.CohortId == cohort.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(e => e.Id)
            .ToList();
        var trackIds = assigned.ConvertAll(a => a.TrackId);
        var studentIds = enrolled.ConvertAll(e => e.UserId);
        var codes = (await tracks.ListAsync(t => trackIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Code);
        var total = await missions.CountAsync(m => trackIds.Contains(m.TrackId), cancellationToken).ConfigureAwait(false);
        var progressRows = await progress
            .ListAsync(p => p.TenantId == tenantId && studentIds.Contains(p.UserId) && trackIds.Contains(p.TrackId), cancellationToken)
            .ConfigureAwait(false);
        var rows = progressRows.ToLookup(p => p.UserId);
        var certificateRows = await certificates
            .ListAsync(c => c.TenantId == tenantId && studentIds.Contains(c.UserId) && trackIds.Contains(c.TrackId), cancellationToken)
            .ConfigureAwait(false);
        var issued = certificateRows.OrderBy(c => c.Id).ToLookup(c => c.UserId, c => c.CertificateCode);
        var names = (await members.ListAsync(studentIds, cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id, m => m.Name);

        var students = enrolled.ConvertAll(e => Student(e, names.GetValueOrDefault(e.UserId), [.. rows[e.UserId]], total, [.. issued[e.UserId]]));
        return new ClassroomDashboardDto(
            new ClassroomDashboardCohortDto(cohort.Id, cohort.Name, cohort.JoinCode, cohort.TeacherId),
            [.. assigned.Select(a => new ClassroomDashboardAssignmentDto(a.TrackId, codes.GetValueOrDefault(a.TrackId), a.DueDate))],
            students);
    }

    private async Task EnsureAllowedAsync(Guid tenantId, ClassroomCohort cohort, CancellationToken cancellationToken)
    {
        var userId = learner.RequireUserId();
        if (cohort.TeacherId == userId)
        {
            return;
        }

        var membership = await memberships
            .ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        if (membership.Count == 0 || membership[0].Role is not (TenantRoles.Owner or TenantRoles.Admin))
        {
            throw AcademyErrors.Teacher();
        }
    }
}

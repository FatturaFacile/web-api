// <copyright file="CreateClassroomCohortCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// Handles <see cref="CreateClassroomCohortCommand"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="cohorts">The cohorts of the tenant.</param>
/// <param name="everyCohort">The cohorts of every tenant: join codes are unique overall.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateClassroomCohortCommandHandler(
    AcademyLearner learner,
    IRepository<ClassroomCohort> cohorts,
    ICrossTenantReader<ClassroomCohort> everyCohort,
    IRepository<ClassroomAssignment> assignments,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateClassroomCohortCommand, ClassroomCohortDto>
{
    /// <inheritdoc/>
    public Task<ClassroomCohortDto> Handle(CreateClassroomCohortCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClassroomCohortDto> HandleCoreAsync(CreateClassroomCohortCommand command, CancellationToken cancellationToken)
    {
        var tenantId = learner.RequireTenantId();
        var cohort = new ClassroomCohort(learner.RequireUserId(), command.Name!, await UniqueJoinCodeAsync(cancellationToken).ConfigureAwait(false));
        cohort.AssignTenant(tenantId);
        await cohorts.AddAsync(cohort, cancellationToken).ConfigureAwait(false);
        foreach (var trackId in (command.TrackIds ?? []).Select(Guid.Parse).Distinct())
        {
            var assignment = new ClassroomAssignment(cohort.Id, trackId, command.DueDate);
            assignment.AssignTenant(tenantId);
            await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClassroomCohortDto.From(cohort);
    }

    private async Task<string> UniqueJoinCodeAsync(CancellationToken cancellationToken)
    {
        string code;
        do
        {
            code = AcademyCodes.JoinCode();
        }
        while (await everyCohort.CountAsync(c => c.JoinCode == code, cancellationToken).ConfigureAwait(false) > 0);

        return code;
    }
}

// <copyright file="AssignTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="AssignTaskCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AssignTaskCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    TaskBook book,
    IRepository<PrjTaskAssignment> assignments,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AssignTaskCommand, TaskAssignmentDto>
{
    /// <inheritdoc/>
    public Task<TaskAssignmentDto> Handle(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskAssignmentDto> HandleCoreAsync(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await book.RequireAsync(request.TaskId, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(task.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);

        var userId = request.UserId.Value!.Value;
        if (tenants.TenantId is not { } tenantId
            || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.AssigneeNotMember();
        }

        var found = await assignments.ListAsync(a => a.TaskId == task.Id && a.UserId == userId, cancellationToken).ConfigureAwait(false);
        var assignment = found.Count > 0 ? found[0] : new PrjTaskAssignment { TaskId = task.Id, UserId = userId };
        assignment.AllocatedHours = Math.Round(request.AllocatedHours.Value!.Value, 2, MidpointRounding.AwayFromZero);
        assignment.RoleDescription = request.RoleDescription.Value;
        if (found.Count > 0)
        {
            assignments.Update(assignment);
        }
        else
        {
            assignment.AssignCompany(task.CompanyId);
            await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaskAssignmentDto>(assignment);
    }
}

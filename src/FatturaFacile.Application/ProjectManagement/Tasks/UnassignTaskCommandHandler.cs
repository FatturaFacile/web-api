// <copyright file="UnassignTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="UnassignTaskCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnassignTaskCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    TaskBook book,
    IRepository<PrjTaskAssignment> assignments,
    IUnitOfWork unitOfWork) : IRequestHandler<UnassignTaskCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(UnassignTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(UnassignTaskCommand request, CancellationToken cancellationToken)
    {
        var assignment = await assignments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.AssignmentNotFound();
        var task = await book.RequireAsync(assignment.TaskId, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(task.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        assignments.Remove(assignment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

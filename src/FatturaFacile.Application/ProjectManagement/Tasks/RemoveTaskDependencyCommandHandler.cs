// <copyright file="RemoveTaskDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="RemoveTaskDependencyCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="dependencies">The dependencies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveTaskDependencyCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    TaskBook book,
    IRepository<PrjTaskDependency> dependencies,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveTaskDependencyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RemoveTaskDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RemoveTaskDependencyCommand request, CancellationToken cancellationToken)
    {
        var dependency = await dependencies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.DependencyNotFound();
        var task = await book.RequireAsync(dependency.SuccessorTaskId, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(task.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        dependencies.Remove(dependency);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

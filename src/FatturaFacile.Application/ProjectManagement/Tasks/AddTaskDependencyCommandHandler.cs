// <copyright file="AddTaskDependencyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Projects;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Handles <see cref="AddTaskDependencyCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="projects">The project book.</param>
/// <param name="book">The task book.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="dependencies">The dependencies.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddTaskDependencyCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    TaskBook book,
    IRepository<PrjTask> tasks,
    IRepository<PrjTaskDependency> dependencies,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AddTaskDependencyCommand, TaskDependencyDto>
{
    /// <inheritdoc/>
    public Task<TaskDependencyDto> Handle(AddTaskDependencyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaskDependencyDto> HandleCoreAsync(AddTaskDependencyCommand request, CancellationToken cancellationToken)
    {
        var successor = await book.RequireAsync(request.TaskId, cancellationToken).ConfigureAwait(false);
        var project = await projects.RequireAsync(successor.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);

        var all = await tasks.ListAsync(t => t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var predecessor = request.PredecessorTaskId.Value!.Value;
        if (all.All(t => t.Id != predecessor))
        {
            throw PrjErrors.PredecessorOtherProject();
        }

        if (predecessor == successor.Id)
        {
            throw PrjErrors.DependencySelf();
        }

        List<Guid> ids = [.. all.Select(t => t.Id)];
        var links = await dependencies.ListAsync(d => ids.Contains(d.PredecessorTaskId), cancellationToken).ConfigureAwait(false);
        if (links.Any(d => d.PredecessorTaskId == predecessor && d.SuccessorTaskId == successor.Id))
        {
            throw PrjErrors.DependencyExists();
        }

        var edges = links.Select(d => new TaskDependency { PredecessorNodeId = d.PredecessorTaskId, SuccessorNodeId = d.SuccessorTaskId });
        if (DependencyGraph.WouldCreateCycle(edges, predecessor, successor.Id))
        {
            throw PrjErrors.DependencyCycle();
        }

        var dependency = new PrjTaskDependency
        {
            PredecessorTaskId = predecessor,
            SuccessorTaskId = successor.Id,
            DependencyType = request.DependencyType.Value ?? PrjVocabulary.TaskDependencyTypes[0],
            LagDays = request.LagDays.Value ?? 0,
        };
        dependency.AssignCompany(successor.CompanyId);
        await dependencies.AddAsync(dependency, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaskDependencyDto>(dependency);
    }
}

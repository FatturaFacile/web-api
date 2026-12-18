// <copyright file="DeletePflWbsNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="DeletePflWbsNodeCommand"/>.</summary>
/// <param name="book">The project lookup.</param>
/// <param name="schedule">The plan of the project.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="dependencies">The links between nodes.</param>
public sealed class DeletePflWbsNodeCommandHandler(
    PflProjectBook book,
    PflSchedule schedule,
    IRepository<PflWbsNode> nodes,
    IRepository<PflDependency> dependencies) : IRequestHandler<DeletePflWbsNodeCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePflWbsNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePflWbsNodeCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var node = await schedule.RequireNodeAsync(project.Id, request.NodeId, cancellationToken).ConfigureAwait(false);
        var found = await schedule.NodesAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var removed = PflWbsTree.Subtree(found, node.Id);
        var links = await dependencies.ListAsync(d => d.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        foreach (var link in links.Where(d => removed.Contains(d.PredecessorNodeId) || removed.Contains(d.SuccessorNodeId)))
        {
            dependencies.Remove(link);
        }

        // The requested node is already tracked; the descendants were read untracked.
        nodes.Remove(node);
        foreach (var descendant in found.Where(n => n.Id != node.Id && removed.Contains(n.Id)))
        {
            nodes.Remove(descendant);
        }

        _ = await schedule.RefreshAsync(project, rollup: true, criticalPath: true, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

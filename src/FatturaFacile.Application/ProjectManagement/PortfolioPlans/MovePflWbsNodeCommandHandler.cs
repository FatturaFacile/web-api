// <copyright file="MovePflWbsNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="MovePflWbsNodeCommand"/>.</summary>
/// <param name="book">The project lookup.</param>
/// <param name="schedule">The plan of the project.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class MovePflWbsNodeCommandHandler(
    PflProjectBook book,
    PflSchedule schedule,
    IRepository<PflWbsNode> nodes,
    IMapper mapper) : IRequestHandler<MovePflWbsNodeCommand, PflWbsNodeDto>
{
    /// <inheritdoc/>
    public Task<PflWbsNodeDto> Handle(MovePflWbsNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflWbsNodeDto> HandleCoreAsync(MovePflWbsNodeCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var node = await schedule.RequireNodeAsync(project.Id, request.NodeId, cancellationToken).ConfigureAwait(false);
        node.ParentNodeId = request.ParentNodeId.Value;
        node.SortOrder = request.SortOrder.Value ?? node.SortOrder;
        nodes.Update(node);

        // The hierarchy does not take part in the critical path, so only the roll-up changes.
        var plan = await schedule.RefreshAsync(project, rollup: true, criticalPath: false, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflWbsNodeDto>(plan.Single(n => n.Id == node.Id));
    }
}

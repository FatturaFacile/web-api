// <copyright file="CreatePflWbsNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Handles <see cref="CreatePflWbsNodeCommand"/>.</summary>
/// <param name="book">The project lookup.</param>
/// <param name="schedule">The plan of the project.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePflWbsNodeCommandHandler(
    PflProjectBook book,
    PflSchedule schedule,
    IRepository<PflWbsNode> nodes,
    IMapper mapper) : IRequestHandler<CreatePflWbsNodeCommand, PflWbsNodeDto>
{
    /// <inheritdoc/>
    public Task<PflWbsNodeDto> Handle(CreatePflWbsNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PflWbsNodeDto> HandleCoreAsync(CreatePflWbsNodeCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var node = new PflWbsNode { ProjectId = project.Id };
        node.AssignCompany(project.CompanyId);
        PflWbsNodeBook.Apply(node, request);
        if (request.SortOrder.Value is null)
        {
            var found = await schedule.NodesAsync(project.Id, cancellationToken).ConfigureAwait(false);
            node.SortOrder = found.Where(n => n.ParentNodeId == node.ParentNodeId).Select(n => n.SortOrder).DefaultIfEmpty(0).Max() + 1;
        }

        await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        var plan = await schedule.RefreshAsync(project, rollup: true, criticalPath: true, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PflWbsNodeDto>(plan.Single(n => n.Id == node.Id));
    }
}

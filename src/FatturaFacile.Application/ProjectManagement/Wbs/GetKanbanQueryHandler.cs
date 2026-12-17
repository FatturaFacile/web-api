// <copyright file="GetKanbanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Handles <see cref="GetKanbanQuery"/>.</summary>
/// <param name="projects">The project book.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetKanbanQueryHandler(
    ProjectBook projects,
    IRepository<PrjWbsNode> nodes,
    IMapper mapper) : IRequestHandler<GetKanbanQuery, IReadOnlyList<KanbanColumnDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<KanbanColumnDto>> Handle(GetKanbanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<KanbanColumnDto>> HandleCoreAsync(GetKanbanQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var found = await nodes.ListAsync(n => n.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var items = WbsOutline.Leaves(found).ToLookup(n => n.Status, StringComparer.Ordinal);
        return [.. PrjVocabulary.WbsStatuses.Select(status => Column(status, [.. items[status]]))];
    }

    private KanbanColumnDto Column(string status, List<PrjWbsNode> items) => new(status, items.Count, mapper.Map<List<KanbanItemDto>>(items));
}

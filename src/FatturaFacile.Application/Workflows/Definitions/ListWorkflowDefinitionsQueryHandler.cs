// <copyright file="ListWorkflowDefinitionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Handles <see cref="ListWorkflowDefinitionsQuery"/>.</summary>
/// <param name="definitions">The definitions.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkflowDefinitionsQueryHandler(IRepository<WorkflowDefinition> definitions, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListWorkflowDefinitionsQuery, GridResult<WorkflowDefinitionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WorkflowDefinitionDto>> Handle(ListWorkflowDefinitionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkflowDefinitionDto>> HandleCoreAsync(ListWorkflowDefinitionsQuery request, CancellationToken cancellationToken)
    {
        var selection = definitions.Query();
        if (!string.IsNullOrWhiteSpace(request.TargetEntityType))
        {
            var type = request.TargetEntityType;
            selection = selection.Where(d => d.TargetEntityType == type);
        }

        if (request.IsActive is { } active)
        {
            selection = selection.Where(d => d.IsActive == active);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            // Lower casing both sides keeps the match case insensitive on SQLite and PostgreSQL alike.
            var term = request.Search.Trim().ToUpperInvariant();
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL: no culture applies.
            selection = selection.Where(d => d.Code.ToUpper().Contains(term) || d.Name.ToUpper().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        var ordered = selection.OrderBy(d => d.Code).ThenByDescending(d => d.Version);
        var result = await gridQuery.ExecuteAsync(ordered, WorkflowDefinitionListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<WorkflowDefinitionDto>);
    }
}

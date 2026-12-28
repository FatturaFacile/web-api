// <copyright file="ListWorkflowInstancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Lists the instances.</summary>
/// <param name="visibility">The visibility rules.</param>
/// <param name="listing">The grid.</param>
public sealed class ListWorkflowInstancesQueryHandler(WorkflowVisibility visibility, WorkflowInstanceListing listing)
    : IRequestHandler<ListWorkflowInstancesQuery, GridResult<WorkflowInstanceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WorkflowInstanceDto>> Handle(ListWorkflowInstancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkflowInstanceDto>> HandleCoreAsync(ListWorkflowInstancesQuery request, CancellationToken cancellationToken)
    {
        var selection = await visibility.ScopeAsync(cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status;
            selection = selection.Where(i => i.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.ApprovableType))
        {
            var type = request.ApprovableType;
            selection = selection.Where(i => i.ApprovableType == type);
        }

        if (request.ApprovableId is { } document)
        {
            selection = selection.Where(i => i.ApprovableId == document);
        }

        if (request.DefinitionId is { } definition)
        {
            selection = selection.Where(i => i.WorkflowDefinitionId == definition);
        }

        return await listing.ReadAsync(selection, request.Grid, cancellationToken).ConfigureAwait(false);
    }
}

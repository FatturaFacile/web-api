// <copyright file="ListMyRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Lists the own requests.</summary>
/// <param name="instances">The instances.</param>
/// <param name="caller">The caller.</param>
/// <param name="listing">The grid.</param>
public sealed class ListMyRequestsQueryHandler(IRepository<WorkflowInstance> instances, WorkflowCaller caller, WorkflowInstanceListing listing)
    : IRequestHandler<ListMyRequestsQuery, GridResult<WorkflowInstanceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WorkflowInstanceDto>> Handle(ListMyRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var me = caller.UserId;
        var selection = instances.Query().Where(i => i.InitiatorUserId == me);
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status;
            selection = selection.Where(i => i.Status == status);
        }

        return listing.ReadAsync(selection, request.Grid, cancellationToken);
    }
}

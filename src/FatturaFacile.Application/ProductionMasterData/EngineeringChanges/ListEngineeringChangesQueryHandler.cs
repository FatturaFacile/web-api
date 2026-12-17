// <copyright file="ListEngineeringChangesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Lists the engineering changes, newest first.</summary>
/// <param name="changes">The changes.</param>
/// <param name="workflow">The description.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListEngineeringChangesQueryHandler(IRepository<ManufacturingEngineeringChange> changes, EngineeringChangeWorkflow workflow, IGridQuery gridQuery)
    : IRequestHandler<ListEngineeringChangesQuery, GridResult<EngineeringChangeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EngineeringChangeDto>> Handle(ListEngineeringChangesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EngineeringChangeDto>> HandleCoreAsync(ListEngineeringChangesQuery request, CancellationToken cancellationToken)
    {
        var selection = changes.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(c => c.Status == request.Status);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderByDescending(c => c.CreatedAt), EngineeringChangeListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(workflow.Describe);
    }
}

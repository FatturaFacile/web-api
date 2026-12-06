// <copyright file="ListLandedCostsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Lists the landed costs (without their allocations, as the Laravel list does).
/// </summary>
/// <param name="costs">The landed costs.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListLandedCostsQueryHandler(IRepository<LandedCost> costs, IGridQuery gridQuery)
    : IRequestHandler<ListLandedCostsQuery, GridResult<LandedCostDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LandedCostDto>> Handle(ListLandedCostsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LandedCostDto>> HandleCoreAsync(ListLandedCostsQuery request, CancellationToken cancellationToken)
    {
        var query = costs.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(c => c.Status == status);
        }

        var ordered = query.OrderByDescending(c => c.CostDate).ThenBy(c => c.Id);
        var page = await gridQuery.ExecuteAsync(ordered, LandedCostListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(c => LandedCostPresenter.Map(c, allocations: null));
    }
}

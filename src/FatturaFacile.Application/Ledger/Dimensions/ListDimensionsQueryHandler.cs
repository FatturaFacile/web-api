// <copyright file="ListDimensionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Dimensions;

/// <summary>
/// Handles <see cref="ListDimensionsQuery"/>: the centers ordered by code, optionally only the active or only the inactive ones.
/// </summary>
/// <param name="costCenters">The cost center repository.</param>
/// <param name="profitCenters">The profit center repository.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListDimensionsQueryHandler(IRepository<CostCenter> costCenters, IRepository<ProfitCenter> profitCenters, IGridQuery gridQuery)
    : IRequestHandler<ListDimensionsQuery, GridResult<DimensionDto>>
{
    private const string Active = "active";
    private const string Inactive = "inactive";

    /// <summary>
    /// Gets the grid columns of the cost centers.
    /// </summary>
    public static GridColumnMap<CostCenter> CostCenterColumns { get; } = new GridColumnMap<CostCenter>()
        .Add("id", c => c.Id)
        .Add("code", c => c.Code)
        .Add("name", c => c.Name)
        .Add("is_active", c => c.IsActive)
        .Add("activity_state", c => c.IsActive ? Active : Inactive);

    /// <summary>
    /// Gets the grid columns of the profit centers.
    /// </summary>
    public static GridColumnMap<ProfitCenter> ProfitCenterColumns { get; } = new GridColumnMap<ProfitCenter>()
        .Add("id", c => c.Id)
        .Add("code", c => c.Code)
        .Add("name", c => c.Name)
        .Add("is_active", c => c.IsActive)
        .Add("activity_state", c => c.IsActive ? Active : Inactive);

    /// <inheritdoc/>
    public Task<GridResult<DimensionDto>> Handle(ListDimensionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.Kind == DimensionKind.CostCenter
            ? ListCostCentersAsync(request, cancellationToken)
            : ListProfitCentersAsync(request, cancellationToken);
    }

    private async Task<GridResult<DimensionDto>> ListCostCentersAsync(ListDimensionsQuery request, CancellationToken cancellationToken)
    {
        var query = costCenters.Query();
        if (request.IsActive is { } isActive)
        {
            query = query.Where(c => c.IsActive == isActive);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(c => c.Code), CostCenterColumns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(DimensionDto.From);
    }

    private async Task<GridResult<DimensionDto>> ListProfitCentersAsync(ListDimensionsQuery request, CancellationToken cancellationToken)
    {
        var query = profitCenters.Query();
        if (request.IsActive is { } isActive)
        {
            query = query.Where(c => c.IsActive == isActive);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(c => c.Code), ProfitCenterColumns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(DimensionDto.From);
    }
}

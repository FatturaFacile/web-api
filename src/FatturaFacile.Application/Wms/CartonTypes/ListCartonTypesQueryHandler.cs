// <copyright file="ListCartonTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Handles <see cref="ListCartonTypesQuery"/>.
/// </summary>
/// <param name="cartons">The carton types.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListCartonTypesQueryHandler(IRepository<CartonType> cartons, IGridQuery gridQuery)
    : IRequestHandler<ListCartonTypesQuery, GridResult<CartonTypeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CartonTypeDto>> Handle(ListCartonTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<CartonType> Narrow(IQueryable<CartonType> query, ListCartonTypesQuery request)
    {
        if (WmsRules.ReadBooleanFilter(request.IsActive) is { } active)
        {
            query = query.Where(c => c.IsActive == active);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(c => c.Code.ToUpperInvariant().Contains(term) || c.Name.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<CartonTypeDto>> HandleCoreAsync(ListCartonTypesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(cartons.Query(), request).OrderBy(c => c.Code).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(source, CartonTypeGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CartonTypeDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(CartonTypePresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<CartonTypeDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}

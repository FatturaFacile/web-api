// <copyright file="ListCustomsTariffGridsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="ListCustomsTariffGridsQuery"/>.</summary>
/// <param name="grids">The grids.</param>
/// <param name="store">The presentation of a grid.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomsTariffGridsQueryHandler(IRepository<CustomsTariffGrid> grids, CustomsTariffStore store, IGridQuery gridQuery)
    : IRequestHandler<ListCustomsTariffGridsQuery, GridResult<CustomsTariffGridDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsTariffGridDto>> Handle(ListCustomsTariffGridsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsTariffGridDto>> HandleCoreAsync(ListCustomsTariffGridsQuery request, CancellationToken cancellationToken)
    {
        var ordered = grids.Query().OrderBy(g => g.Name).ThenBy(g => g.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.TariffGrids, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(store.Present);
    }
}

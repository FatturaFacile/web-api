// <copyright file="ListPosOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="ListPosOrdersQuery"/>.</summary>
/// <param name="orders">The orders.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListPosOrdersQueryHandler(IRepository<PosOrder> orders, IQueryExecutor executor, PosOrderPresenter presenter) : IRequestHandler<ListPosOrdersQuery, GridPagedResult<PosOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<PosOrderDto>> Handle(ListPosOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<PosOrderDto>> HandleCoreAsync(ListPosOrdersQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var query = orders.Query();
        if (request.PosSessionId is { } session)
        {
            query = query.Where(o => o.PosSessionId == session);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(o => o.Status == status);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderByDescending(o => o.IssuedAt).ThenByDescending(o => o.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<PosOrderDto>(await presenter.PresentAsync(rows, cancellationToken).ConfigureAwait(false), total, page, perPage);
    }
}

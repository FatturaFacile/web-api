// <copyright file="ListPosSessionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="ListPosSessionsQuery"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListPosSessionsQueryHandler(IRepository<PosSession> sessions, IQueryExecutor executor, PosPresenter presenter) : IRequestHandler<ListPosSessionsQuery, GridPagedResult<PosSessionDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<PosSessionDto>> Handle(ListPosSessionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<PosSessionDto>> HandleCoreAsync(ListPosSessionsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var query = sessions.Query();
        if (request.PosTerminalId is { } terminal)
        {
            query = query.Where(s => s.PosTerminalId == terminal);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(s => s.Status == status);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderByDescending(s => s.OpenedAt).ThenByDescending(s => s.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        var items = await presenter.SessionsAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<PosSessionDto>(items, total, page, perPage);
    }
}

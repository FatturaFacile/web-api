// <copyright file="ListCguLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="ListCguLedgerQuery"/>.
/// </summary>
/// <param name="rows">The rows.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCguLedgerQueryHandler(IRepository<CguLedgerEntry> rows, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListCguLedgerQuery, GridPagedResult<CguLedgerDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<CguLedgerDto>> Handle(ListCguLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<CguLedgerDto>> HandleCoreAsync(ListCguLedgerQuery request, CancellationToken cancellationToken)
    {
        var query = rows.Query();
        if (request.AuthorizationId is { } authorizationId)
        {
            query = query.Where(r => r.AuthorizationId == authorizationId);
        }

        if (!string.IsNullOrEmpty(request.Direction))
        {
            query = query.Where(r => r.MovementDirection == request.Direction);
        }

        if (request.DateFrom is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(r => r.RecordedAt >= start);
        }

        if (request.DateTo is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(r => r.RecordedAt < end);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var page = await executor.ToListAsync(
            query.OrderByDescending(r => r.RecordedAt).ThenByDescending(r => r.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<CguLedgerDto>(mapper.Map<List<CguLedgerDto>>(page), total, request.Page, request.PerPage);
    }
}

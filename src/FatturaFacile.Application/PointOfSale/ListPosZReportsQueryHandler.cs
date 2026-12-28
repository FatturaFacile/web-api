// <copyright file="ListPosZReportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="ListPosZReportsQuery"/>.</summary>
/// <param name="reports">The reports.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListPosZReportsQueryHandler(IRepository<PosZReport> reports, IQueryExecutor executor) : IRequestHandler<ListPosZReportsQuery, GridPagedResult<PosZReportDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<PosZReportDto>> Handle(ListPosZReportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<PosZReportDto>> HandleCoreAsync(ListPosZReportsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var query = reports.Query();
        if (request.PosTerminalId is { } terminal)
        {
            query = query.Where(r => r.PosTerminalId == terminal);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderByDescending(r => r.GeneratedAt).ThenByDescending(r => r.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<PosZReportDto>([.. rows.Select(PosZReportRows.From)], total, page, perPage);
    }
}

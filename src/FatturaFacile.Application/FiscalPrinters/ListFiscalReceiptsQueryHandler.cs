// <copyright file="ListFiscalReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="ListFiscalReceiptsQuery"/>.</summary>
/// <param name="emissions">The documents.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListFiscalReceiptsQueryHandler(IRepository<FiscalReceiptEmission> emissions, IQueryExecutor executor, FiscalReceiptPresenter presenter) : IRequestHandler<ListFiscalReceiptsQuery, GridPagedResult<FiscalReceiptDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<FiscalReceiptDto>> Handle(ListFiscalReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FiscalReceiptEmission> Filter(IQueryable<FiscalReceiptEmission> query, ListFiscalReceiptsQuery request)
    {
        if (request.FiscalDeviceId is { } device)
        {
            query = query.Where(e => e.FiscalDeviceId == device);
        }

        if (request.DocumentType is { Length: > 0 } type)
        {
            query = query.Where(e => e.DocumentType == type);
        }

        if (request.TransmissionStatus is { Length: > 0 } status)
        {
            query = query.Where(e => e.TransmissionStatus == status);
        }

        if (request.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(e => e.EmittedAt >= start);
        }

        if (request.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(e => e.EmittedAt < end);
        }

        return query;
    }

    private async Task<GridPagedResult<FiscalReceiptDto>> HandleCoreAsync(ListFiscalReceiptsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var query = Filter(emissions.Query(), request);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderByDescending(e => e.EmittedAt).ThenByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        var items = await presenter.PresentAsync(rows, detail: false, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<FiscalReceiptDto>(items, total, page, perPage);
    }
}

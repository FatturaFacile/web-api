// <copyright file="ListOaiStoreEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiStoreEventsQuery"/>.</summary>
/// <param name="events">The journal.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiStoreEventsQueryHandler(IRepository<OaiStoreEvent> events, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiStoreEventsQuery, GridResult<OaiStoreEventDto>>
{
    private static readonly GridColumnMap<OaiStoreEvent> Columns = new GridColumnMap<OaiStoreEvent>()
        .Add("id", e => e.Id)
        .Add("store_id", e => e.StoreId)
        .Add("fiscal_id", e => e.FiscalId)
        .Add("action", e => e.Action)
        .Add("pem_serial", e => e.PemSerial)
        .Add("occurred_at", e => e.OccurredAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiStoreEventDto>> Handle(ListOaiStoreEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OaiStoreEventDto>> HandleCoreAsync(ListOaiStoreEventsQuery request, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var source = events.Query().Where(e => e.CompanyId == company);
        if (request.StoreId is { } storeId)
        {
            source = source.Where(e => e.StoreId == storeId);
        }

        if (request.FiscalId is { } fiscalId)
        {
            source = source.Where(e => e.FiscalId == fiscalId);
        }

        if (request.Action is { } action)
        {
            source = source.Where(e => e.Action == action);
        }

        var ordered = source.OrderByDescending(e => e.OccurredAt).ThenByDescending(e => e.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiStoreEventDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiStoreEventDto>([.. page.Items.Select(mapper.Map<OaiStoreEventDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}

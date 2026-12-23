// <copyright file="ListPagoPaFdrFlowsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ListPagoPaFdrFlowsQuery"/>.</summary>
/// <param name="flows">The flows.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="reader">The reader of the flows.</param>
public sealed class ListPagoPaFdrFlowsQueryHandler(IRepository<PagoPaFdrFlow> flows, IGridQuery gridQuery, PagoPaFlowReader reader)
    : IRequestHandler<ListPagoPaFdrFlowsQuery, GridResult<PagoPaFdrFlowDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PagoPaFdrFlowDto>> Handle(ListPagoPaFdrFlowsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var ordered = flows.Query().OrderByDescending(f => f.FlowDate).ThenByDescending(f => f.CreatedAt).ThenBy(f => f.Id);
        return ExecuteAsync(ordered, request, cancellationToken);
    }

    private async Task<GridResult<PagoPaFdrFlowDto>> ExecuteAsync(IOrderedQueryable<PagoPaFdrFlow> ordered, ListPagoPaFdrFlowsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(ordered, PagoPaListings.FdrFlows, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(reader.Summarize);
    }
}

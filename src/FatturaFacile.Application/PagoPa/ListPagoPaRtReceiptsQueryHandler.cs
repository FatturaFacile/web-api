// <copyright file="ListPagoPaRtReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ListPagoPaRtReceiptsQuery"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPagoPaRtReceiptsQueryHandler(IRepository<PagoPaRtReceipt> receipts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPagoPaRtReceiptsQuery, GridResult<PagoPaRtReceiptDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PagoPaRtReceiptDto>> Handle(ListPagoPaRtReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var ordered = receipts.Query().OrderByDescending(r => r.PaymentTimestamp).ThenBy(r => r.Id);
        return ExecuteAsync(ordered, request, cancellationToken);
    }

    private async Task<GridResult<PagoPaRtReceiptDto>> ExecuteAsync(IOrderedQueryable<PagoPaRtReceipt> ordered, ListPagoPaRtReceiptsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(ordered, PagoPaListings.Receipts, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PagoPaRtReceiptDto>);
    }
}

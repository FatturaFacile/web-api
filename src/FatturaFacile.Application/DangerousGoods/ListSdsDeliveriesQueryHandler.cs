// <copyright file="ListSdsDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the ledger.</summary>
/// <param name="ledger">The ledger dependency.</param>
public sealed class ListSdsDeliveriesQueryHandler(
    SdsLedger ledger)
    : IRequestHandler<ListSdsDeliveriesQuery, GridPagedResult<SdsDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SdsDeliveryDto>> Handle(ListSdsDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<SdsDeliveryDto>> HandleCoreAsync(ListSdsDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var rows = await ledger.ReadAsync(request.Filter, cancellationToken).ConfigureAwait(false);
        return DangerousGoodsPaging.Page(rows, request.Page, request.PerPage);
    }
}

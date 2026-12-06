// <copyright file="ListOrderDispatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Lists the transmissions of an order, the latest first.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="dispatches">The transmissions.</param>
public sealed class ListOrderDispatchesQueryHandler(
    PurchaseOrderAccess access,
    IRepository<PurchaseOrderDispatch> dispatches)
    : IRequestHandler<ListOrderDispatchesQuery, IReadOnlyList<PurchaseOrderDispatchDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseOrderDispatchDto>> Handle(ListOrderDispatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrderDispatchDto>> HandleCoreAsync(ListOrderDispatchesQuery request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await dispatches.ListAsync(d => d.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(d => d.DispatchedAt).ThenByDescending(d => d.Id).Select(FulfilmentPresenter.MapDispatch)];
    }
}

// <copyright file="ListOrderConfirmationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Lists the supplier confirmations of an order with their lines, the latest first.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="reader">The presenter of the confirmations.</param>
public sealed class ListOrderConfirmationsQueryHandler(
    PurchaseOrderAccess access,
    IRepository<PurchaseOrderConfirmation> confirmations,
    OrderConfirmationReader reader)
    : IRequestHandler<ListOrderConfirmationsQuery, IReadOnlyList<PurchaseOrderConfirmationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseOrderConfirmationDto>> Handle(ListOrderConfirmationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrderConfirmationDto>> HandleCoreAsync(ListOrderConfirmationsQuery request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await confirmations.ListAsync(c => c.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync([.. rows.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id)], cancellationToken).ConfigureAwait(false);
    }
}

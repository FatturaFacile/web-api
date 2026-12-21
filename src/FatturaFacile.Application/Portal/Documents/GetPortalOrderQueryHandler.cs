// <copyright file="GetPortalOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="GetPortalOrderQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="orders">The sales order repository.</param>
/// <param name="orderItems">The sales order line repository.</param>
/// <param name="deliveryNotes">The delivery note repository.</param>
public sealed class GetPortalOrderQueryHandler(
    PortalTokenService tokenService,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<DeliveryNote> deliveryNotes)
    : IRequestHandler<GetPortalOrderQuery, PortalOrderDto>
{
    /// <inheritdoc/>
    public Task<PortalOrderDto> Handle(GetPortalOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalOrderDto> HandleCoreAsync(GetPortalOrderQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var order = await orders.GetByIdAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        if (order is null || order.ContactId != session.ContactId || string.Equals(order.Status, SalesOrderStatus.Draft, StringComparison.Ordinal))
        {
            throw PortalErrors.ResourceNotFound("Order not found.");
        }

        var items = await orderItems.ListAsync(item => item.SalesOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        var shipments = await deliveryNotes.ListAsync(
            note => note.SalesOrderId == order.Id,
            cancellationToken).ConfigureAwait(false);

        return PortalOrderMapper.ToOrderDto(order, items, shipments);
    }
}

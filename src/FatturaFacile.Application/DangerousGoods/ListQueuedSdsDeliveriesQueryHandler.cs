// <copyright file="ListQueuedSdsDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Handles <see cref="ListQueuedSdsDeliveriesQuery"/>.</summary>
/// <param name="deliveries">The ledger.</param>
public sealed class ListQueuedSdsDeliveriesQueryHandler(IRepository<CustomerSdsDelivery> deliveries)
    : IRequestHandler<ListQueuedSdsDeliveriesQuery, IReadOnlyList<Guid>>
{
    private const int BatchSize = 100;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Guid>> Handle(ListQueuedSdsDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var queued = await deliveries.ListAsync(d => d.DeliveryStatus == "queued", cancellationToken).ConfigureAwait(false);
        return [.. queued.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id).Take(BatchSize).Select(d => d.Id)];
    }
}

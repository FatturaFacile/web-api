// <copyright file="DiscardPosOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="DiscardPosOrderCommand"/>. A completed sale is never deleted.</summary>
/// <param name="orders">The orders.</param>
/// <param name="lines">The order lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DiscardPosOrderCommandHandler(IRepository<PosOrder> orders, IRepository<PosOrderLine> lines, IUnitOfWork unitOfWork) : IRequestHandler<DiscardPosOrderCommand>
{
    /// <inheritdoc/>
    public Task Handle(DiscardPosOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DiscardPosOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosOrder), request.Id);
        if (PosOrderStatuses.IsSettled(order.Status))
        {
            throw new ConflictException(
                "pos_order_already_completed",
                "The order is already completed.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = order.OrderNumber });
        }

        foreach (var line in await lines.ListAsync(l => l.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        orders.Remove(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

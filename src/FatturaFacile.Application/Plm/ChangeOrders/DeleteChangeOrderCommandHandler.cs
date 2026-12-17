// <copyright file="DeleteChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Deletes a draft with its steps and links.</summary>
/// <param name="store">The store.</param>
/// <param name="orders">The orders.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DeleteChangeOrderCommandHandler(ChangeOrderStore store, IRepository<ChangeOrder> orders, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteChangeOrderCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteChangeOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(order.Status, ChangeOrderVocabulary.Draft, StringComparison.Ordinal))
        {
            throw PlmErrors.OrderNotDraft();
        }

        await store.RemoveLinksAsync(order.Id, cancellationToken).ConfigureAwait(false);
        orders.Remove(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

// <copyright file="CancelChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Cancels a draft, in review or approved order.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class CancelChangeOrderCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelChangeOrderCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(CancelChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(CancelChangeOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (order.Status is not (ChangeOrderVocabulary.Draft or ChangeOrderVocabulary.InReview or ChangeOrderVocabulary.Approved))
        {
            throw PlmErrors.OrderCannotCancel();
        }

        order.Status = ChangeOrderVocabulary.Cancelled;
        order.WorkflowStage = ChangeOrderVocabulary.StageCancelled;
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

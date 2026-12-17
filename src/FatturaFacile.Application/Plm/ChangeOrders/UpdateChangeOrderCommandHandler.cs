// <copyright file="UpdateChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Changes a draft.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class UpdateChangeOrderCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateChangeOrderCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(UpdateChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(UpdateChangeOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(order.Status, ChangeOrderVocabulary.Draft, StringComparison.Ordinal))
        {
            throw PlmErrors.OrderNotDraft();
        }

        ChangeOrderWriter.Apply(order, request);
        await store.EnsureCodeFreeAsync(order.Code, order.Id, cancellationToken).ConfigureAwait(false);
        await store.ReplaceLinksAsync(order, request, cancellationToken).ConfigureAwait(false);
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

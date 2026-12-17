// <copyright file="CreateChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Creates a draft; a safety fix blocks the old stock at once.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class CreateChangeOrderCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateChangeOrderCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(CreateChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(CreateChangeOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new ChangeOrder { RequestedBy = currentUser.UserId };
        ChangeOrderWriter.Apply(order, request);
        order.IsSafetyImmediateCutover = request.IsSafetyImmediateCutover.Value
            ?? string.Equals(order.ChangeReason, ChangeOrderVocabulary.SafetyFix, StringComparison.Ordinal);
        if (order.IsSafetyImmediateCutover)
        {
            order.ExistingStockDispositionRule = ChangeOrderVocabulary.ScrapImmediately;
        }

        await store.EnsureCodeFreeAsync(order.Code, order.Id, cancellationToken).ConfigureAwait(false);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        await store.ReplaceLinksAsync(order, request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

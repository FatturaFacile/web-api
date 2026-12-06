// <copyright file="GetPurchaseOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Handles <see cref="GetPurchaseOrderQuery"/>.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetPurchaseOrderQueryHandler(IRepository<PurchaseOrder> orders, PurchaseOrderAssembler assembler) : IRequestHandler<GetPurchaseOrderQuery, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(GetPurchaseOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseOrder), id);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

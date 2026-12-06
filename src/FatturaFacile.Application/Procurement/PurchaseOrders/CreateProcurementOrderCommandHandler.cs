// <copyright file="CreateProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Creates a draft purchase order with its lines.
/// </summary>
/// <param name="writer">The writer of the order and its lines.</param>
/// <param name="loader">The loader of the related rows.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProcurementOrderCommandHandler(PurchaseOrderWriter writer, PurchaseOrderLoader loader, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProcurementOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(CreateProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(CreateProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await writer.CreateAsync(request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

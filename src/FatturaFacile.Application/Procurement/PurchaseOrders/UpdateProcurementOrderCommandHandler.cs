// <copyright file="UpdateProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Changes a draft purchase order (given lines replace the current ones).
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="writer">The writer of the order and its lines.</param>
/// <param name="loader">The loader of the related rows.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateProcurementOrderCommandHandler(PurchaseOrderAccess access, PurchaseOrderWriter writer, PurchaseOrderLoader loader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProcurementOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(UpdateProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(UpdateProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderGuard.RequireEditable(order);
        await writer.UpdateAsync(order, request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="DeleteProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Deletes a draft purchase order. Unlike Laravel (which leaves the agreement as it was) the agreement gets back what the
/// lines of the order consumed.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="consumption">The release of the agreement consumption.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteProcurementOrderCommandHandler(PurchaseOrderAccess access, IRepository<PurchaseOrder> orders, PurchaseOrderContractConsumption consumption, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProcurementOrderCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderGuard.RequireEditable(order);
        await consumption.ReleaseAsync(order, cancellationToken).ConfigureAwait(false);
        orders.Remove(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

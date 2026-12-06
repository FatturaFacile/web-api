// <copyright file="DeleteSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="DeleteSalesOrderCommand"/>: the order is soft deleted; its lines stay stored, hidden with it.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSalesOrderCommandHandler(
    IRepository<SalesOrder> orders,
    SalesOrderLineStore lines,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSalesOrderCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), id);
        var rows = await lines.ListAsync(id, cancellationToken).ConfigureAwait(false);
        SalesOrderLifecycleRules.AssertDeletable(rows);
        orders.Remove(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

// <copyright file="ConfirmSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ConfirmSalesOrderCommand"/> (Laravel "SalesOrderFulfillmentController::confirm").
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="transitions">The confirmation and cancellation service.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmSalesOrderCommandHandler(
    IRepository<SalesOrder> orders,
    SalesOrderTransitions transitions,
    SalesOrderAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmSalesOrderCommand, SalesOrderDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(ConfirmSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SalesOrderDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), id);
        await transitions.ConfirmAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

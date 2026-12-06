// <copyright file="CancelSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="CancelSalesOrderCommand"/> (Laravel "SalesOrderFulfillmentController::cancel").
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="transitions">The confirmation and cancellation service.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelSalesOrderCommandHandler(
    IRepository<SalesOrder> orders,
    SalesOrderTransitions transitions,
    SalesOrderAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelSalesOrderCommand, SalesOrderDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(CancelSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesOrderDto> HandleCoreAsync(CancelSalesOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), command.Id);
        await transitions.CancelAsync(order, command.Reason!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="ConfirmSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ConfirmSalesOrderCommand"/> (Laravel "SalesOrderFulfillmentController::confirm").
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="margins">The margin documents.</param>
/// <param name="guardrail">The margin guardrail.</param>
/// <param name="transitions">The confirmation and cancellation service.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmSalesOrderCommandHandler(
    IRepository<SalesOrder> orders,
    MarginDocumentLoader margins,
    MarginGuardrail guardrail,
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
        SalesOrderLifecycleRules.AssertConfirmable(order);
        var marginDocument = await margins.LoadAsync(MarginDocumentTypes.SalesOrder, order.Id, cancellationToken).ConfigureAwait(false);
        if (marginDocument is not null)
        {
            await guardrail.AssertDocumentAllowedAsync(MarginDocumentTypes.SalesOrder, marginDocument, cancellationToken).ConfigureAwait(false);
        }

        await transitions.ConfirmAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

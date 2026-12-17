// <copyright file="UpdateOrderLedgerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="UpdateOrderLedgerCommand"/>.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateOrderLedgerCommandHandler(CostLedgerService ledgers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateOrderLedgerCommand, OrderCostLedgerDto>
{
    /// <inheritdoc/>
    public Task<OrderCostLedgerDto> Handle(UpdateOrderLedgerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OrderCostLedgerDto> HandleCoreAsync(UpdateOrderLedgerCommand request, CancellationToken cancellationToken)
    {
        var order = await ledgers.OrderAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        var ledger = await ledgers.EnsureAsync(order, cancellationToken).ConfigureAwait(false);
        if (string.Equals(ledger.Status, LedgerContract.SettledClosed, StringComparison.Ordinal))
        {
            throw CostingErrors.LedgerSettled();
        }

        ledger.ValuationMethod = request.ValuationMethod.Value!;
        ledger.PostToGl = request.PostToGl.Value ?? ledger.PostToGl;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OrderCostLedgerDto>(ledger) with { OrderStatus = order.Status };
    }
}

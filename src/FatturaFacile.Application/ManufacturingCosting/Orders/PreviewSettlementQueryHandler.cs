// <copyright file="PreviewSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="PreviewSettlementQuery"/>.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="planner">The planner.</param>
public sealed class PreviewSettlementQueryHandler(CostLedgerService ledgers, SettlementPlanner planner)
    : IRequestHandler<PreviewSettlementQuery, SettlementPlan>
{
    /// <inheritdoc/>
    public Task<SettlementPlan> Handle(PreviewSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SettlementPlan> HandleCoreAsync(PreviewSettlementQuery request, CancellationToken cancellationToken)
    {
        var order = await ledgers.OrderAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        if (order.IsNotStarted)
        {
            throw CostingErrors.OrderNotCompleted(order.Number, order.Status);
        }

        var ledger = await ledgers.FindAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var method = request.ValuationMethod.Value ?? ledger?.ValuationMethod ?? LedgerContract.StandardCost;
        var plan = await planner.PlanAsync(order, ledger, method, cancellationToken).ConfigureAwait(false);
        return plan with { LedgerId = ledger?.Id, Preview = true };
    }
}

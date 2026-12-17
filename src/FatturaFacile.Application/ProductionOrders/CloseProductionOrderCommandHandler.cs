// <copyright file="CloseProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="CloseProductionOrderCommand"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="costs">The settlements.</param>
/// <param name="access">The manager check.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseProductionOrderCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionOrderCost> costs,
    ManufacturingApprovalAccess access,
    ProductionLedger ledger,
    ProductionOrderReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseProductionOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(CloseProductionOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ProductionOrderCost Cost(ManufacturingProductionOrder order, string element, decimal unit, decimal actual)
    {
        var standard = ProductionAmounts.Money(unit * order.CompletedQuantity);
        return new ProductionOrderCost
        {
            ProductionOrderId = order.Id,
            CostType = element,
            StandardCost = standard,
            ActualCost = ProductionAmounts.Money(actual),
            Variance = ProductionAmounts.Money(actual - standard),
        };
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(CloseProductionOrderCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        store.Transition(order, ManufacturingProductionOrder.Closed);
        var date = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);

        List<ProductionOrderCost> settlement =
        [
            Cost(order, "material", order.StdUnitMaterialCost, order.ActualMaterialCost),
            Cost(order, "labor", order.StdUnitLaborCost, order.ActualLaborCost),
            Cost(order, "overhead", order.StdUnitOverheadCost, order.ActualOverheadCost),
            Cost(order, "subcontract", order.StdUnitSubcontractCost, order.ActualSubcontractCost),
        ];
        var residual = ProductionAmounts.Money(order.WipBalance);
        settlement[0].Variance += residual - settlement.Sum(c => c.Variance);
        var journal = await ledger.PostVariancesAsync(order, settlement, date, cancellationToken).ConfigureAwait(false);
        foreach (var cost in settlement)
        {
            cost.JournalEntryId = journal;
            await costs.AddAsync(cost, cancellationToken).ConfigureAwait(false);
        }

        order.MaterialVariance = settlement[0].Variance;
        order.LaborVariance = settlement[1].Variance;
        order.OverheadVariance = settlement[2].Variance;
        order.SubcontractVariance = settlement[3].Variance;
        order.StandardCostTotal = settlement.Sum(c => c.StandardCost);
        order.ActualCostTotal = ProductionAmounts.Money(order.ActualCost);
        order.VarianceTotal = residual;
        order.VarianceJournalEntryId = journal;
        order.ClosedAt = clock.UtcNow;
        order.ClosedBy = currentUser.UserId;
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

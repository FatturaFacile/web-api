// <copyright file="ProductionOrderCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Closes a completed order: records the cost elements and clears the variances.</summary>
/// <param name="store">The order store.</param>
/// <param name="costs">The cost elements.</param>
/// <param name="ledger">The accounting.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ProductionOrderCloser(
    ProductionOrderStore store,
    IRepository<ProductionOrderCost> costs,
    ProductionLedger ledger,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Closes at standard cost, posting the variance of the whole work in progress. Not saved.</summary>
    /// <param name="order">The completed order.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task CloseAsync(ManufacturingProductionOrder order, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return CloseCoreAsync(order, date, cancellationToken);
    }

    /// <summary>Closes an order whose work in progress was already capitalised; nothing is posted. Not saved.</summary>
    /// <param name="order">The completed order.</param>
    /// <param name="journalEntryId">The settlement entry.</param>
    /// <param name="totalVariance">The variance of the settlement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task CloseCapitalisedAsync(ManufacturingProductionOrder order, Guid? journalEntryId, decimal totalVariance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return CloseCapitalisedCoreAsync(order, journalEntryId, totalVariance, cancellationToken);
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

    private static List<ProductionOrderCost> Elements(ManufacturingProductionOrder order) =>
    [
        Cost(order, "material", order.StdUnitMaterialCost, order.ActualMaterialCost),
        Cost(order, "labor", order.StdUnitLaborCost, order.ActualLaborCost),
        Cost(order, "overhead", order.StdUnitOverheadCost, order.ActualOverheadCost),
        Cost(order, "subcontract", order.StdUnitSubcontractCost, order.ActualSubcontractCost),
    ];

    private async Task CloseCoreAsync(ManufacturingProductionOrder order, DateOnly date, CancellationToken cancellationToken)
    {
        store.Transition(order, ManufacturingProductionOrder.Closed);
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var settlement = Elements(order);
        var residual = ProductionAmounts.Money(order.WipBalance);
        settlement[0].Variance += residual - settlement.Sum(c => c.Variance);
        var journal = await ledger.PostVariancesAsync(order, settlement, date, cancellationToken).ConfigureAwait(false);
        await RecordAsync(order, settlement, journal, residual, cancellationToken).ConfigureAwait(false);
    }

    private Task CloseCapitalisedCoreAsync(ManufacturingProductionOrder order, Guid? journalEntryId, decimal totalVariance, CancellationToken cancellationToken)
    {
        store.Transition(order, ManufacturingProductionOrder.Closed);
        return RecordAsync(order, Elements(order), journalEntryId, ProductionAmounts.Money(totalVariance), cancellationToken);
    }

    private async Task RecordAsync(ManufacturingProductionOrder order, List<ProductionOrderCost> settlement, Guid? journal, decimal totalVariance, CancellationToken cancellationToken)
    {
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
        order.VarianceTotal = totalVariance;
        order.VarianceJournalEntryId = journal;
        order.ClosedAt = clock.UtcNow;
        order.ClosedBy = currentUser.UserId;
        store.Save(order);
    }
}

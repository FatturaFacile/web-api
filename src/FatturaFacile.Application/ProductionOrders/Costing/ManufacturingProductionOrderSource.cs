// <copyright file="ManufacturingProductionOrderSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Costing;

/// <summary>The production orders of the manufacturing module, as manufacturing costing sees them.</summary>
/// <param name="orders">The orders.</param>
/// <param name="items">The manufacturing items.</param>
/// <param name="centers">The work centers.</param>
/// <param name="reader">The order descriptions.</param>
/// <param name="store">The order store.</param>
/// <param name="ledger">The accounting.</param>
/// <param name="secondary">The secondary outputs.</param>
/// <param name="closer">The closing.</param>
/// <param name="revaluator">The actual cost revaluation.</param>
/// <param name="issuer">The stock lookups.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ManufacturingProductionOrderSource(
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ManufacturingItem> items,
    IRepository<ManufacturingWorkCenter> centers,
    ProductionCostingReader reader,
    ProductionOrderStore store,
    ProductionLedger ledger,
    ProductionSecondaryOutputReceiver secondary,
    ProductionOrderCloser closer,
    FinishedGoodsRevaluator revaluator,
    ProductionStockIssuer issuer) : IProductionOrderSource
{
    /// <inheritdoc/>
    public async Task<CostingOrder?> FindOrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) is { } order
            ? (await reader.DescribeAsync([order], cancellationToken).ConfigureAwait(false))[0]
            : null;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingOrder>> ListOrdersAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orderIds);
        return ListOrdersCoreAsync(orderIds, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingWorkCenter>> ListWorkCentersAsync(IReadOnlyCollection<Guid> workCenterIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(workCenterIds);
        return ListWorkCentersCoreAsync(workCenterIds, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid?> PostWipAsync(ProductionWipPosting posting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(posting);
        return PostWipCoreAsync(posting, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ProductionSettlementResult> SettleAsync(ProductionSettlement settlement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return SettleCoreAsync(settlement, cancellationToken);
    }

    private async Task<IReadOnlyList<CostingOrder>> ListOrdersCoreAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken cancellationToken)
    {
        var wanted = orderIds.ToList();
        var found = await orders.ListAsync(o => wanted.Contains(o.Id), cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(found, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<CostingWorkCenter>> ListWorkCentersCoreAsync(IReadOnlyCollection<Guid> workCenterIds, CancellationToken cancellationToken)
    {
        var wanted = workCenterIds.ToList();
        var found = await centers.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return [.. found.Select(c => new CostingWorkCenter(c.Id, c.WorkCenterCode, c.Name, c.DepartmentCode, c.HourlySetupCostRate, c.HourlyMachineRunCostRate))];
    }

    private async Task<Guid?> PostWipCoreAsync(ProductionWipPosting posting, CancellationToken cancellationToken)
    {
        var order = await store.RequireOpenAsync(posting.OrderId, cancellationToken).ConfigureAwait(false);
        var amount = ProductionAmounts.Money(posting.Amount);
        Guid? journal;
        if (string.Equals(posting.EntryType, LedgerContract.ByProductRecovery, StringComparison.Ordinal))
        {
            journal = await secondary.ReceiveAsync(order, posting.ItemId!.Value, posting.Quantity, amount, posting.PostingDate, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            journal = await ledger.PostAbsorptionAsync(order, posting.EntryType, amount, posting.PostingDate, posting.Description, cancellationToken).ConfigureAwait(false);
            if (string.Equals(posting.EntryType, LedgerContract.LaborTime, StringComparison.Ordinal))
            {
                order.ActualLaborCost += amount;
            }
            else
            {
                order.ActualOverheadCost += amount;
            }
        }

        store.Save(order);
        return journal;
    }

    private async Task<ProductionSettlementResult> SettleCoreAsync(ProductionSettlement settlement, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(settlement.OrderId, cancellationToken).ConfigureAwait(false);
        var coProducts = new Dictionary<Guid, Guid?>();
        foreach (var receipt in settlement.CoProducts)
        {
            coProducts[receipt.ItemId] = await secondary.ReceiveAsync(order, receipt.ItemId, receipt.Quantity, receipt.AllocatedCost, settlement.PostingDate, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(settlement.ValuationMethod, LedgerContract.ActualCost, StringComparison.Ordinal))
        {
            await closer.CloseAsync(order, settlement.PostingDate, cancellationToken).ConfigureAwait(false);
            return new(coProducts, order.VarianceJournalEntryId, Capitalized: 0m, CapitalizationJournalEntryId: null, Remainder: 0m);
        }

        var item = await items.GetByIdAsync(order.ItemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var stockItem = await issuer.RequireStockItemAsync(item, cancellationToken).ConfigureAwait(false);
        var residual = ProductionAmounts.Money(order.WipBalance);
        var (capitalized, remainder) = await revaluator.RevalueAsync(order, stockItem, residual, cancellationToken).ConfigureAwait(false);
        var capitalization = await ledger.PostCapitalizationAsync(order, capitalized, settlement.PostingDate, cancellationToken).ConfigureAwait(false);
        Guid? variance = null;
        if (remainder != 0m)
        {
            ProductionOrderCost[] rest = [new() { ProductionOrderId = order.Id, CostType = "material", Variance = remainder }];
            variance = await ledger.PostVariancesAsync(order, rest, settlement.PostingDate, cancellationToken).ConfigureAwait(false);
        }

        order.ReceivedValue += residual;
        await closer.CloseCapitalisedAsync(order, variance ?? capitalization, settlement.TotalVariance, cancellationToken).ConfigureAwait(false);
        return new(coProducts, variance, capitalized, capitalization, remainder);
    }
}

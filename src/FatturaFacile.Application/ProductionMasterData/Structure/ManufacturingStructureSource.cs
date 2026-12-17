// <copyright file="ManufacturingStructureSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Structure;

/// <summary>The production structure of the manufacturing master data.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="coProducts">The co-products.</param>
/// <param name="exploder">The bill reader.</param>
/// <param name="catalog">The routing finder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ManufacturingStructureSource(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingBomCoProduct> coProducts,
    BomExploder exploder,
    RoutingCatalog catalog,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IProductionStructureSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CostingItem>> ListActiveItemsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return ListActiveItemsAsyncCoreAsync(ids, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CostingItem?> FindItemAsync(Guid id, CancellationToken cancellationToken) =>
        await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } item ? ToCosting(item) : null;

    /// <inheritdoc/>
    public async Task<CostingBom?> FindEffectiveBomAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken)
    {
        if (await exploder.FindEffectiveAsync(itemId, date, cancellationToken).ConfigureAwait(false) is not { } bom)
        {
            return null;
        }

        var lines = await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false);
        var outputs = await coProducts.ListAsync(c => c.BomId == bom.Id, cancellationToken).ConfigureAwait(false);
        return new CostingBom(
            bom.Id,
            bom.BaseQuantity,
            [.. lines.Select(l => new CostingBomComponent(l.ComponentItemId, l.GrossQuantity(1m), l.ScrapPercentage))],
            [.. outputs.OrderBy(c => c.Id).Select(c => new CostingBomOutput(c.ProductItemId, c.ProductType, c.OutputRatioQty, c.CostAllocationPercentage))]);
    }

    /// <inheritdoc/>
    public Task<CostingRouting?> FindEffectiveRoutingAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken) =>
        catalog.FindCostingAsync(itemId, date, cancellationToken);

    /// <inheritdoc/>
    public Task<bool> BomExistsAsync(Guid bomId, CancellationToken cancellationToken) => boms.AnyAsync(b => b.Id == bomId, cancellationToken);

    /// <inheritdoc/>
    public Task PublishStandardCostsAsync(IReadOnlyList<PublishedStandardCost> costs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(costs);
        return PublishStandardCostsAsyncCoreAsync(costs, cancellationToken);
    }

    private static CostingItem ToCosting(ManufacturingItem item) => new(
        item.Id,
        item.ItemCode,
        item.Name,
        string.Equals(item.EffectiveProcurementType, ManufacturingVocabulary.Buy, StringComparison.Ordinal),
        item.StandardUnitCost,
        item.CurrentCost);

    private async Task<IReadOnlyList<CostingItem>> ListActiveItemsAsyncCoreAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.ToList();
        var rows = await items.ListAsync(i => i.IsActive && (wanted.Count == 0 || wanted.Contains(i.Id)), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(i => i.ItemCode, StringComparer.Ordinal).Select(ToCosting)];
    }

    private async Task PublishStandardCostsAsyncCoreAsync(IReadOnlyList<PublishedStandardCost> costs, CancellationToken cancellationToken)
    {
        foreach (var cost in costs)
        {
            if (await items.GetByIdAsync(cost.ItemId, cancellationToken).ConfigureAwait(false) is not { } item)
            {
                continue;
            }

            item.StandardMaterialCost = cost.Material;
            item.StandardLaborCost = cost.Labor;
            item.StandardOverheadCost = cost.Overhead;
            item.StandardSubcontractCost = cost.Subcontracting;
            item.StandardCost = cost.Total;
            item.StandardCostRolledUpAt = clock.UtcNow;
            items.Update(item);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

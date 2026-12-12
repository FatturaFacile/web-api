// <copyright file="FefoAllocationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Chooses the lots (and bins) that serve a quantity, first expired first out or first in first out, for a customer (the legacy
/// "FefoFifoAllocationEngine"). Stock that cannot be shipped is filtered out and counted by reason (locked bin, quarantine or scrap area,
/// blocked or expired lot, below the minimum residual shelf life of the customer), so a shortfall can say whether stock exists but fails the
/// agreement.
/// </summary>
/// <param name="quants">The stock on hand.</param>
/// <param name="lots">The lots.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The locator of the bins.</param>
/// <param name="rules">The resolver of the minimum residual shelf life.</param>
/// <param name="clock">The clock.</param>
public sealed class FefoAllocationEngine(
    IRepository<StockQuant> quants,
    IRepository<StockLot> lots,
    IRepository<WarehouseBin> bins,
    BinLocator locator,
    ShelfLifeRuleResolver rules,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The reason of stock in a locked bin.
    /// </summary>
    public const string BinLocked = "bin_locked";

    /// <summary>
    /// The reason of stock in a quarantine, scrap or transit zone.
    /// </summary>
    public const string RestrictedZone = "restricted_zone";

    /// <summary>
    /// The reason of stock of a blocked, quarantined or recalled lot.
    /// </summary>
    public const string LotBlocked = "lot_blocked";

    /// <summary>
    /// The reason of stock of an expired lot.
    /// </summary>
    public const string Expired = "expired";

    /// <summary>
    /// The reason of stock that fails the minimum residual shelf life.
    /// </summary>
    public const string BelowMinShelfLife = "below_min_shelf_life";

    private static readonly string[] Reasons = [BinLocked, RestrictedZone, LotBlocked, Expired, BelowMinShelfLife];

    /// <summary>
    /// Plans the allocation of a quantity.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="warehouse">The warehouse to pick from.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="sale">The customer and sales channel of the sale.</param>
    /// <param name="reference">The day the residual shelf life is measured at, or <see langword="null"/> for today.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<FefoPlanDto> PlanAsync(StockItem item, Warehouse warehouse, decimal quantity, (Guid? CustomerId, string? SalesChannel) sale, DateOnly? reference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(warehouse);
        return PlanCoreAsync(item, warehouse, quantity, sale, reference, cancellationToken);
    }

    /// <summary>
    /// Lists the stock of an item that can be shipped, in picking order, to check a manual pick against the recommended sequence.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="requirement">The minimum residual shelf life.</param>
    /// <param name="reference">The day the residual shelf life is measured at.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock that can be shipped, in picking order.</returns>
    public Task<IReadOnlyList<FefoCandidate>> EligibleInOrderAsync(StockItem item, Warehouse warehouse, ShelfLifeRequirement requirement, DateOnly reference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(warehouse);
        return EligibleCoreAsync(item, warehouse, requirement, reference, cancellationToken);
    }

    private static string Four(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static string? ExclusionOf(FefoCandidate candidate, (bool Locked, string ZoneType) bin, DateOnly today, ShelfLifeRequirement requirement)
    {
        if (bin.Locked)
        {
            return BinLocked;
        }

        if (WarehouseZone.BlockedTypes.Contains(bin.ZoneType, StringComparer.Ordinal))
        {
            return RestrictedZone;
        }

        if (candidate.Lot is not { } lot || candidate.Assessment is not { } assessment)
        {
            return null;
        }

        var status = lot.EffectiveComplianceStatus(today);
        var restricted = lot.IsQuarantined || StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal);
        var statusExpired = string.Equals(status, StockLot.ComplianceExpired, StringComparison.Ordinal);
        return (restricted, statusExpired, assessment.RemainingDays < 0, ShelfLifeCalculator.Compliance(assessment, requirement).Compliant) switch
        {
            (true, true, _, _) => Expired,
            (true, false, _, _) => LotBlocked,
            (_, _, true, _) => Expired,
            (_, _, _, false) => BelowMinShelfLife,
            _ => null,
        };
    }

    private static DateOnly Received(FefoCandidate candidate) =>
        DateOnly.FromDateTime((candidate.Lot?.ReceivedAt ?? candidate.Lot?.CreatedAt ?? candidate.Quant.CreatedAt ?? DateTime.MinValue).Date);

    private static IEnumerable<FefoCandidate> Order(List<FefoCandidate> eligible, string strategy)
    {
        var lastDate = DateOnly.MaxValue;
        return strategy switch
        {
            StockAllocationPlanner.Fefo => eligible
                .OrderBy(c => c.Lot?.ExpirationDate ?? lastDate)
                .ThenBy(c => c.Lot?.BestBeforeDate ?? lastDate)
                .ThenBy(Received)
                .ThenBy(c => c.Lot?.Id ?? Guid.Empty)
                .ThenBy(c => c.Quant.Id),
            StockAllocationPlanner.Lifo => eligible
                .OrderByDescending(Received)
                .ThenByDescending(c => c.Lot?.ProductionDate ?? c.Lot?.ManufacturingDate ?? DateOnly.MinValue)
                .ThenByDescending(c => c.Lot?.Id ?? Guid.Empty)
                .ThenByDescending(c => c.Quant.Id),
            _ => eligible
                .OrderBy(Received)
                .ThenBy(c => c.Lot?.ProductionDate ?? c.Lot?.ManufacturingDate ?? lastDate)
                .ThenBy(c => c.Lot?.Id ?? Guid.Empty)
                .ThenBy(c => c.Quant.Id),
        };
    }

    private static FefoPlanLineDto LineOf(FefoCandidate candidate, decimal quantity)
    {
        var assessment = candidate.Assessment;
        return new FefoPlanLineDto(
            candidate.Quant.Id,
            candidate.Quant.WarehouseBinId,
            candidate.BinCode,
            candidate.Lot?.Id,
            candidate.Lot?.LotNumber,
            Four(quantity),
            candidate.Lot?.ExpirationDate,
            candidate.Lot?.BestBeforeDate,
            assessment?.GoverningDate,
            assessment?.RemainingDays,
            assessment?.TotalDays,
            assessment?.ResidualPercent,
            assessment?.TrafficLight);
    }

    private async Task<IReadOnlyList<FefoCandidate>> EligibleCoreAsync(StockItem item, Warehouse warehouse, ShelfLifeRequirement requirement, DateOnly reference, CancellationToken cancellationToken) =>
        (await ClassifyAsync(item, warehouse, requirement, reference, cancellationToken).ConfigureAwait(false)).Eligible;

    private async Task<FefoPlanDto> PlanCoreAsync(StockItem item, Warehouse warehouse, decimal quantity, (Guid? CustomerId, string? SalesChannel) sale, DateOnly? referenceDate, CancellationToken cancellationToken)
    {
        var requirement = await rules.ResolveAsync(item, sale.CustomerId, sale.SalesChannel, cancellationToken).ConfigureAwait(false);
        var reference = referenceDate ?? DateOnly.FromDateTime(clock.UtcNow);
        var classified = await ClassifyAsync(item, warehouse, requirement, reference, cancellationToken).ConfigureAwait(false);
        var requested = InventoryMath.Quantity(quantity);
        var remaining = requested;
        var lines = new List<FefoPlanLineDto>();
        foreach (var candidate in classified.Eligible)
        {
            if (remaining <= 0m)
            {
                break;
            }

            var share = Math.Min(candidate.Available, remaining);
            lines.Add(LineOf(candidate, share));
            remaining -= share;
        }

        var shortfall = remaining > 0m
            ? new FefoShortfallDto(
                Four(requested),
                Four(remaining),
                Four(classified.Physical),
                Four(classified.Compliant),
                classified.Excluded.ToDictionary(e => e.Key, e => Four(e.Value), StringComparer.Ordinal),
                classified.Excluded[BelowMinShelfLife] > 0m)
            : null;
        return new FefoPlanDto(StockAllocationPlanner.StrategyFor(item, warehouse), requirement, reference, Four(requested), Four(requested - remaining), Four(remaining), lines, shortfall);
    }

    private async Task<FefoClassification> ClassifyAsync(StockItem item, Warehouse warehouse, ShelfLifeRequirement requirement, DateOnly reference, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var held = (await quants.ListAsync(q => q.StockItemId == itemId, cancellationToken).ConfigureAwait(false)).Where(q => q.QuantityOnHand > q.QuantityReserved).ToList();
        var binIds = held.Select(q => q.WarehouseBinId).Distinct().ToArray();
        var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var binRows = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        var lotIds = held.Where(q => q.LotId is not null).Select(q => q.LotId!.Value).Distinct().ToArray();
        var lotRows = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var today = DateOnly.FromDateTime(clock.UtcNow);

        var excluded = Reasons.ToDictionary(r => r, _ => 0m, StringComparer.Ordinal);
        var eligible = new List<FefoCandidate>();
        var physical = 0m;
        foreach (var quant in held.Where(q => located.TryGetValue(q.WarehouseBinId, out var place) && place.WarehouseId == warehouse.Id))
        {
            var lot = quant.LotId is { } lotId && lotRows.TryGetValue(lotId, out var found) ? found : null;
            var assessment = lot is null ? null : ShelfLifeCalculator.Assess(ShelfLifeCalculator.GoverningDate(lot.ExpirationDate, lot.BestBeforeDate, item.ExpiryBasis), lot.ProductionDate ?? lot.ManufacturingDate, item.ShelfLifeDays, reference);
            var bin = binRows.GetValueOrDefault(quant.WarehouseBinId);
            var candidate = new FefoCandidate(quant, lot, assessment, quant.QuantityAvailable, bin?.Code ?? string.Empty);
            physical += candidate.Available;
            var reason = ExclusionOf(candidate, (bin?.IsLocked ?? false, located[quant.WarehouseBinId].ZoneType), today, requirement);
            if (reason is null)
            {
                eligible.Add(candidate);
            }
            else
            {
                excluded[reason] += candidate.Available;
            }
        }

        var ordered = Order(eligible, StockAllocationPlanner.StrategyFor(item, warehouse)).ToList();
        return new FefoClassification(ordered, excluded, physical, ordered.Sum(c => c.Available));
    }
}

// <copyright file="ConsumptionPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Allocates a declared consumption to the oldest delivery notes, and tells which products need a restock.
/// </summary>
/// <param name="ledger">The lot quantities.</param>
/// <param name="views">The names.</param>
public sealed class ConsumptionPlanner(ConsignmentLedger ledger, ConsignmentViews views)
{
    /// <summary>Plans a declaration.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="mode">"direct" or "shelf_difference".</param>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The agreement is terminated.</exception>
    public Task<ConsumptionPlan> PlanAsync(
        ConsignmentAgreement agreement,
        string mode,
        IReadOnlyList<ConsumptionLineInput> lines,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(lines);
        return string.Equals(agreement.Status, ConsignmentVocabulary.Terminated, StringComparison.Ordinal)
            ? throw ConsignmentViolations.Rule("AGREEMENT_NOT_ACTIVE")
            : PlanCoreAsync(agreement, mode, lines, cancellationToken);
    }

    /// <summary>The products of the agreement at or below the restock threshold.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="pending">Allocations not yet posted.</param>
    /// <param name="productIds">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts.</returns>
    public Task<IReadOnlyList<ConsignmentReplenishmentDto>> AlertsAsync(
        ConsignmentAgreement agreement,
        IReadOnlyList<LotAllocation> pending,
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(pending);
        return BuildAlertsAsync(agreement, pending, productIds, cancellationToken);
    }

    private async Task<IReadOnlyList<ConsignmentReplenishmentDto>> BuildAlertsAsync(
        ConsignmentAgreement agreement,
        IReadOnlyList<LotAllocation> pending,
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken)
    {
        if (agreement.MinStockThreshold is not { } minimum)
        {
            return [];
        }

        var open = await ledger.OpenLotsAsync(agreement.Id, productId: null, cancellationToken).ConfigureAwait(false);
        var items = await views.ProductsAsync(productIds, cancellationToken).ConfigureAwait(false);
        var partners = await views.PartnersAsync([agreement.PartnerId], cancellationToken).ConfigureAwait(false);
        var alerts = new List<ConsignmentReplenishmentDto>();
        foreach (var (productId, product) in items)
        {
            var remaining = Math.Max(
                0m,
                open.Where(l => l.ProductId == productId).Sum(l => l.RemainingQuantity) - pending.Where(a => a.ProductId == productId).Sum(a => a.Quantity));
            if (remaining > minimum)
            {
                continue;
            }

            alerts.Add(new ConsignmentReplenishmentDto
            {
                AgreementId = agreement.Id,
                PartnerName = ConsignmentViews.NameOf(partners.GetValueOrDefault(agreement.PartnerId)),
                Direction = agreement.Direction,
                ProductId = productId,
                ProductName = product.Name,
                RemainingQty = remaining,
                MinStockThreshold = minimum,
                MaxStockThreshold = agreement.MaxStockThreshold,
                SuggestedQty = Math.Max(0m, (agreement.MaxStockThreshold ?? (minimum * 2m)) - remaining),
            });
        }

        return alerts;
    }

    private async Task<ConsumptionPlan> PlanCoreAsync(
        ConsignmentAgreement agreement,
        string mode,
        IReadOnlyList<ConsumptionLineInput> lines,
        CancellationToken cancellationToken)
    {
        var shelf = string.Equals(mode, ConsignmentVocabulary.ShelfDifferenceMode, StringComparison.Ordinal);
        var items = await views.ProductsAsync(lines.Select(l => l.ProductId.GetValueOrDefault()), cancellationToken).ConfigureAwait(false);
        var planned = new List<ConsignmentConsumptionLineDto>();
        var allocations = new List<LotAllocation>();
        foreach (var line in lines)
        {
            var productId = line.ProductId.GetValueOrDefault();
            if (!items.TryGetValue(productId, out var product))
            {
                throw ConsignmentStockErrors.UnknownReference("product_id");
            }

            var lots = await ledger.OpenLotsAsync(agreement.Id, productId, cancellationToken).ConfigureAwait(false);
            var open = lots.Sum(l => l.RemainingQuantity);
            var counted = shelf ? line.CountedRemainingQty ?? throw ConsignmentViolations.Rule("COUNT_REQUIRED") : (decimal?)null;
            var consumed = counted is { } count ? ConsignmentRules.ShelfDifference(open, count) : line.ConsumedQty.GetValueOrDefault();
            var taken = consumed > 0m ? FifoAllocator.Allocate(ConsignmentLedger.Balances(lots), consumed) : [];
            allocations.AddRange(taken);
            planned.Add(new ConsignmentConsumptionLineDto(productId, product.Name, open, counted, consumed, [.. taken.Select(ConsignmentAllocationDto.From)]));
        }

        return new ConsumptionPlan(planned, allocations);
    }
}

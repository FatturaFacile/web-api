// <copyright file="CrossDockAdrGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Applies the ADR assessment to the load of a cross-dock order (Laravel "AdrLoadGuard" in "block" mode).
/// </summary>
/// <param name="assessor">The assessor.</param>
/// <param name="items">The stock items.</param>
/// <param name="clock">The clock.</param>
public sealed class CrossDockAdrGuard(IAdrLoadAssessor assessor, IRepository<StockItem> items, IDateTimeProvider clock)
{
    /// <summary>Assesses the load of the lines and stores it on the order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="enforce">Whether goods that cannot be loaded together refuse the step.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(CrossDockOrder order, IReadOnlyList<CrossDockLine> lines, bool enforce, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(lines);
        return ApplyCoreAsync(order, lines, enforce, cancellationToken);
    }

    private async Task ApplyCoreAsync(CrossDockOrder order, IReadOnlyList<CrossDockLine> lines, bool enforce, CancellationToken cancellationToken)
    {
        var itemIds = lines.Select(l => l.StockItemId).Distinct().ToList();
        var productOf = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .Where(i => i.ProductId is not null)
            .ToDictionary(i => i.Id, i => i.ProductId!.Value);

        // What leaves is the matched quantity; before any match the whole inbound quantity would be consolidated.
        var load = lines
            .Where(l => productOf.ContainsKey(l.StockItemId))
            .Select(l => new AdrLoadItem(productOf[l.StockItemId], l.OutboundQuantity > 0m ? l.OutboundQuantity : l.InboundQuantity))
            .ToList();
        var assessment = load.Count == 0 ? AdrAssessment.None : await assessor.AssessAsync(load, cancellationToken).ConfigureAwait(false);
        if (enforce && assessment.Blocked)
        {
            var pairs = assessment.Violations
                .Where(v => string.Equals(v.Rule, "prohibited", StringComparison.Ordinal))
                .Select(v => $"UN {v.UnNumberA} ({v.ClassA}) / UN {v.UnNumberB} ({v.ClassB})");
            throw CrossDockErrors.AdrBlocked(string.Join("; ", pairs));
        }

        order.StoreAdr(
            new CrossDockAdr(assessment.HasDangerousGoods, decimal.Round(assessment.TotalPoints, 2, MidpointRounding.AwayFromZero), assessment.RequiresFullAdr, assessment.Blocked, JsonSerializer.Serialize(assessment)),
            clock.UtcNow);
    }
}

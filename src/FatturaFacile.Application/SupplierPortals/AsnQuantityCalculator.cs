// <copyright file="AsnQuantityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// How much of every order line can still be announced: the ordered quantity less what was cancelled, received and already
/// on the way on other notices. The over-receipt tolerance extends it as it extends the receivable quantity.
/// </summary>
/// <param name="store">The notices.</param>
/// <param name="orders">The order repositories.</param>
/// <param name="settings">The procurement settings.</param>
public sealed class AsnQuantityCalculator(AsnStore store, OrderCollaborationStore orders, ProcurementSettingsService settings)
{
    /// <summary>Reads the capacity of order lines.</summary>
    /// <param name="supplierId">The supplier of the order.</param>
    /// <param name="lines">The order lines.</param>
    /// <param name="excludeAsnId">A notice whose quantities do not count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The capacity by order line.</returns>
    public Task<IReadOnlyDictionary<Guid, AsnCapacity>> ForLinesAsync(Guid supplierId, IReadOnlyList<PurchaseOrderLine> lines, Guid? excludeAsnId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return ReadAsync(supplierId, lines, excludeAsnId ?? Guid.Empty, cancellationToken);
    }

    private static AsnCapacity Capacity(PurchaseOrderLine line, decimal reserved, decimal tolerance)
    {
        if (line.IsClosed)
        {
            return new AsnCapacity(reserved, 0m, 0m);
        }

        var ordered = line.QuantityOrdered - line.QuantityCancelled;
        var shippable = Math.Max(0m, Math.Max(0m, ordered - line.QuantityReceived) - reserved);
        var extended = ProcurementDecimal.Round(ordered * (1m + (tolerance / 100m)), 4);
        return new AsnCapacity(reserved, shippable, Math.Max(0m, extended - line.QuantityReceived - reserved));
    }

    private async Task<IReadOnlyDictionary<Guid, AsnCapacity>> ReadAsync(Guid supplierId, IReadOnlyList<PurchaseOrderLine> lines, Guid excluded, CancellationToken cancellationToken)
    {
        var supplier = await orders.Suppliers.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false);
        var tolerance = await settings.OverReceiptToleranceAsync(supplier, cancellationToken).ConfigureAwait(false);
        var lineIds = lines.Select(l => l.Id).ToList();
        var announced = await store.Lines.ListAsync(l => lineIds.Contains(l.PurchaseOrderLineId), cancellationToken).ConfigureAwait(false);
        var asnIds = announced.Select(l => l.AsnId).Distinct().ToList();
        var statuses = SupplierAsnStatuses.InTransit.ToList();
        var inTransit = (await store.Asns.ListAsync(a => asnIds.Contains(a.Id) && a.Id != excluded && statuses.Contains(a.Status), cancellationToken).ConfigureAwait(false))
            .Select(a => a.Id)
            .ToHashSet();
        var reserved = announced
            .Where(l => inTransit.Contains(l.AsnId))
            .GroupBy(l => l.PurchaseOrderLineId)
            .ToDictionary(g => g.Key, g => g.Sum(l => Math.Max(0m, l.QuantityShipped - l.QuantityReceived)));
        return lines.ToDictionary(l => l.Id, l => Capacity(l, reserved.GetValueOrDefault(l.Id), tolerance));
    }
}

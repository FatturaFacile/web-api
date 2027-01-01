// <copyright file="RtiDashboardHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Handles <see cref="GetRtiDashboardQuery"/>.</summary>
/// <param name="units">Serialized units of the company.</param>
/// <param name="balances">Custody balances of the company.</param>
/// <param name="billings">Demurrage billings of the company.</param>
/// <param name="pickups">Registers the pickup requests.</param>
/// <param name="views">Builds the read models.</param>
public sealed class RtiDashboardHandler(
    IRepository<RtiSerializedUnit> units,
    IRepository<RtiCustodyBalance> balances,
    IRepository<RtiDemurrageBilling> billings,
    IRepository<RtiPickupRequest> pickups,
    RtiViews views)
    : IRequestHandler<GetRtiDashboardQuery, RtiDashboardDto>
{
    /// <inheritdoc/>
    public async Task<RtiDashboardDto> Handle(GetRtiDashboardQuery request, CancellationToken cancellationToken)
    {
        var all = await units.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var byStatus = all.GroupBy(u => u.Status, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        var types = await views.TypesAsync(cancellationToken).ConfigureAwait(false);
        var held = (await balances.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Where(b => b.QuantityInCustody > 0m || b.AccruedUnbilledDemurrage > 0m)
            .ToList();
        var accrued = held
            .GroupBy(b => types.TryGetValue(b.ContainerTypeId, out var t) ? t.Currency : "EUR", StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(b => b.AccruedUnbilledDemurrage), StringComparer.Ordinal);
        var holders = held
            .GroupBy(b => (b.CounterpartyType, b.CounterpartyId))
            .Select(g => (g.Key.CounterpartyType, g.Key.CounterpartyId, Quantity: g.Sum(b => b.QuantityInCustody), Overdue: g.Sum(b => b.OverdueQuantity)))
            .OrderByDescending(h => h.Quantity)
            .ToList();
        var top = holders.Take(5).ToList();
        var names = await views.NamesAsync(top.Select(h => h.CounterpartyId), cancellationToken).ConfigureAwait(false);
        return new RtiDashboardDto(
            byStatus,
            all.Count,
            held.Sum(b => b.QuantityInCustody),
            held.Sum(b => b.OverdueQuantity),
            holders.Count(h => h.Quantity > 0m),
            accrued,
            await billings.CountAsync(b => b.Status == RtiVocabulary.Draft, cancellationToken).ConfigureAwait(false),
            await billings.CountAsync(b => b.Status == RtiVocabulary.Approved, cancellationToken).ConfigureAwait(false),
            await pickups.CountAsync(p => p.Status == RtiVocabulary.Pending, cancellationToken).ConfigureAwait(false),
            await pickups.CountAsync(p => p.Status == RtiVocabulary.ScheduledOnRoute, cancellationToken).ConfigureAwait(false),
            [.. top.Select(h => new RtiTopHolderDto(h.CounterpartyType, h.CounterpartyId, names.GetValueOrDefault(h.CounterpartyId) ?? string.Empty, h.Quantity, h.Overdue))]);
    }
}

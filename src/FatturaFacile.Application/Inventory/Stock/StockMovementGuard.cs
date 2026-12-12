// <copyright file="StockMovementGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// Refuses movements touching a bin frozen by a physical count, or dated in a closed inventory period of the warehouse.
/// </summary>
/// <param name="locator">The bin locator.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="lines">The count lines.</param>
/// <param name="closings">The period closings.</param>
/// <param name="clock">The clock.</param>
public sealed class StockMovementGuard(
    BinLocator locator,
    IRepository<InventoryCountSession> sessions,
    IRepository<InventoryCountLine> lines,
    IRepository<InventoryPeriodClosing> closings,
    IDateTimeProvider clock)
{
    /// <summary>Throws when a movement between the bins is not allowed today.</summary>
    /// <param name="bins">The source bin first, then the destination bin if there is one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="DomainException">A bin is frozen or the period is closed.</exception>
    public async Task EnsureAsync(IReadOnlyList<WarehouseBin> bins, CancellationToken cancellationToken)
    {
        if (await ViolationAsync(bins, cancellationToken).ConfigureAwait(false) is { } violation)
        {
            throw violation;
        }
    }

    /// <summary>Tells why a movement between the bins is not allowed today.</summary>
    /// <param name="bins">The source bin first, then the destination bin if there is one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The refusal, or <see langword="null"/>.</returns>
    public Task<DomainException?> ViolationAsync(IReadOnlyList<WarehouseBin> bins, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bins);
        return ViolationCoreAsync(bins, cancellationToken);
    }

    private async Task<DomainException?> ViolationCoreAsync(IReadOnlyList<WarehouseBin> bins, CancellationToken cancellationToken)
    {
        var located = await locator.LocateAsync([.. bins.Select(b => b.Id)], cancellationToken).ConfigureAwait(false);
        foreach (var bin in bins)
        {
            if (located.TryGetValue(bin.Id, out var place) && await FreezingAsync(place, cancellationToken).ConfigureAwait(false) is { } session)
            {
                return StockMovementErrors.BinFrozen(bin.Barcode, session.SessionNumber);
            }
        }

        var warehouse = bins.Where(b => located.ContainsKey(b.Id)).Select(b => (Guid?)located[b.Id].WarehouseId).FirstOrDefault();
        if (warehouse is not { } warehouseId)
        {
            return null;
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var closed = await closings.ListAsync(c => c.WarehouseId == warehouseId && c.Status == InventoryPeriodClosing.Closed && c.PeriodEnd >= today, cancellationToken).ConfigureAwait(false);
        return closed.Count == 0 ? null : StockMovementErrors.PeriodClosed(closed.OrderByDescending(c => c.PeriodEnd).First().Period);
    }

    private async Task<InventoryCountSession?> FreezingAsync(BinLocation place, CancellationToken cancellationToken)
    {
        var warehouseId = place.WarehouseId;
        var open = await sessions.ListAsync(
            s => s.FreezesStock && s.WarehouseId == warehouseId && (s.Status == InventoryCountSession.InProgress || s.Status == InventoryCountSession.PendingApproval),
            cancellationToken).ConfigureAwait(false);
        foreach (var session in open.Where(s => s.WarehouseZoneId is null || s.WarehouseZoneId == place.ZoneId))
        {
            if (!string.Equals(session.FreezeScope, InventoryCountSession.ScopeBins, StringComparison.Ordinal))
            {
                return session;
            }

            var sessionId = session.Id;
            var binId = place.BinId;
            if (await lines.AnyAsync(l => l.InventoryCountSessionId == sessionId && l.WarehouseBinId == binId, cancellationToken).ConfigureAwait(false))
            {
                return session;
            }
        }

        return null;
    }
}

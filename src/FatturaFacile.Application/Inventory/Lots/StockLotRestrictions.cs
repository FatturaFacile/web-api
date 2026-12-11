// <copyright file="StockLotRestrictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Blocks, quarantines and releases lots (the legacy "LotRecallService"), optionally with every lot that was made from them.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="links">The genealogy links.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="access">The permission checks.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class StockLotRestrictions(
    IRepository<StockLot> lots,
    IRepository<StockLotLink> links,
    IRepository<StockSerialNumber> serials,
    InventoryManagerAccess access,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The permission that lets a user block, quarantine and release lots.
    /// </summary>
    public const string BlockPermission = "inventory.lots.block";

    /// <summary>
    /// Fails with a 403 unless the current user may block, quarantine and release lots.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not.</exception>
    public async Task EnsureAllowedAsync(CancellationToken cancellationToken)
    {
        if (!await access.HoldsOrDefaultMemberAsync(BlockPermission, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.LotBlockNotAllowed();
        }
    }

    /// <summary>
    /// Loads a lot or fails with a 404.
    /// </summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded lot.</returns>
    /// <exception cref="EntityNotFoundException">There is no such lot.</exception>
    public async Task<StockLot> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), id);

    /// <summary>
    /// Blocks or quarantines a lot, its serial numbers in stock and, on request, every lot made from it.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="status">The restricted status ("quarantine" or "blocked").</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    /// <param name="cascadeDownstream">Whether to restrict the lots made from this one too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lots that were restricted (the given lot first), as the instances that were changed.</returns>
    public Task<IReadOnlyList<StockLot>> RestrictAsync(StockLot lot, string status, string? reason, bool cascadeDownstream, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        ArgumentNullException.ThrowIfNull(status);
        return RestrictCoreAsync(lot, status, reason, cascadeDownstream, cancellationToken);
    }

    /// <summary>
    /// Releases a lot, its restricted serial numbers and, on request, every lot made from it.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="reason">The reason, appended to the notes, or <see langword="null"/>.</param>
    /// <param name="cascadeDownstream">Whether to release the lots made from this one too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lots are released.</returns>
    public Task ReleaseAsync(StockLot lot, string? reason, bool cascadeDownstream, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        return ReleaseCoreAsync(lot, reason, cascadeDownstream, cancellationToken);
    }

    private async Task<IReadOnlyList<StockLot>> RestrictCoreAsync(StockLot lot, string status, string? reason, bool cascadeDownstream, CancellationToken cancellationToken)
    {
        var target = StockLot.BlockStatuses.Contains(status, StringComparer.Ordinal) ? status : StockLot.ComplianceQuarantine;
        var now = clock.UtcNow;
        var affected = await AffectedAsync(lot, cascadeDownstream, cancellationToken).ConfigureAwait(false);
        foreach (var affectedLot in affected)
        {
            var effective = affectedLot.Id != lot.Id && !string.IsNullOrEmpty(reason) ? $"[Cascade from {lot.LotNumber}] {reason}" : reason;
            affectedLot.Block(target, effective, currentUser.UserId, now);
            lots.Update(affectedLot);
        }

        var ids = affected.Select(l => l.Id).ToArray();
        var inStock = await serials.ListAsync(s => s.LotId != null && ids.Contains(s.LotId.Value) && (s.Status == "in_stock" || s.Status == "reserved"), cancellationToken).ConfigureAwait(false);
        foreach (var serial in inStock)
        {
            serial.Restrict(target, reason, currentUser.UserId, now);
            serials.Update(serial);
        }

        return affected;
    }

    private async Task ReleaseCoreAsync(StockLot lot, string? reason, bool cascadeDownstream, CancellationToken cancellationToken)
    {
        var affected = await AffectedAsync(lot, cascadeDownstream, cancellationToken).ConfigureAwait(false);
        foreach (var target in affected)
        {
            target.Release(reason);
            lots.Update(target);
        }

        var ids = affected.Select(l => l.Id).ToArray();
        var restricted = await serials.ListAsync(s => s.LotId != null && ids.Contains(s.LotId.Value) && (s.ComplianceStatus == StockLot.ComplianceQuarantine || s.ComplianceStatus == StockLot.ComplianceBlocked), cancellationToken).ConfigureAwait(false);
        foreach (var serial in restricted)
        {
            serial.ClearRestriction();
            serials.Update(serial);
        }
    }

    private async Task<IReadOnlyList<StockLot>> AffectedAsync(StockLot lot, bool cascadeDownstream, CancellationToken cancellationToken)
    {
        if (!cascadeDownstream)
        {
            return [lot];
        }

        var seen = new HashSet<Guid> { lot.Id };
        var frontier = new List<Guid> { lot.Id };
        while (frontier.Count > 0)
        {
            var current = frontier.ToArray();
            var derived = await links.ListAsync(l => current.Contains(l.ComponentLotId), cancellationToken).ConfigureAwait(false);
            frontier = [.. derived.Select(l => l.LotId).Where(seen.Add)];
        }

        var found = await lots.ListAsync(l => seen.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        return [lot, .. found.Where(l => l.Id != lot.Id).OrderBy(l => l.Id)];
    }
}

// <copyright file="StockSerialRestrictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Blocks, quarantines and releases serial numbers.
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="access">The permission checks.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class StockSerialRestrictions(IRepository<StockSerialNumber> serials, InventoryManagerAccess access, ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>
    /// Fails with a 403 unless the current user may block, quarantine and release serial numbers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user may.</returns>
    /// <exception cref="ForbiddenAccessException">The user may not.</exception>
    public async Task EnsureAllowedAsync(CancellationToken cancellationToken)
    {
        if (!await access.HoldsOrDefaultMemberAsync(InventorySerialErrors.BlockPermission, cancellationToken).ConfigureAwait(false))
        {
            throw InventorySerialErrors.BlockNotAllowed();
        }
    }

    /// <summary>
    /// Loads a serial number or fails with a 404.
    /// </summary>
    /// <param name="id">The serial number record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The serial number.</returns>
    /// <exception cref="EntityNotFoundException">There is no such serial number.</exception>
    public async Task<StockSerialNumber> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await serials.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), id);

    /// <summary>
    /// Quarantines or blocks a serial number.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <param name="status">The restricted status; anything but "blocked" quarantines.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    public void Restrict(StockSerialNumber serial, string status, string? reason)
    {
        ArgumentNullException.ThrowIfNull(serial);
        ArgumentNullException.ThrowIfNull(status);
        var target = StockLot.BlockStatuses.Contains(status, StringComparer.Ordinal) ? status : StockLot.ComplianceQuarantine;
        serial.Restrict(target, reason, currentUser.UserId, clock.UtcNow);
        serials.Update(serial);
    }

    /// <summary>
    /// Releases a serial number and writes the reason in its notes.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    public void Release(StockSerialNumber serial, string? reason)
    {
        ArgumentNullException.ThrowIfNull(serial);
        serial.ClearRestriction();
        if (!string.IsNullOrWhiteSpace(reason))
        {
            serial.SetNotes(string.IsNullOrEmpty(serial.Notes) ? $"Released: {reason}" : $"{serial.Notes}\nReleased: {reason}");
        }

        serials.Update(serial);
    }
}

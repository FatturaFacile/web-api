// <copyright file="InventoryPeriodAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Who may close and reopen an inventory period (the legacy "InventoryPeriodClosingPolicy"): the owner and the admins of the tenant, and
/// the members that were granted "inventory.period.close" or the more restricted "inventory.period.reopen".
/// </summary>
/// <param name="access">The membership checks.</param>
public sealed class InventoryPeriodAccess(InventoryManagerAccess access)
{
    /// <summary>
    /// The permission that closes a period.
    /// </summary>
    public const string ClosePermission = "inventory.period.close";

    /// <summary>
    /// The permission that reopens a period.
    /// </summary>
    public const string ReopenPermission = "inventory.period.reopen";

    /// <summary>
    /// Gets the user that acts.
    /// </summary>
    public Guid? UserId => access.UserId;

    /// <summary>
    /// Fails unless the user may close a period.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is allowed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user may not close periods.</exception>
    public async Task EnsureCloseAsync(CancellationToken cancellationToken)
    {
        if (!await access.HoldsAsync(ClosePermission, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.PeriodCloseNotAllowed();
        }
    }

    /// <summary>
    /// Fails unless the user may reopen a period.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is allowed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user may not reopen periods.</exception>
    public async Task EnsureReopenAsync(CancellationToken cancellationToken)
    {
        if (!await access.HoldsAsync(ReopenPermission, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.PeriodReopenNotAllowed();
        }
    }
}

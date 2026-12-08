// <copyright file="ISdiProgressiveSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// The single per-tenant source of SDI progressives. SDI refuses a file name it has already seen, so the counter never
/// goes back.
/// </summary>
public interface ISdiProgressiveSequence
{
    /// <summary>
    /// Hands out the next progressive and keeps the tenant and configuration counters aligned.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The counter value.</returns>
    public Task<int> NextAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Locks the tenant until the end of the current transaction, so that two requests cannot claim the same invoice.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task completing when the lock is held.</returns>
    public Task LockAsync(Guid tenantId, CancellationToken cancellationToken);
}

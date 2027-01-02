// <copyright file="ISelfBillingLock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// Serialises the steps that hand out numbers or change a status: the row is locked for the rest of the transaction and
/// read again, so that two requests never work on the same state.
/// </summary>
public interface ISelfBillingLock
{
    /// <summary>Locks an agreement, which holds the numbering series, and reloads it.</summary>
    /// <param name="agreement">The tracked agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LockAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken);

    /// <summary>Locks a run and reloads it.</summary>
    /// <param name="run">The tracked run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LockAsync(SelfBillingRun run, CancellationToken cancellationToken);
}

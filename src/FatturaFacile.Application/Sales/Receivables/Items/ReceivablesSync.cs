// <copyright file="ReceivablesSync.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Synchronizes the receivable items with the invoices and saves them, so the following queries read them back.
/// </summary>
/// <param name="synchronizer">The item synchronizer (it syncs once per scope).</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceivablesSync(ReceivableItemSynchronizer synchronizer, IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Creates the missing items of a customer (or of all the customers) and saves them.
    /// </summary>
    /// <param name="customerId">The customer, or <see langword="null"/> for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the items are saved.</returns>
    public async Task EnsureAsync(Guid? customerId, CancellationToken cancellationToken)
    {
        await synchronizer.SyncAsync(customerId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

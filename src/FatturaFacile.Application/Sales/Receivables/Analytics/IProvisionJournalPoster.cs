// <copyright file="IProvisionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Books the adjusting journal entry of a bad debt provision posting in the general ledger. The ledger belongs to the
/// accounting slice, so the receivables only depend on this abstraction.
/// </summary>
public interface IProvisionJournalPoster
{
    /// <summary>
    /// Books the entry of a provision adjustment.
    /// </summary>
    /// <param name="request">The adjustment to book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the journal entry, or <see langword="null"/> when the ledger did not book one.</returns>
    public Task<Guid?> PostAsync(ProvisionJournalRequest request, CancellationToken cancellationToken);
}

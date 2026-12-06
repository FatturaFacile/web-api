// <copyright file="ICommissionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Books the accrual entry of an approved commission statement in the general ledger. The ledger belongs to the accounting
/// slice, so the commissions only depend on this abstraction. A refusal is an answer, not an exception: the statement keeps
/// the reason and waits for a retry.
/// </summary>
public interface ICommissionJournalPoster
{
    /// <summary>
    /// Books the accrual entry of a statement.
    /// </summary>
    /// <param name="request">The entry to book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry that was booked, or the reason the ledger refused it.</returns>
    public Task<CommissionPostingResult> PostAsync(CommissionJournalRequest request, CancellationToken cancellationToken);
}

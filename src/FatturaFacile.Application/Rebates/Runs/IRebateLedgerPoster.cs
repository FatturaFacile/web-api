// <copyright file="IRebateLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Books and reverses the ledger entries of the supplier rebate accrual runs (Laravel "RebateLedgerPosterInterface").
/// </summary>
public interface IRebateLedgerPoster
{
    /// <summary>Books the accrued rebate: the accrual account against the rebate income (the opposite sides for a negative amount).</summary>
    /// <param name="run">The run that accrues.</param>
    /// <param name="agreement">The agreement, which names the two accounts.</param>
    /// <param name="amount">The rebate accrued by the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entry.</returns>
    /// <exception cref="Exceptions.RequestValidationException">No period contains the end of the run, or it is closed or locked.</exception>
    public Task<Guid> PostAccrualAsync(RebateAccrualRun run, RebateAgreement agreement, decimal amount, CancellationToken cancellationToken);

    /// <summary>Reverses the entry of a run.</summary>
    /// <param name="journalEntryId">The entry to reverse.</param>
    /// <param name="date">The date of the reversal.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal entry.</returns>
    public Task<Guid> ReverseAsync(Guid journalEntryId, DateOnly date, string reason, CancellationToken cancellationToken);
}

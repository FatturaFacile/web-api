// <copyright file="IPostingDateGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// The one judge of whether something may be posted: every posting path asks it.
/// </summary>
public interface IPostingDateGuard
{
    /// <summary>
    /// Refuses a posting date whose periods of a ledger all refuse postings. A date without period is left to the posting itself.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="ledgerType">The ledger, as "statutory".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the date is accepted.</returns>
    /// <exception cref="Exceptions.PeriodLockedException">The period is locked.</exception>
    public Task EnsureCanPostAsync(DateOnly date, string ledgerType, CancellationToken cancellationToken);

    /// <summary>
    /// Tells whether a period takes postings of a subledger from the current user.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="subledger">The subledger module, as "GL".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the posting is accepted.</returns>
    public Task<bool> AcceptsAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken);

    /// <summary>
    /// Like <see cref="AcceptsAsync"/>, and ties an accepted posting to the current state of the period: saving fails when the period
    /// is closed or locked in between, so a concurrent lock always wins over the posting.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="subledger">The subledger module.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the posting is accepted.</returns>
    public Task<bool> TryReserveAsync(FiscalPeriod period, string subledger, CancellationToken cancellationToken);
}

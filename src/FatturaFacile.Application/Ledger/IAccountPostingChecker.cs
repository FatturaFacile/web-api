// <copyright file="IAccountPostingChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// Answers whether an account is already used by the journal (Laravel "ChartOfAccountService::hasPostings" and the
/// "DefaultPostingAccount" check). The journal belongs to a later general ledger slice: the infrastructure registers a
/// stand-in that reports no postings until it is ported.
/// </summary>
public interface IAccountPostingChecker
{
    /// <summary>
    /// Determines whether the account carries journal lines.
    /// </summary>
    /// <param name="accountId">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when at least one journal line posts to the account.</returns>
    public Task<bool> HasPostingsAsync(Guid accountId, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether the account is a default posting account of the ledger settings.
    /// </summary>
    /// <param name="accountId">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the account is a default posting account.</returns>
    public Task<bool> IsDefaultPostingAccountAsync(Guid accountId, CancellationToken cancellationToken);

    /// <summary>
    /// Finds which of the accounts carry journal lines.
    /// </summary>
    /// <param name="accountIds">The account identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the accounts that carry postings.</returns>
    public Task<IReadOnlySet<Guid>> AccountsWithPostingsAsync(IReadOnlyCollection<Guid> accountIds, CancellationToken cancellationToken);
}

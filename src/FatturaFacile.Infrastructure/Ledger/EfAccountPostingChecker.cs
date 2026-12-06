// <copyright file="EfAccountPostingChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Infrastructure.Ledger;

/// <summary>
/// Answers the posting questions of an account from the journal lines and the default posting accounts of the tenant: an account with
/// postings can no longer be recoded, retyped or deleted, and neither can an account that serves a posting role.
/// </summary>
/// <param name="defaults">The default posting account repository.</param>
/// <param name="lines">The journal line repository.</param>
public sealed class EfAccountPostingChecker(IRepository<DefaultPostingAccount> defaults, IRepository<JournalLine> lines) : IAccountPostingChecker
{
    /// <inheritdoc/>
    public Task<bool> HasPostingsAsync(Guid accountId, CancellationToken cancellationToken) =>
        lines.AnyAsync(l => l.AccountId == accountId, cancellationToken);

    /// <inheritdoc/>
    public Task<bool> IsDefaultPostingAccountAsync(Guid accountId, CancellationToken cancellationToken) =>
        defaults.AnyAsync(d => d.AccountId == accountId, cancellationToken);

    /// <inheritdoc/>
    public Task<IReadOnlySet<Guid>> AccountsWithPostingsAsync(IReadOnlyCollection<Guid> accountIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accountIds);
        return AccountsWithPostingsCoreAsync(accountIds, cancellationToken);
    }

    private async Task<IReadOnlySet<Guid>> AccountsWithPostingsCoreAsync(IReadOnlyCollection<Guid> accountIds, CancellationToken cancellationToken)
    {
        if (accountIds.Count == 0)
        {
            return new HashSet<Guid>();
        }

        var used = await lines.ListAsync(l => accountIds.Contains(l.AccountId), cancellationToken).ConfigureAwait(false);
        return used.Select(l => l.AccountId).ToHashSet();
    }
}

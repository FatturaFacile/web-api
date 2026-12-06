// <copyright file="LedgerPostingAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Reads the default posting account of a role for the posting (Laravel "PostingAccountResolver::require").
/// </summary>
/// <param name="resolver">The posting account resolver.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class LedgerPostingAccounts(PostingAccountResolver resolver, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>
    /// Finds the account the tenant chose for a role.
    /// </summary>
    /// <param name="role">The role, one of <see cref="PostingAccountRoles"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The tenant has not chosen an account for the role.</exception>
    public async Task<LedgerAccount> RequireAsync(string role, CancellationToken cancellationToken) =>
        await FindAsync(role, cancellationToken).ConfigureAwait(false) ?? throw JournalErrors.MissingPostingAccount(role);

    /// <summary>
    /// Finds the account the tenant chose for a role, if any (Laravel "PostingAccountResolver::account").
    /// </summary>
    /// <param name="role">The role, one of <see cref="PostingAccountRoles"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account, or <see langword="null"/> when the tenant has not chosen one.</returns>
    public async Task<LedgerAccount?> FindAsync(string role, CancellationToken cancellationToken)
    {
        var all = await AllAsync(cancellationToken).ConfigureAwait(false);
        return all.GetValueOrDefault(role);
    }

    /// <summary>
    /// Finds every account the tenant chose for a role.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts by role; the roles without an account are missing.</returns>
    public async Task<IReadOnlyDictionary<string, LedgerAccount>> AllAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var resolved = await resolver.ResolveAllAsync(tenant, cancellationToken).ConfigureAwait(false);
        return resolved
            .Where(pair => pair.Value.Account is not null)
            .ToDictionary(pair => pair.Key, pair => pair.Value.Account!, StringComparer.Ordinal);
    }
}

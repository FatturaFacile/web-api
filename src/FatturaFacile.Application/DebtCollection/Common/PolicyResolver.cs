// <copyright file="PolicyResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// Picks the dunning policy of a customer: the policy written for that customer, else the one of its currency, else the default of
/// the jurisdiction (Laravel "PolicyResolver").
/// </summary>
/// <param name="defaults">The provisioner of the standard policies.</param>
/// <param name="policies">The policies.</param>
/// <param name="levels">The levels.</param>
public sealed class PolicyResolver(DefaultPolicyProvisioner defaults, IRepository<DunningPolicy> policies, IRepository<DunningPolicyLevel> levels)
{
    /// <summary>Picks the policy of a customer.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="currency">The currency of the item.</param>
    /// <param name="customerId">The customer, or <see langword="null"/> when the figures are typed in.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy, or <see langword="null"/> when none fits.</returns>
    public async Task<ResolvedPolicy?> ResolveAsync(string jurisdiction, string currency, Guid? customerId, CancellationToken cancellationToken)
    {
        await defaults.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var found = await policies.ListAsync(p => p.IsActive && p.Jurisdiction == jurisdiction, cancellationToken).ConfigureAwait(false);
        var chosen = found
            .Where(p => (p.CustomerId is null || p.CustomerId == customerId) && (p.Currency is null || string.Equals(p.Currency, currency, StringComparison.Ordinal)))
            .OrderByDescending(p => (p.CustomerId is null ? 0 : 4) + (p.Currency is null ? 0 : 2) + (p.IsDefault ? 1 : 0))
            .FirstOrDefault();
        return chosen is null ? null : await WithLevelsAsync(chosen, activeOnly: true, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Picks any policy of the jurisdiction, the fallback of the calculation.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy, or <see langword="null"/> when there is none.</returns>
    public async Task<ResolvedPolicy?> AnyAsync(string jurisdiction, CancellationToken cancellationToken)
    {
        var found = await policies.ListAsync(p => p.Jurisdiction == jurisdiction, cancellationToken).ConfigureAwait(false);
        var first = found.OrderBy(p => p.Id).FirstOrDefault();
        return first is null ? null : await WithLevelsAsync(first, activeOnly: false, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ResolvedPolicy> WithLevelsAsync(DunningPolicy policy, bool activeOnly, CancellationToken cancellationToken)
    {
        var own = await levels.ListAsync(l => l.PolicyId == policy.Id && (!activeOnly || l.IsActive), cancellationToken).ConfigureAwait(false);
        return new ResolvedPolicy(policy, [.. own.OrderBy(l => l.Level)]);
    }
}

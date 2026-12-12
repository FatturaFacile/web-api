// <copyright file="RmaPolicyResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Policies;

/// <summary>
/// Finds the return policy that applies to a legal entity (Laravel "RmaPolicyResolver"): its own policy, else the policy of the whole
/// company, else the built-in defaults (30 days, 24 months, no fee).
/// </summary>
/// <param name="policies">The policies.</param>
public sealed class RmaPolicyResolver(IRepository<RmaPolicy> policies)
{
    /// <summary>
    /// Gets the policy that applies.
    /// </summary>
    /// <param name="legalEntityId">The legal entity of the sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy; a transient one with the defaults when the company has none.</returns>
    public Task<RmaPolicy> ForAsync(Guid? legalEntityId, CancellationToken cancellationToken) => ForCoreAsync(legalEntityId, cancellationToken);

    private async Task<RmaPolicy> ForCoreAsync(Guid? legalEntityId, CancellationToken cancellationToken)
    {
        var active = await policies.ListAsync(p => p.IsActive, cancellationToken).ConfigureAwait(false);
        var own = legalEntityId is { } id ? active.FirstOrDefault(p => p.LegalEntityId == id) : null;
        var shared = active.FirstOrDefault(p => p.LegalEntityId is null);
        return own ?? shared ?? new RmaPolicy(RmaEngineCountries.Italy);
    }
}

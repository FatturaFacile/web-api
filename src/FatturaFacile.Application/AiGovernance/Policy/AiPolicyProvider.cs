// <copyright file="AiPolicyProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// The AI policy of a company (Laravel "AiPolicyService::forTenant"). A company that never opened the settings gets the safe
/// defaults and, when it never had a routing rule, the baseline routing rules.
/// </summary>
/// <param name="policies">The policies.</param>
/// <param name="presets">The baseline routing rules.</param>
public sealed class AiPolicyProvider(IRepository<TenantAiPolicy> policies, RoutingPresets presets)
{
    /// <summary>Gets the policy of the company, adding the defaults and the baseline routing rules when there are none. The caller saves the unit of work.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public async Task<TenantAiPolicy> ForTenantAsync(CancellationToken cancellationToken)
    {
        await presets.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var existing = (await policies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderBy(p => p.CreatedAt).ThenBy(p => p.Id).FirstOrDefault();
        if (existing is not null)
        {
            // The listed row is detached: the caller may change the policy, so the tracked one is returned
            return await policies.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false) ?? existing;
        }

        var policy = new TenantAiPolicy
        {
            AllowedRegions = ["CH", "EU"],
            PiiEntityRulesJson = PolicyRules.DefaultJson(),
        };
        await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        return policy;
    }
}

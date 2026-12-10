// <copyright file="AiPolicyProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// The AI policy of a company (Laravel "AiPolicyService::forTenant"). A company that never opened the settings gets the safe
/// defaults. The baseline routing rules the Laravel service also creates belong to the routing policies of the second part of the
/// module.
/// </summary>
/// <param name="policies">The policies.</param>
public sealed class AiPolicyProvider(IRepository<TenantAiPolicy> policies)
{
    /// <summary>Gets the policy of the company, adding the defaults when there is none. The caller saves the unit of work.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public async Task<TenantAiPolicy> ForTenantAsync(CancellationToken cancellationToken)
    {
        var existing = (await policies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderBy(p => p.CreatedAt).ThenBy(p => p.Id).FirstOrDefault();
        if (existing is not null)
        {
            return existing;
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

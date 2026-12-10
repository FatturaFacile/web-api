// <copyright file="RoutingPolicyCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Reads the routing rules of the company.
/// </summary>
/// <param name="rules">The routing rules.</param>
public sealed class RoutingPolicyCatalogue(IRepository<TenantLlmRoutingPolicy> rules)
{
    /// <summary>Gets a rule of the company.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule of the company.</returns>
    /// <exception cref="EntityNotFoundException">The rule does not exist in the company.</exception>
    public async Task<TenantLlmRoutingPolicy> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("tenant_llm_routing_policy", id);
}

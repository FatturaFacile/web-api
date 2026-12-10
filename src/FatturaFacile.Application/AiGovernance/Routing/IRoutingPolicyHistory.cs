// <copyright file="IRoutingPolicyHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// Tells whether a company ever had a routing rule, deleted rules included: the baseline is created once.
/// </summary>
public interface IRoutingPolicyHistory
{
    /// <summary>Determines whether the current company has, or had, a routing rule.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when a rule exists, deleted ones included.</returns>
    public Task<bool> AnyEverAsync(CancellationToken cancellationToken);
}

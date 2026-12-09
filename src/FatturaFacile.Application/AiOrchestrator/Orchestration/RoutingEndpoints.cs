// <copyright file="RoutingEndpoints.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// Turns a routing policy into the endpoints that are called (Laravel "RoutingPolicyRepository"): the base address defaults to the
/// public host of the vendor and the stored key is opened.
/// </summary>
/// <param name="vault">The key vault.</param>
public sealed class RoutingEndpoints(RoutingKeyVault vault)
{
    /// <summary>Gets the primary endpoint of a policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The endpoint.</returns>
    public ProviderEndpoint Primary(TenantAiProviderRouting policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new ProviderEndpoint(policy.PrimaryProvider, policy.ModelIdentifier, Address(policy.PrimaryProvider, policy.EndpointBaseUrl), vault.Open(policy.EncryptedApiKey));
    }

    /// <summary>Gets the fallback endpoint of a policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The endpoint, or <see langword="null"/> when the policy has no fallback.</returns>
    public ProviderEndpoint? Fallback(TenantAiProviderRouting policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return policy.FallbackProvider is { } provider
            ? new ProviderEndpoint(provider, policy.FallbackModelIdentifier ?? policy.ModelIdentifier, Address(provider, policy.FallbackEndpointBaseUrl), vault.Open(policy.FallbackEncryptedApiKey))
            : null;
    }

    /// <summary>
    /// Finds the local model that takes over when the budget is spent: the local endpoint of the policy itself, or the one of another
    /// active policy of the company with the default local model of the capability.
    /// </summary>
    /// <param name="capability">The capability.</param>
    /// <param name="policy">The policy of the capability.</param>
    /// <param name="activePolicies">Every active policy of the company.</param>
    /// <returns>The local endpoint, or <see langword="null"/> when the company has none.</returns>
    public ProviderEndpoint? LocalFor(string capability, TenantAiProviderRouting policy, IReadOnlyList<TenantAiProviderRouting> activePolicies)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(activePolicies);
        var own = FirstLocal(policy);
        if (own is not null)
        {
            return own;
        }

        foreach (var other in activePolicies)
        {
            if (FirstLocal(other) is { } local)
            {
                return local.WithModel(OrchestratorDefaults.LocalModel(capability));
            }
        }

        return null;
    }

    private static string Address(string provider, string? configured) =>
        string.IsNullOrWhiteSpace(configured) ? OrchestratorProviders.DefaultEndpoint(provider) : configured.Trim().TrimEnd('/');

    private ProviderEndpoint? FirstLocal(TenantAiProviderRouting policy)
    {
        var primary = Primary(policy);
        if (OrchestratorProviders.IsLocal(primary.Provider))
        {
            return primary;
        }

        var fallback = Fallback(policy);
        return fallback is not null && OrchestratorProviders.IsLocal(fallback.Provider) ? fallback : null;
    }
}

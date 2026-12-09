// <copyright file="RoutingPolicyPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// Builds the answers about routing policies: the policy without its keys and the provider catalogue.
/// </summary>
/// <param name="vault">The key vault.</param>
public sealed class RoutingPolicyPresenter(RoutingKeyVault vault)
{
    /// <summary>Gets the provider catalogue.</summary>
    /// <returns>The entries, in the order of the providers.</returns>
    public static IReadOnlyList<ProviderCatalogEntryDto> Catalogue() => OrchestratorProviders.All.Select(CatalogEntry).ToList();

    /// <summary>Builds the answer for a policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The answer.</returns>
    public RoutingPolicyDto Present(TenantAiProviderRouting policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new RoutingPolicyDto(
            policy.Id,
            policy.TaskCapability,
            policy.PrimaryProvider,
            policy.ModelIdentifier,
            policy.EndpointBaseUrl,
            policy.HasApiKey,
            vault.LastFour(policy.EncryptedApiKey),
            policy.FallbackProvider,
            policy.FallbackModelIdentifier,
            policy.FallbackEndpointBaseUrl,
            policy.HasFallbackApiKey,
            policy.DataResidencyMode,
            policy.EnablePiiScrubbingBeforeCloudCall,
            policy.MonthlyTokenBudgetCapAmount?.ToString("0.00", CultureInfo.InvariantCulture),
            policy.BudgetCurrency,
            policy.DegradeToLocalOnBudgetExceeded,
            policy.IsActive,
            policy.UpdatedAt);
    }

    /// <summary>Builds the answers for a list of policies, in the order of the capabilities.</summary>
    /// <param name="policies">The policies.</param>
    /// <returns>The answers.</returns>
    public IReadOnlyList<RoutingPolicyDto> Present(IEnumerable<TenantAiProviderRouting> policies)
    {
        ArgumentNullException.ThrowIfNull(policies);
        var order = TaskCapabilities.All.ToList();
        return policies.OrderBy(p => order.IndexOf(p.TaskCapability)).Select(Present).ToList();
    }

    private static ProviderCatalogEntryDto CatalogEntry(string provider) => new(
        provider,
        OrchestratorProviders.IsLocal(provider),
        OrchestratorProviders.RequiresApiKey(provider),
        OrchestratorProviders.SupportsEmbeddings(provider),
        OrchestratorProviders.DefaultEndpoint(provider),
        OrchestratorDefaults.ModelPresets(provider));
}

// <copyright file="RoutingPolicyBootstrapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiOrchestrator.Common;

/// <summary>
/// The company-wide settings (budget, residency) live on the policy of every capability. When a company sets one before it configured
/// a capability, the missing policies are created inactive and local (Ollama, the platform default model): they route nothing until an
/// administrator activates them, but they carry the settings, and a new policy inherits them.
/// </summary>
/// <param name="policies">The policy repository.</param>
public sealed class RoutingPolicyBootstrapper(IRepository<TenantAiProviderRouting> policies)
{
    /// <summary>Creates a policy that inherits the company-wide settings from a sibling.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="sibling">Another policy of the company, or <see langword="null"/>.</param>
    /// <returns>The new, inactive, local policy.</returns>
    public static TenantAiProviderRouting Create(string capability, TenantAiProviderRouting? sibling) =>
        new(capability, OrchestratorProviders.LocalOllama, OrchestratorDefaults.LocalModel(capability))
        {
            EndpointBaseUrl = OrchestratorProviders.DefaultEndpoint(OrchestratorProviders.LocalOllama),
            DataResidencyMode = sibling?.DataResidencyMode ?? DataResidencyModes.CloudAllowed,
            EnablePiiScrubbingBeforeCloudCall = sibling?.EnablePiiScrubbingBeforeCloudCall ?? true,
            MonthlyTokenBudgetCapAmount = sibling?.MonthlyTokenBudgetCapAmount,
            BudgetCurrency = sibling?.BudgetCurrency ?? BudgetCurrencies.Chf,
            DegradeToLocalOnBudgetExceeded = sibling?.DegradeToLocalOnBudgetExceeded ?? true,
            IsActive = false,
        };

    /// <summary>Creates the missing policies of a company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every policy, in the order of the capabilities.</returns>
    public async Task<IReadOnlyList<TenantAiProviderRouting>> EnsureAllAsync(CancellationToken cancellationToken)
    {
        var existing = (await policies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToList();
        var sibling = existing.Count > 0 ? existing[0] : null;

        // The repository returns detached rows: tracking them as modified is what lets the caller change them and save.
        foreach (var policy in existing)
        {
            policies.Update(policy);
        }

        foreach (var capability in TaskCapabilities.All)
        {
            if (existing.Exists(p => string.Equals(p.TaskCapability, capability, StringComparison.Ordinal)))
            {
                continue;
            }

            var created = Create(capability, sibling);
            await policies.AddAsync(created, cancellationToken).ConfigureAwait(false);
            existing.Add(created);
        }

        return [.. existing.OrderBy(p => TaskCapabilities.All.ToList().IndexOf(p.TaskCapability))];
    }
}

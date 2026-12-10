// <copyright file="RoutingPolicyGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// The safe saving of a routing rule (Laravel "RoutingPolicyService::assertSafe"): a rule that would send confidential data to a
/// model that is not sovereign is refused when it is written, not only when it is used.
/// </summary>
public static class RoutingPolicyGuard
{
    /// <summary>The code of the problem of a local flag on a cloud provider.</summary>
    public const string CloudProviderNotLocalCode = "cloud_provider_not_local";

    /// <summary>The code of the problem of an unsafe primary route.</summary>
    public const string UnsafePrimaryRouteCode = "unsafe_primary_route";

    /// <summary>The code of the problem of an unsafe fallback route.</summary>
    public const string UnsafeFallbackRouteCode = "unsafe_fallback_route";

    private static readonly string[] AllRegions = ["CH", "EU", "GLOBAL"];

    /// <summary>Checks a rule as it is about to be stored.</summary>
    /// <param name="rule">The rule.</param>
    /// <exception cref="BusinessRuleViolationException">The rule is not safe.</exception>
    public static void Assert(TenantLlmRoutingPolicy rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        if (rule.IsSovereignLocal && !LlmProviders.IsLocal(rule.PrimaryProvider))
        {
            throw new BusinessRuleViolationException(CloudProviderNotLocalCode, "A cloud provider cannot be marked as running on the infrastructure of the company.");
        }

        // The region and the enforcement of the company are checked at runtime by the router; here the rule of the class itself.
        if (!SovereigntyRule.Allows(rule.DataSensitivityClass, rule.IsSovereignLocal, rule.RegionCode, rule.ZeroDataRetention, AllRegions))
        {
            throw new BusinessRuleViolationException(UnsafePrimaryRouteCode, "This rule would send data of this class to a model that is not sovereign.", Parameters(rule));
        }

        if (rule.FallbackProvider is { } fallback)
        {
            var region = rule.FallbackRegionCode ?? LlmProviders.DefaultRegion(fallback);
            if (!SovereigntyRule.Allows(rule.DataSensitivityClass, LlmProviders.IsLocal(fallback), region, rule.FallbackZeroDataRetention, AllRegions))
            {
                throw new BusinessRuleViolationException(UnsafeFallbackRouteCode, "The fallback of this rule would send data of this class to a model that is not sovereign.", Parameters(rule));
            }
        }
    }

    private static Dictionary<string, object?> Parameters(TenantLlmRoutingPolicy rule) =>
        new(StringComparer.Ordinal) { ["class"] = rule.DataSensitivityClass };
}

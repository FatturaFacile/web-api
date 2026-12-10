// <copyright file="SovereignRouter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// Chooses the model route of a request from the data sensitivity class, the policy and the routing rules of the company (Laravel
/// "SovereignLlmRouter"). Confidential and restricted data only reach a model on the infrastructure of the company or a Swiss or EU
/// deployment with zero data retention; when no route satisfies the rules the router fails closed: it never falls back to a cloud
/// provider that the rules exclude.
/// </summary>
/// <param name="rules">The routing rules.</param>
public sealed class SovereignRouter(IRepository<TenantLlmRoutingPolicy> rules)
{
    /// <summary>The reason reported when no route is compliant.</summary>
    public const string NoSovereignRoute = "no_sovereign_route";

    /// <summary>Builds the primary route of a rule.</summary>
    /// <param name="row">The rule.</param>
    /// <returns>The route.</returns>
    public static ResolvedRoute PrimaryRoute(TenantLlmRoutingPolicy row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new ResolvedRoute(row.Id, row.PrimaryProvider, row.ModelName, row.EndpointUrl, row.RegionCode, row.IsSovereignLocal, row.ZeroDataRetention, row.MaxTokensPerRequest, row.TemperatureCap);
    }

    /// <summary>Builds the fallback route of a rule; a rule without a fallback provider falls back to the primary one.</summary>
    /// <param name="row">The rule.</param>
    /// <returns>The route.</returns>
    public static ResolvedRoute FallbackRoute(TenantLlmRoutingPolicy row)
    {
        ArgumentNullException.ThrowIfNull(row);
        var provider = row.FallbackProvider ?? row.PrimaryProvider;
        return new ResolvedRoute(
            row.Id,
            provider,
            row.FallbackModelName ?? row.ModelName,
            row.FallbackEndpointUrl,
            row.FallbackRegionCode ?? LlmProviders.DefaultRegion(provider),
            LlmProviders.IsLocal(provider),
            row.FallbackZeroDataRetention,
            row.MaxTokensPerRequest,
            row.TemperatureCap,
            IsFallback: true);
    }

    /// <summary>Determines whether a route may carry the data of a class under the policy of the company.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="dataSensitivityClass">The class of the data.</param>
    /// <param name="route">The route.</param>
    /// <returns>True when the route is compliant.</returns>
    public static bool IsCompliant(TenantAiPolicy policy, string dataSensitivityClass, ResolvedRoute route)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(route);
        return SovereigntyRule.Allows(dataSensitivityClass, route.SovereignLocal, route.Region, route.ZeroDataRetention, policy.AllowedRegionList(), policy.ZeroDataRetentionEnforced);
    }

    /// <summary>Chooses the route of a request: the first active rule of the class (a rule written for the feature wins over the rule of the whole class) whose primary route is compliant.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="dataSensitivityClass">The class of the data.</param>
    /// <param name="featureCode">The feature.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The route, or null when no route is compliant.</returns>
    public async Task<ResolvedRoute?> ResolveAsync(TenantAiPolicy policy, string dataSensitivityClass, string featureCode, CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(r => r.DataSensitivityClass == dataSensitivityClass && r.IsActive, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(r => r.FeatureModule is null || string.Equals(r.FeatureModule, featureCode, StringComparison.Ordinal))
            .OrderBy(r => r.FeatureModule is null ? 1 : 0)
            .ThenBy(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Select(PrimaryRoute)
            .FirstOrDefault(route => IsCompliant(policy, dataSensitivityClass, route));
    }

    /// <summary>Shows what a route would be for the sandbox.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="dataSensitivityClass">The class of the data.</param>
    /// <param name="featureCode">The feature.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The compliant route, or the reason there is none.</returns>
    public async Task<RoutePreviewDto> PreviewAsync(TenantAiPolicy policy, string dataSensitivityClass, string featureCode, CancellationToken cancellationToken)
    {
        var route = await ResolveAsync(policy, dataSensitivityClass, featureCode, cancellationToken).ConfigureAwait(false);
        return route is null ? new RoutePreviewDto(Allowed: false, NoSovereignRoute, Route: null) : new RoutePreviewDto(Allowed: true, Reason: null, route.Describe());
    }
}

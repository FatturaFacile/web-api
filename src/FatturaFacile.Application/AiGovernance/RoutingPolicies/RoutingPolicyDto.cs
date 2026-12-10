// <copyright file="RoutingPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// A routing rule of the sovereign model router (Laravel "RoutingPolicyResource"); the key of the provider is never returned.
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="DataSensitivityClass">The class of data the rule routes.</param>
/// <param name="FeatureModule">The feature the rule is written for; none means the whole class.</param>
/// <param name="PrimaryProvider">The primary provider.</param>
/// <param name="FallbackProvider">The fallback provider.</param>
/// <param name="ModelName">The model of the primary route.</param>
/// <param name="EndpointUrl">The endpoint of the primary route.</param>
/// <param name="RegionCode">The region of the primary route.</param>
/// <param name="IsSovereignLocal">Whether the model runs on the infrastructure of the company.</param>
/// <param name="ZeroDataRetention">Whether the primary provider keeps nothing.</param>
/// <param name="FallbackModelName">The model of the fallback route.</param>
/// <param name="FallbackEndpointUrl">The endpoint of the fallback route.</param>
/// <param name="FallbackRegionCode">The region of the fallback route.</param>
/// <param name="FallbackZeroDataRetention">Whether the fallback provider keeps nothing.</param>
/// <param name="HasApiKey">Whether a key is stored.</param>
/// <param name="MaxTokensPerRequest">The most tokens of a request.</param>
/// <param name="TemperatureCap">The highest temperature of a request.</param>
/// <param name="IsActive">Whether the rule is in force.</param>
/// <param name="IsSovereign">Whether the primary route is sovereign.</param>
public sealed record RoutingPolicyDto(
    Guid Id,
    string DataSensitivityClass,
    string? FeatureModule,
    string PrimaryProvider,
    string? FallbackProvider,
    string ModelName,
    string? EndpointUrl,
    string RegionCode,
    bool IsSovereignLocal,
    bool ZeroDataRetention,
    string? FallbackModelName,
    string? FallbackEndpointUrl,
    string? FallbackRegionCode,
    bool FallbackZeroDataRetention,
    bool HasApiKey,
    int MaxTokensPerRequest,
    decimal TemperatureCap,
    bool IsActive,
    bool IsSovereign)
{
    /// <summary>Builds the answer from a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The answer.</returns>
    public static RoutingPolicyDto From(TenantLlmRoutingPolicy rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new RoutingPolicyDto(
            rule.Id,
            rule.DataSensitivityClass,
            rule.FeatureModule,
            rule.PrimaryProvider,
            rule.FallbackProvider,
            rule.ModelName,
            rule.EndpointUrl,
            rule.RegionCode,
            rule.IsSovereignLocal,
            rule.ZeroDataRetention,
            rule.FallbackModelName,
            rule.FallbackEndpointUrl,
            rule.FallbackRegionCode,
            rule.FallbackZeroDataRetention,
            rule.HasApiKey,
            rule.MaxTokensPerRequest,
            rule.TemperatureCap,
            rule.IsActive,
            rule.IsSovereign);
    }
}

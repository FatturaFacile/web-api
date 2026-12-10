// <copyright file="RoutingPolicyFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// The fields of a routing rule a request may send (Laravel "SaveRoutingPolicyRequest"); the ones that are missing keep their value.
/// </summary>
public abstract record RoutingPolicyFields
{
    /// <summary>Gets the class of data the rule routes.</summary>
    public Optional<string?> DataSensitivityClass { get; init; }

    /// <summary>Gets the feature the rule is written for.</summary>
    public Optional<string?> FeatureModule { get; init; }

    /// <summary>Gets the primary provider.</summary>
    public Optional<string?> PrimaryProvider { get; init; }

    /// <summary>Gets the fallback provider.</summary>
    public Optional<string?> FallbackProvider { get; init; }

    /// <summary>Gets the model of the primary route.</summary>
    public Optional<string?> ModelName { get; init; }

    /// <summary>Gets the endpoint of the primary route.</summary>
    public Optional<string?> EndpointUrl { get; init; }

    /// <summary>Gets the region of the primary route.</summary>
    public Optional<string?> RegionCode { get; init; }

    /// <summary>Gets a value indicating whether the model runs on the infrastructure of the company.</summary>
    public Optional<bool?> IsSovereignLocal { get; init; }

    /// <summary>Gets a value indicating whether the primary provider keeps nothing.</summary>
    public Optional<bool?> ZeroDataRetention { get; init; }

    /// <summary>Gets the model of the fallback route.</summary>
    public Optional<string?> FallbackModelName { get; init; }

    /// <summary>Gets the endpoint of the fallback route.</summary>
    public Optional<string?> FallbackEndpointUrl { get; init; }

    /// <summary>Gets the region of the fallback route.</summary>
    public Optional<string?> FallbackRegionCode { get; init; }

    /// <summary>Gets a value indicating whether the fallback provider keeps nothing.</summary>
    public Optional<bool?> FallbackZeroDataRetention { get; init; }

    /// <summary>Gets the key of the provider: write only; an empty key keeps the stored one.</summary>
    public Optional<string?> ApiKey { get; init; }

    /// <summary>Gets the most tokens of a request.</summary>
    public Optional<int?> MaxTokensPerRequest { get; init; }

    /// <summary>Gets the highest temperature of a request.</summary>
    public Optional<decimal?> TemperatureCap { get; init; }

    /// <summary>Gets a value indicating whether the rule is in force.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Applies the fields to a rule and completes it like the Laravel service: a local flag and a region that are not sent default
    /// to the ones of the provider, the fallback region to the one of the fallback provider. The safety of the result is checked
    /// by <see cref="RoutingPolicyGuard"/>.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="isCreate">Whether the rule is new.</param>
    /// <param name="vault">The vault that protects the key.</param>
    public void ApplyTo(TenantLlmRoutingPolicy rule, bool isCreate, RoutingKeyVault vault)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(vault);
        rule.DataSensitivityClass = DataSensitivityClass.Value ?? rule.DataSensitivityClass;
        rule.PrimaryProvider = PrimaryProvider.Value ?? rule.PrimaryProvider;
        rule.ModelName = ModelName.Value ?? rule.ModelName;
        rule.RegionCode = RegionCode.Value ?? rule.RegionCode;
        rule.IsSovereignLocal = IsSovereignLocal.Value ?? rule.IsSovereignLocal;
        rule.ZeroDataRetention = ZeroDataRetention.Value ?? rule.ZeroDataRetention;
        rule.FallbackZeroDataRetention = FallbackZeroDataRetention.Value ?? rule.FallbackZeroDataRetention;
        rule.MaxTokensPerRequest = MaxTokensPerRequest.Value ?? rule.MaxTokensPerRequest;
        rule.TemperatureCap = TemperatureCap.Value is { } cap ? Math.Round(cap, 2, MidpointRounding.AwayFromZero) : rule.TemperatureCap;
        rule.IsActive = IsActive.Value ?? rule.IsActive;
        ApplyNullable(rule);
        Complete(rule, isCreate);
        if (!string.IsNullOrEmpty(ApiKey.Value))
        {
            rule.EncryptedApiKey = vault.Protect(ApiKey.Value);
        }
    }

    private static bool IsUnset<T>(Optional<T?> field, bool isCreate)
        where T : struct => isCreate ? field.Value is null : field.HasValue && field.Value is null;

    private static bool IsUnset(Optional<string?> field, bool isCreate) => isCreate ? field.Value is null : field.HasValue && field.Value is null;

    private void ApplyNullable(TenantLlmRoutingPolicy rule)
    {
        rule.FeatureModule = FeatureModule.HasValue ? FeatureModule.Value : rule.FeatureModule;
        rule.FallbackProvider = FallbackProvider.HasValue ? FallbackProvider.Value : rule.FallbackProvider;
        rule.EndpointUrl = EndpointUrl.HasValue ? EndpointUrl.Value : rule.EndpointUrl;
        rule.FallbackModelName = FallbackModelName.HasValue ? FallbackModelName.Value : rule.FallbackModelName;
        rule.FallbackEndpointUrl = FallbackEndpointUrl.HasValue ? FallbackEndpointUrl.Value : rule.FallbackEndpointUrl;
        rule.FallbackRegionCode = FallbackRegionCode.HasValue ? FallbackRegionCode.Value : rule.FallbackRegionCode;
    }

    private void Complete(TenantLlmRoutingPolicy rule, bool isCreate)
    {
        if (IsUnset(IsSovereignLocal, isCreate))
        {
            rule.IsSovereignLocal = LlmProviders.IsLocal(rule.PrimaryProvider);
        }

        if (IsUnset(RegionCode, isCreate))
        {
            rule.RegionCode = LlmProviders.DefaultRegion(rule.PrimaryProvider);
        }

        if (rule.FallbackProvider is { } fallback)
        {
            rule.FallbackRegionCode ??= LlmProviders.DefaultRegion(fallback);
        }
    }
}

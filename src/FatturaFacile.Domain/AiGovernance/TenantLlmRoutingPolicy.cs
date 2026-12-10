// <copyright file="TenantLlmRoutingPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The route of a data sensitivity class (and optionally of one feature) to a model provider, with an optional fallback that obeys
/// the same sovereignty rules (table "tenant_llm_routing_policies"). The key of the provider is write only and stored protected.
/// </summary>
public sealed class TenantLlmRoutingPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest model name.</summary>
    public const int ModelNameMaxLength = 120;

    /// <summary>The longest endpoint.</summary>
    public const int EndpointMaxLength = 500;

    /// <summary>The longest API key.</summary>
    public const int ApiKeyMaxLength = 500;

    /// <summary>The lowest limit of tokens per request.</summary>
    public const int TokensPerRequestMin = 16;

    /// <summary>The highest limit of tokens per request.</summary>
    public const int TokensPerRequestMax = 200_000;

    /// <summary>The limit of tokens per request of a rule that does not set one.</summary>
    public const int DefaultTokensPerRequest = 4096;

    /// <summary>The highest temperature cap.</summary>
    public const decimal MaxTemperatureCap = 2m;

    /// <summary>The temperature cap of a rule that does not set one.</summary>
    public const decimal DefaultTemperatureCap = 1m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the class of data the rule routes, one of <see cref="DataSensitivityClasses"/>.</summary>
    public string DataSensitivityClass { get; set; } = DataSensitivityClasses.Internal;

    /// <summary>Gets or sets the feature the rule is written for; none means the whole class.</summary>
    public string? FeatureModule { get; set; }

    /// <summary>Gets or sets the primary provider, one of <see cref="LlmProviders"/>.</summary>
    public string PrimaryProvider { get; set; } = LlmProviders.Ollama;

    /// <summary>Gets or sets the fallback provider.</summary>
    public string? FallbackProvider { get; set; }

    /// <summary>Gets or sets the model of the primary route.</summary>
    public string ModelName { get; set; } = string.Empty;

    /// <summary>Gets or sets the endpoint of the primary route.</summary>
    public string? EndpointUrl { get; set; }

    /// <summary>Gets or sets the region of the primary route, one of <see cref="RegionCodes"/>.</summary>
    public string RegionCode { get; set; } = RegionCodes.Ch;

    /// <summary>Gets or sets a value indicating whether the model runs on the infrastructure of the company.</summary>
    public bool IsSovereignLocal { get; set; }

    /// <summary>Gets or sets a value indicating whether the primary provider keeps nothing.</summary>
    public bool ZeroDataRetention { get; set; }

    /// <summary>Gets or sets the model of the fallback route.</summary>
    public string? FallbackModelName { get; set; }

    /// <summary>Gets or sets the endpoint of the fallback route.</summary>
    public string? FallbackEndpointUrl { get; set; }

    /// <summary>Gets or sets the region of the fallback route.</summary>
    public string? FallbackRegionCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the fallback provider keeps nothing.</summary>
    public bool FallbackZeroDataRetention { get; set; }

    /// <summary>Gets or sets the API key of the provider, protected; it is never returned.</summary>
    public string? EncryptedApiKey { get; set; }

    /// <summary>Gets or sets the most tokens of one request.</summary>
    public int MaxTokensPerRequest { get; set; } = DefaultTokensPerRequest;

    /// <summary>Gets or sets the highest temperature a request may ask for.</summary>
    public decimal TemperatureCap { get; set; } = DefaultTemperatureCap;

    /// <summary>Gets or sets a value indicating whether the rule is in force.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets a value indicating whether a key is stored.</summary>
    public bool HasApiKey => !string.IsNullOrEmpty(EncryptedApiKey);

    /// <summary>Gets a value indicating whether the primary route is sovereign: on the infrastructure of the company, or in a Swiss or EU region with zero data retention.</summary>
    public bool IsSovereign => IsSovereignLocal || (ZeroDataRetention && RegionCodes.IsSovereign(RegionCode));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

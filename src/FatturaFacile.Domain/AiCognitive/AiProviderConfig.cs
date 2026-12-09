// <copyright file="AiProviderConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The provider choice of a tenant (table "ai_provider_configs"). The credentials are protected at rest by the application
/// layer, never returned by the API and never written to the audit trail.
/// </summary>
public sealed class AiProviderConfig : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest label.</summary>
    public const int LabelMaxLength = 120;

    /// <summary>Longest endpoint.</summary>
    public const int EndpointMaxLength = 255;

    /// <summary>Longest model name.</summary>
    public const int ModelMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="AiProviderConfig"/> class.
    /// </summary>
    /// <param name="provider">The provider, one of <see cref="AiProviders"/>.</param>
    public AiProviderConfig(string provider)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        Provider = provider;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the provider.</summary>
    public string Provider { get; }

    /// <summary>Gets or sets the label.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets a value indicating whether the provider may be used.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the provider is the first choice of the tenant.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets the endpoint.</summary>
    public string? Endpoint { get; set; }

    /// <summary>Gets or sets the model for the heavy tasks.</summary>
    public string? Model { get; set; }

    /// <summary>Gets or sets the model for the light tasks.</summary>
    public string? LightModel { get; set; }

    /// <summary>Gets or sets the embedding model.</summary>
    public string? EmbeddingModel { get; set; }

    /// <summary>Gets or sets the protected credentials (the API key and the provider options), or <see langword="null"/>.</summary>
    public string? CredentialsEncrypted { get; set; }

    /// <summary>Gets or sets the most sensitive data the provider may receive, one of <see cref="DataClassifications"/>.</summary>
    public string MaxDataClassification { get; set; } = DataClassifications.Internal;

    /// <summary>Gets or sets a value indicating whether personal data is masked before it is sent.</summary>
    public bool PiiMaskingEnabled { get; set; } = true;

    /// <summary>Gets or sets the latency the provider should meet, in milliseconds.</summary>
    public int? LatencySlaMs { get; set; }

    /// <summary>Gets or sets the monthly token budget.</summary>
    public long? MonthlyTokenBudget { get; set; }

    /// <summary>Gets or sets the calls allowed per minute.</summary>
    public int? RateLimitPerMinute { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

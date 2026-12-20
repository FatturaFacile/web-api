// <copyright file="OcrConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OcrExtraction;

/// <summary>The engines and the thresholds a company chose for reading its documents; one row per company.</summary>
public sealed class OcrConfiguration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the engine that reads first, see <see cref="OcrProviders"/>.</summary>
    public string PrimaryProvider { get; set; } = OcrProviders.Native;

    /// <summary>Gets or sets the engine that reads when the first one fails.</summary>
    public string? FallbackProvider { get; set; }

    /// <summary>Gets or sets the JSON of the settings of every engine; the API keys are protected.</summary>
    public string ProviderSettingsJson { get; set; } = "{}";

    /// <summary>Gets or sets the confidence from which a reading could be confirmed without a review, from 50 to 100.</summary>
    public decimal AutoConfirmConfidenceThreshold { get; set; } = 95m;

    /// <summary>Gets or sets a value indicating whether confident readings are confirmed without a review.</summary>
    public bool AutoConfirmEnabled { get; set; }

    /// <summary>Gets or sets the secret part of the inbound e-mail address of the company.</summary>
    public string InboundEmailToken { get; set; } = string.Empty;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

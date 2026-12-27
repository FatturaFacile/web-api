// <copyright file="AppliedTerminologyPreset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>One application of a vertical terminology preset to a company (table "applied_terminology_presets").</summary>
public sealed class AppliedTerminologyPreset : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the preset code.</summary>
    public string VerticalCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the user who applied it.</summary>
    public Guid? AppliedByUserId { get; set; }

    /// <summary>Gets or sets a value indicating whether manual texts were overwritten.</summary>
    public bool OverwriteManualOverrides { get; set; }

    /// <summary>Gets or sets the applied keys by locale, as JSON.</summary>
    public string AppliedJson { get; set; } = "{}";

    /// <summary>Gets or sets the skipped keys and reasons by locale, as JSON.</summary>
    public string SkippedJson { get; set; } = "{}";

    /// <summary>Gets or sets the manual texts that were replaced, by locale, as JSON.</summary>
    public string OverwrittenJson { get; set; } = "{}";

    /// <summary>Gets or sets the content hash of the preset when applied.</summary>
    public string VersionHash { get; set; } = string.Empty;

    /// <summary>Gets or sets when it was applied.</summary>
    public DateTime AppliedAt { get; set; }

    /// <summary>Gets or sets when it was rolled back or replaced.</summary>
    public DateTime? RolledBackAt { get; set; }

    /// <summary>Gets or sets who rolled it back.</summary>
    public Guid? RolledBackByUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

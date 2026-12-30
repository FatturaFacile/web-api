// <copyright file="TranslationBundleManifest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>The delta history of the merged bundle of a company and locale (table "translation_bundle_manifests").</summary>
public sealed class TranslationBundleManifest : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the locale code.</summary>
    public string Locale { get; set; } = string.Empty;

    /// <summary>Gets or sets the manifest, as JSON.</summary>
    public string ManifestJson { get; set; } = "{}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

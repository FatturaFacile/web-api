// <copyright file="BundleManifest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The history of the customised texts of a bundle, used for delta synchronisation.</summary>
public sealed class BundleManifest
{
    /// <summary>Gets or sets the current bundle version.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>Gets or sets the current revision.</summary>
    public int Revision { get; set; }

    /// <summary>Gets or sets the system dictionary version.</summary>
    public string System { get; set; } = string.Empty;

    /// <summary>Gets or sets when the system dictionary last changed.</summary>
    public long SystemChangedAt { get; set; }

    /// <summary>Gets or sets the customised keys.</summary>
    public IDictionary<string, BundleManifestKey> Keys { get; set; } = new SortedDictionary<string, BundleManifestKey>(StringComparer.Ordinal);

    /// <summary>Gets or sets the removed keys.</summary>
    public IDictionary<string, BundleManifestMark> Tombstones { get; set; } = new SortedDictionary<string, BundleManifestMark>(StringComparer.Ordinal);

    /// <summary>Gets or sets the known versions.</summary>
    public IDictionary<string, BundleManifestMark> History { get; set; } = new SortedDictionary<string, BundleManifestMark>(StringComparer.Ordinal);
}

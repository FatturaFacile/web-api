// <copyright file="PrivacyGovernanceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance;

/// <summary>
/// Settings of the privacy governance features (configuration section "Privacy:Governance").
/// </summary>
public sealed class PrivacyGovernanceOptions
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string SectionName = "Privacy:Governance";

    /// <summary>
    /// Gets or sets the secret that keys the hash of the consent identifiers. When empty, the identifier of the tenant keys
    /// the hash, which still prevents cross-tenant comparison but is not secret: configure a key in production.
    /// </summary>
    public string? IdentifierHashKey { get; set; }

    /// <summary>
    /// Gets or sets the directory the portable data packages are stored in; when empty a directory below the application
    /// base directory is used.
    /// </summary>
    public string? ArtifactDirectory { get; set; }
}

// <copyright file="PasskeyOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Infrastructure.Iam.Passkeys;

/// <summary>
/// The WebAuthn relying party settings (configuration section "Passkeys"). The defaults suit local development only:
/// production must set the relying party id (the registrable domain of the SPA) and the exact SPA origins.
/// </summary>
public sealed class PasskeyOptions
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "Passkeys";

    /// <summary>
    /// Gets or sets the relying party identifier (a registrable domain suffix of the SPA origin).
    /// </summary>
    public string RelyingPartyId { get; set; } = "localhost";

    /// <summary>
    /// Gets or sets the relying party display name.
    /// </summary>
    public string RelyingPartyName { get; set; } = "Fattura Facile";

    /// <summary>
    /// Gets or sets the origins allowed to run a ceremony (scheme, host and port of the SPA).
    /// </summary>
    [SuppressMessage("Design", "CA1819:Properties should not return arrays", Justification = "Configuration-bound settings property: the options binder replaces the whole array from the Passkeys:Origins section and it is never mutated by callers.")]
    public string[] Origins { get; set; } = ["https://localhost"];

    /// <summary>
    /// Gets or sets how many seconds a ceremony stays valid.
    /// </summary>
    public int CeremonyLifetimeSeconds { get; set; } = 300;
}

// <copyright file="SsoHttpOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// Settings of the outbound HTTP calls to identity providers (section "Sso:Http").
/// </summary>
public sealed class SsoHttpOptions
{
    /// <summary>
    /// The configuration section.
    /// </summary>
    public const string SectionName = "Sso:Http";

    /// <summary>
    /// Gets or sets the timeout of every call, in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 10;

    /// <summary>
    /// Gets or sets a value indicating whether identity providers on loopback, private or link-local addresses are
    /// reachable. Keep <see langword="false"/> outside local development: it is the protection against server side
    /// request forgery through the provider URLs saved by tenant administrators.
    /// </summary>
    public bool AllowPrivateNetworks { get; set; }
}

// <copyright file="SwissEbillOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Common;

/// <summary>
/// The installation settings of the Swiss eBill channel (section "SwissEbill").
/// </summary>
public sealed class SwissEbillOptions
{
    /// <summary>
    /// The configuration section.
    /// </summary>
    public const string SectionName = "SwissEbill";

    /// <summary>
    /// Gets or sets how many hours a directory answer is reused (at least one).
    /// </summary>
    public int LookupCacheHours { get; set; } = 24;

    /// <summary>
    /// Gets or sets a value indicating whether the sandbox simulator may answer. Left unset, the Web API allows it
    /// everywhere but in production; other hosts refuse it.
    /// </summary>
    public bool? AllowSandboxSimulator { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether gateways on loopback, private or link-local addresses are reachable.
    /// Keep <see langword="false"/> outside local development: it protects against server side request forgery
    /// through the gateway address saved by a tenant.
    /// </summary>
    public bool AllowPrivateGatewayHosts { get; set; }
}

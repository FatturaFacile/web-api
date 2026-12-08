// <copyright file="SwissEbillOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Common;

/// <summary>
/// The configuration section "SwissEbill".
/// </summary>
public sealed class SwissEbillOptions
{
    /// <summary>The name of the section.</summary>
    public const string SectionName = "SwissEbill";

    /// <summary>Gets or sets how long a directory answer is reused, in hours.</summary>
    public int LookupCacheHours { get; set; } = 24;

    /// <summary>Gets or sets a value indicating whether the sandbox simulator may be used.</summary>
    public bool? AllowSandboxSimulator { get; set; }

    /// <summary>Gets or sets a value indicating whether the gateway may live on a private network.</summary>
    public bool AllowPrivateGatewayHosts { get; set; }

    /// <summary>Gets or sets the largest XML payload handed to the network, in bytes.</summary>
    public int MaxPayloadBytes { get; set; } = 5_000_000;

    /// <summary>Gets or sets how old a signed webhook timestamp may be, in seconds.</summary>
    public int WebhookToleranceSeconds { get; set; } = 300;

    /// <summary>
    /// Gets or sets a value indicating whether the mutual TLS headers are believed. Enable it only behind a reverse
    /// proxy that verifies the client certificate and always overwrites both headers.
    /// </summary>
    public bool TrustMtlsProxyHeaders { get; set; }

    /// <summary>Gets or sets the header carrying the verdict of the TLS handshake.</summary>
    public string MtlsVerifyHeader { get; set; } = "X-SSL-Client-Verify";

    /// <summary>Gets or sets the header carrying the fingerprint of the client certificate.</summary>
    public string MtlsFingerprintHeader { get; set; } = "X-SSL-Client-Fingerprint";
}

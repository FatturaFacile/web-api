// <copyright file="EbillWebhookCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Webhooks;

/// <summary>
/// The parts of a webhook request that authenticate and carry it.
/// </summary>
/// <param name="Body">The raw body.</param>
public sealed record EbillWebhookCall(ReadOnlyMemory<byte> Body)
{
    /// <summary>Gets the "X-Ebill-Signature" header.</summary>
    public string? Signature { get; init; }

    /// <summary>Gets the "X-Ebill-Timestamp" header.</summary>
    public string? Timestamp { get; init; }

    /// <summary>Gets the "X-Ebill-Jws" header or the bearer token.</summary>
    public string? Jws { get; init; }

    /// <summary>Gets the verdict of the TLS handshake of the reverse proxy.</summary>
    public string? ClientVerify { get; init; }

    /// <summary>Gets the fingerprint of the client certificate.</summary>
    public string? ClientFingerprint { get; init; }
}

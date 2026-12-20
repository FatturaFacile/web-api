// <copyright file="IPreservationTimestamper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Asks a time stamp authority (RFC 3161) to stamp the hash of a package.</summary>
public interface IPreservationTimestamper
{
    /// <summary>Stamps a SHA-256 hash.</summary>
    /// <param name="sha256Hex">The hash, as 64 hexadecimal characters.</param>
    /// <param name="authority">The authority.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The time stamp.</returns>
    /// <exception cref="PreservationTimestampException">The authority did not answer with a valid time stamp of the hash.</exception>
    public Task<PreservationTimestampReceipt> StampAsync(string sha256Hex, PreservationTimestampAuthority authority, CancellationToken cancellationToken);
}

// <copyright file="InboundEmailSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Communication;

/// <summary>The signature of the inbound e-mail webhook: the hex HMAC-SHA256 of "timestamp.body" with the inbound secret.</summary>
public static class InboundEmailSignature
{
    /// <summary>How long a signed call stays valid.</summary>
    public static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(5);

    private const int HexLength = 64;

    /// <summary>Computes the signature of a call.</summary>
    /// <param name="secret">The inbound secret.</param>
    /// <param name="timestamp">The time sent, in seconds since 1970.</param>
    /// <param name="body">The raw body.</param>
    /// <returns>The signature in lower-case hex.</returns>
    public static string Compute(string secret, string timestamp, ReadOnlySpan<byte> body)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(timestamp);
        byte[] signed = [.. Encoding.UTF8.GetBytes(timestamp + "."), .. body];
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed));
    }

    /// <summary>Checks the signature and the time of a call.</summary>
    /// <param name="secret">The inbound secret.</param>
    /// <param name="timestamp">The time sent.</param>
    /// <param name="signature">The signature sent.</param>
    /// <param name="body">The raw body.</param>
    /// <param name="now">The current time.</param>
    /// <returns><see langword="true"/> when the call is authentic and recent.</returns>
    public static bool IsValid(string secret, string? timestamp, string? signature, ReadOnlySpan<byte> body, DateTimeOffset now)
    {
        var recent = long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            && Math.Abs(now.ToUnixTimeSeconds() - seconds) <= (long)Tolerance.TotalSeconds;
        return recent
            && !string.IsNullOrEmpty(secret)
            && signature is { Length: HexLength }
            && CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(Compute(secret, timestamp!, body)), Encoding.ASCII.GetBytes(signature.ToLowerInvariant()));
    }
}

// <copyright file="KioskTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// The secrets of the kiosk and hardware terminals. A token is "&lt;site id&gt;.&lt;secret&gt;", shown once when it is issued; only the
/// SHA-256 digest of the secret is stored and the comparison takes constant time.
/// </summary>
public static class KioskTokens
{
    private const int SecretBytes = 36;
    private const int HashLength = 64;
    private const char Separator = '.';

    /// <summary>Issues a token for a site.</summary>
    /// <param name="siteId">The site.</param>
    /// <returns>The token to show once, and the digest to store.</returns>
    public static (string Token, string Hash) Issue(Guid siteId)
    {
        var secret = Encode(RandomNumberGenerator.GetBytes(SecretBytes));
        return (siteId.ToString("D", CultureInfo.InvariantCulture) + Separator + secret, Hash(secret));
    }

    /// <summary>Computes the digest of a secret.</summary>
    /// <param name="secret">The secret.</param>
    /// <returns>The digest as lowercase hexadecimal digits.</returns>
    public static string Hash(string secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
    }

    /// <summary>Splits a token into its site and secret.</summary>
    /// <param name="token">The token sent by the terminal.</param>
    /// <param name="siteId">The site.</param>
    /// <param name="secret">The secret.</param>
    /// <returns>True when the token has the right shape.</returns>
    public static bool TryParse(string? token, out Guid siteId, out string secret)
    {
        siteId = Guid.Empty;
        secret = string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var cut = token.IndexOf(Separator, StringComparison.Ordinal);
        if (cut <= 0 || cut == token.Length - 1 || !Guid.TryParseExact(token.AsSpan(0, cut), "D", out siteId))
        {
            return false;
        }

        secret = token[(cut + 1)..];
        return true;
    }

    /// <summary>Compares a secret with a stored digest in constant time.</summary>
    /// <param name="storedHash">The stored digest, null when the site has no token.</param>
    /// <param name="secret">The secret sent by the terminal.</param>
    /// <returns>True when they match.</returns>
    public static bool Matches(string? storedHash, string secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        var expected = Encoding.ASCII.GetBytes(storedHash ?? new string('0', HashLength));
        var actual = Encoding.ASCII.GetBytes(Hash(secret));
        var equal = CryptographicOperations.FixedTimeEquals(expected, actual);
        return equal && storedHash is not null;
    }

    private static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

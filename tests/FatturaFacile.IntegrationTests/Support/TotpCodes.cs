// <copyright file="TotpCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// RFC 6238 time-based one-time passwords (HMAC-SHA1, 30 second steps, 6 digits) of an authenticator app.
/// </summary>
public static class TotpCodes
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    public static string Current(string base32Secret, int stepOffset = 0)
    {
        ArgumentNullException.ThrowIfNull(base32Secret);
        var step = (DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30) + stepOffset;
        var message = new byte[8];
        BinaryPrimitives.WriteInt64BigEndian(message, step);
#pragma warning disable CA5350, SCS0006, S4790 // RFC 6238 mandates HMAC-SHA1.
        var hash = HMACSHA1.HashData(Decode(base32Secret), message);
#pragma warning restore CA5350, SCS0006, S4790
        var offset = hash[^1] & 0x0F;
        var binary = ((hash[offset] & 0x7F) << 24) | (hash[offset + 1] << 16) | (hash[offset + 2] << 8) | hash[offset + 3];
        return (binary % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }

    public static string Wrong(string base32Secret)
    {
        var valid = new[] { Current(base32Secret, -1), Current(base32Secret), Current(base32Secret, 1) };
        return new[] { "000000", "111111", "222222" }.First(code => !valid.Contains(code, StringComparer.Ordinal));
    }

    private static byte[] Decode(string value)
    {
        var clean = value.Replace(" ", string.Empty, StringComparison.Ordinal).Replace("=", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        List<byte> bytes = [];
        var buffer = 0;
        var bits = 0;
        foreach (var character in clean)
        {
            buffer = (buffer << 5) | Alphabet.IndexOf(character, StringComparison.Ordinal);
            bits += 5;
            if (bits >= 8)
            {
                bits -= 8;
                bytes.Add((byte)((buffer >> bits) & 0xFF));
            }
        }

        return [.. bytes];
    }
}

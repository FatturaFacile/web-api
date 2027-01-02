// <copyright file="SupplierTotp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Time-based one-time passwords (RFC 6238, 30 seconds, 6 digits) for the authenticator apps of suppliers.</summary>
public static class SupplierTotp
{
    /// <summary>The name authenticator apps show.</summary>
    public const string Issuer = "FatturaFacile";

    private const int StepSeconds = 30;

    private const int SecretBytes = 20;

    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    /// <summary>Makes a new base32 secret.</summary>
    /// <returns>The secret.</returns>
    public static string NewSecret() => Encode(RandomNumberGenerator.GetBytes(SecretBytes));

    /// <summary>The address an authenticator app reads.</summary>
    /// <param name="secret">The secret.</param>
    /// <param name="account">The sign-in address.</param>
    /// <returns>The address.</returns>
    public static string Provisioning(string secret, string account)
    {
        ArgumentNullException.ThrowIfNull(account);
        var label = Uri.EscapeDataString(Issuer) + ":" + Uri.EscapeDataString(account);
        return $"otpauth://totp/{label}?secret={secret}&issuer={Uri.EscapeDataString(Issuer)}&digits=6&period=30";
    }

    /// <summary>The code of a time step.</summary>
    /// <param name="secret">The base32 secret.</param>
    /// <param name="step">The time step.</param>
    /// <returns>The six digits.</returns>
    [SuppressMessage("Security", "CA5350:Do Not Use Weak Cryptographic Algorithms", Justification = "RFC 6238 authenticator apps use HMAC-SHA1.")]
    [SuppressMessage("Security", "S4790:Using weak hashing algorithms is security-sensitive", Justification = "RFC 6238 authenticator apps use HMAC-SHA1.")]
    public static string Code(string secret, long step)
    {
        Span<byte> counter = stackalloc byte[8];
        BinaryPrimitives.WriteInt64BigEndian(counter, step);
        var hash = HMACSHA1.HashData(Decode(secret), counter);
        var offset = hash[^1] & 0x0F;
        var value = BinaryPrimitives.ReadInt32BigEndian(hash.AsSpan(offset, 4)) & 0x7FFFFFFF;
        return (value % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }

    /// <summary>The time step of a moment.</summary>
    /// <param name="now">The moment.</param>
    /// <returns>The step.</returns>
    public static long Step(DateTime now) => new DateTimeOffset(DateTime.SpecifyKind(now, DateTimeKind.Utc)).ToUnixTimeSeconds() / StepSeconds;

    /// <summary>Checks a code against the current step and its neighbours.</summary>
    /// <param name="secret">The base32 secret.</param>
    /// <param name="code">The code typed.</param>
    /// <param name="now">The moment.</param>
    /// <param name="lastStep">The step of the last accepted code; this and earlier steps are refused.</param>
    /// <returns>The accepted step, or null.</returns>
    public static long? Verify(string secret, string code, DateTime now, long? lastStep = null)
    {
        ArgumentNullException.ThrowIfNull(code);
        var typed = Encoding.UTF8.GetBytes(code.Replace(" ", string.Empty, StringComparison.Ordinal));
        var current = Step(now);
        for (var step = current - 1; step <= current + 1; step++)
        {
            if (CryptographicOperations.FixedTimeEquals(typed, Encoding.UTF8.GetBytes(Code(secret, step))))
            {
                return lastStep is { } used && step <= used ? null : step;
            }
        }

        return null;
    }

    private static string Encode(ReadOnlySpan<byte> bytes)
    {
        var text = new StringBuilder((bytes.Length * 8 / 5) + 1);
        var buffer = 0;
        var bits = 0;
        foreach (var value in bytes)
        {
            buffer = ((buffer << 8) | value) & 0xFFFF;
            bits += 8;
            while (bits >= 5)
            {
                bits -= 5;
                _ = text.Append(Alphabet[(buffer >> bits) & 31]);
            }
        }

        if (bits > 0)
        {
            _ = text.Append(Alphabet[(buffer << (5 - bits)) & 31]);
        }

        return text.ToString();
    }

    private static byte[] Decode(string secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        var bytes = new List<byte>(secret.Length * 5 / 8);
        var buffer = 0;
        var bits = 0;
        foreach (var letter in secret)
        {
            var value = Alphabet.IndexOf(char.ToUpperInvariant(letter), StringComparison.Ordinal);
            if (value < 0)
            {
                continue;
            }

            buffer = ((buffer << 5) | value) & 0xFFFF;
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

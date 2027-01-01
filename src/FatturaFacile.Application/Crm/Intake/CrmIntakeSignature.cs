// <copyright file="CrmIntakeSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Checks the signatures of the public lead addresses.</summary>
public static class CrmIntakeSignature
{
    /// <summary>Signs a text.</summary>
    /// <param name="secret">The secret.</param>
    /// <param name="text">The text.</param>
    /// <returns>The lower case HMAC-SHA256.</returns>
    public static string Sign(string secret, string text) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(text)));

    /// <summary>Compares two values in fixed time.</summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The received value.</param>
    /// <returns>Whether they are equal.</returns>
    public static bool Same(string expected, string? actual) =>
        actual is not null && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));

    /// <summary>Checks a signature with an optional algorithm prefix.</summary>
    /// <param name="secret">The secret.</param>
    /// <param name="text">The signed text.</param>
    /// <param name="header">The received signature.</param>
    /// <param name="prefix">The prefix, such as "sha256=".</param>
    /// <returns>Whether it is valid.</returns>
    public static bool Valid(string secret, string text, string? header, string prefix)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        if (header is null)
        {
            return false;
        }

        var value = header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? header[prefix.Length..] : header;
        return Same(Sign(secret, text), value.ToLowerInvariant());
    }
}

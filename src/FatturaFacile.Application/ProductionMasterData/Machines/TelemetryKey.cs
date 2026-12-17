// <copyright file="TelemetryKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Hashes and compares telemetry endpoint keys.</summary>
public static class TelemetryKey
{
    /// <summary>Hashes a key.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The SHA-256 in hexadecimal.</returns>
    public static string Hash(string key) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));

    /// <summary>Compares a key with a stored hash in constant time.</summary>
    /// <param name="key">The key.</param>
    /// <param name="hash">The stored hash, or null.</param>
    /// <returns>Whether they match.</returns>
    public static bool Matches(string key, string? hash) =>
        hash is not null && CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Hash(key)), Encoding.ASCII.GetBytes(hash));
}

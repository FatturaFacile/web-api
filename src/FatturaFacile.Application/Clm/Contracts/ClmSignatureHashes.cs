// <copyright file="ClmSignatureHashes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Seals the recorded signatures with a SHA-256 hash of the contract, the signer and the instant (Laravel "hash('sha256')").
/// </summary>
public static class ClmSignatureHashes
{
    /// <summary>Seals a primary signature.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="signerName">The name of the signer.</param>
    /// <param name="signedAt">The UTC instant.</param>
    /// <returns>The hexadecimal hash.</returns>
    public static string Primary(Guid contractId, string signerName, DateTime signedAt) =>
        Seal($"{contractId}|primary|{signerName}|{Instant(signedAt)}");

    /// <summary>Seals the second signature of Articles 1341 and 1342.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="signerName">The name of the signer.</param>
    /// <param name="onerousClauseIds">The onerous clauses that were approved.</param>
    /// <param name="signedAt">The UTC instant.</param>
    /// <returns>The hexadecimal hash.</returns>
    public static string SecondSignature(Guid contractId, string signerName, IEnumerable<Guid> onerousClauseIds, DateTime signedAt)
    {
        ArgumentNullException.ThrowIfNull(onerousClauseIds);
        return Seal($"{contractId}|double_art_1341|{signerName}|{string.Join(',', onerousClauseIds)}|{Instant(signedAt)}");
    }

    private static string Instant(DateTime value) => value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'+00:00'", CultureInfo.InvariantCulture);

    private static string Seal(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
}

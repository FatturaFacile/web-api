// <copyright file="SsoPkce.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Proof Key for Code Exchange (RFC 7636) helpers, S256 method.
/// </summary>
public static class SsoPkce
{
    /// <summary>
    /// Creates a code verifier of 43 URL-safe characters.
    /// </summary>
    /// <returns>The verifier.</returns>
    public static string CreateVerifier() => Base64Url(RandomNumberGenerator.GetBytes(32));

    /// <summary>
    /// Derives the S256 challenge of a verifier.
    /// </summary>
    /// <param name="verifier">The verifier.</param>
    /// <returns>The challenge.</returns>
    public static string Challenge(string verifier)
    {
        ArgumentNullException.ThrowIfNull(verifier);
        return Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
    }

    [SuppressMessage("Major Code Smell", "S3995:URI return values should not be strings", Justification = "The result is a Base64 URL-safe token, not a URI.")]
    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

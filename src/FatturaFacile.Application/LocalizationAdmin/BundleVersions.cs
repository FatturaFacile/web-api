// <copyright file="BundleVersions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The content hash of a dictionary, used as ETag.</summary>
public static class BundleVersions
{
    /// <summary>Hashes the entries of a dictionary, independently of their order.</summary>
    /// <param name="entries">The texts by key.</param>
    /// <returns>The SHA-256 in lower-case hexadecimal.</returns>
    public static string Hash(IReadOnlyDictionary<string, string> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var text = new StringBuilder();
        foreach (var (key, value) in entries.OrderBy(e => e.Key, StringComparer.Ordinal))
        {
            _ = text.Append(key).Append('\u0001').Append(value).Append('\u0002');
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }
}

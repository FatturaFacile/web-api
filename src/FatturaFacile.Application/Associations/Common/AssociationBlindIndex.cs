// <copyright file="AssociationBlindIndex.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>A keyed, tenant-bound hash used to compare personal identifiers without storing them in the index.</summary>
public static class AssociationBlindIndex
{
    /// <summary>Hashes a tax code.</summary>
    /// <param name="code">The tax code.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="secret">The keying secret.</param>
    /// <returns>The lowercase hexadecimal HMAC-SHA256.</returns>
    public static string TaxCode(string code, Guid tenantId, string secret)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(secret);
        var value = $"tax-code|{tenantId:D}|{code.Trim().ToUpperInvariant()}";
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(value)));
    }
}
